# NeoCube — Procedural (Auto-Generated) World Plan

*2026-12-25. User request: "Plan for now / Make auto generated world." Docs only; no code yet.*
*Fits locked design: voxel, landscape joystick (no tap-to-move), questbook + spaceship, crafted Vector Keys, no greed/idle/tower defence, completely free. Perf baseline: v0.2 runs well on POCO X6 Pro.*

## 1. Vision

**The cube is home; the dimension is generated.**

- The **cube platform stays handcrafted** — your factory floor, Warp Core, ship scaffold. It never regenerates, so machines/bots/storage are always safe and readable.
- Each **dimension is procedurally generated from a seed**: terrain, resource nodes, decor, hazards, and points of interest (shrines/ruins) are rolled when you warp in.
- **Deterministic + shareable seed:** same seed + same dimension = same world, every time. Players can share a seed ("great Ember Hollow at seed NEO-4821"). Seed shown in questbook/dimension card, copyable.
- **Two seed modes (decision D1):**
  - *Campaign seed* — one seed per save file; each dimension derives from it. Your universe is yours, stable across visits. **Recommended.**
  - *Run seed* — re-roll every warp. More variety, but "I saw a rich node there" means nothing and quest resources must be guaranteed per run. Rejected for campaign; possible later as optional "Deep Vector" mode.
- Generation must serve the loop, not fight it: warp in → read the land → harvest what the questbook needs → explore a bit → warp home free. Sessions end when the player chooses (no timers, per no-greed rule).

### What gets generated per dimension
| Layer | Generated | Controlled by |
|---|---|---|
| Terrain | Voxel heightmap island/region, biome palette | Dimension table (height range, roughness, palette) |
| Resources | Node clusters (primary + secondary + rare) | Dimension resource table + quest guarantees (§4) |
| Decor | Voxel trees/rocks/crystals/cacti etc. | Biome palette, density |
| Hazards | Constant environmental modifier zones (heat vents, spore fog, surge crystals…) | Dimension hazard type, never escalating |
| POIs | Shrine (buff/cache), ruin (loot + lore), rich-node grove | Rarity table, min distance from spawn |
| Factory zones | 1–3 flat pads near spawn for deployable extractors/bots | Guaranteed flat, marked subtly |

## 2. World shape

- **MVP: one generated island per dimension**, ~96×96 voxels, floating/void-edged like the cube (fits the fiction, no infinite streaming needed, whole island visible on minimap). Edge = fall protection (invisible wall / bounce-back; no fall death — fail states cost time only).
- Spawn/warp pad at a fixed safe clearing near centre-south; cube dock/beacon always visible.
- Later phases can grow to 160×160 or chunk-streamed regions **only if** playtests demand more exploration. Bigger is not automatically better on mobile: travel time is a tax (Cube Warper's #1 complaint was traversal tedium).

## 3. Tech design

### Chunks & meshing
- **Chunk = 16×16 columns** (full height). 96×96 island = 36 chunks. Generate chunk data on a background job; mesh only visible faces (greedy meshing optional in phase 2).
- **Two rendering paths, pick by phase:**
  - *MVP: instanced cubes* (`Graphics.RenderMeshInstanced`, same tech as v0.2 stress test). Top layer + exposed sides only, not full volume. Simple, proven on POCO, chunky voxel look preserved.
  - *Phase 2+: greedy-meshed chunk meshes* if draw/vertex counts demand it or we want smooth-ish cliffs. More code, fewer vertices.
- **Perf budget (POCO X6 Pro, 120 Hz panel, target stable 60 fps in gameplay):**
  - Terrain + decor ≤ 60k visible tris, ≤ 40 draw calls (instanced by block type/palette).
  - Nodes/decor instanced; machines/bots keep their existing budget (≤150 total draw calls, per research envelope).
  - Generation hitch: never on main thread; warp veil covers ≤1.5 s generation on POCO.
  - Memory: chunk data as byte arrays (block id per voxel), 36 chunks × 16×16×~24 ≈ 220 KB. Trivial.

### Noise & palettes
- **Value noise / simplex (2D)** with 2–3 octaves for height; separate noise channels for moisture/temperature → biome tint within dimension palette; ridged noise for cliffs in rocky dimensions.
- Height quantised to voxel steps; slope limit so joystick movement never needs jumping (auto step-up 1 voxel; steeper = wall). No jump button required — keeps Albion-style controls clean.
- **Dimension table** (data, not code): palette (≤8 block colours), height range, roughness, water/lava/void level, decor set, resource table, hazard type. New dimension = new table row + Vector Key recipe. This is how 6 MVP + 4 post-MVP dimensions stay cheap.

### Seeds
- Save seed: 32-bit int, shown as short code (e.g. `NEO-4821`). Dimension seed = `hash(saveSeed, dimensionId)`. Sub-streams (terrain/nodes/decor/POI) = `hash(dimSeed, streamId)` so tweaking decor density never reshuffles resources.
- Use a small deterministic PRNG (xoshiro/PCG) in plain C# — **not** `UnityEngine.Random` (stateful, version-sensitive). Same seed must generate identically across app updates; version the generator (`genVersion` in save; old saves keep old generator or migrate explicitly).

### Generation flow (on warp)
1. Player crafts Vector Key (first time) + spends 1 Warp Charge → warp veil (cube animation, quest tip).
2. Background job generates chunk data + node/POI placement; main thread builds instanced buffers chunk by chunk.
3. Guarantees pass (§4) verifies quest resources; if short, pity-spawn before veil lifts.
4. Veil lifts, beacon + compass active. Target ≤1.5 s on POCO; veil has progress shimmer, never a frozen screen.

### Persistence
- **Store seed + diffs only.** Save = `{ saveSeed, genVersion, per-dimension: harvested node ids, player-placed blocks/machines outside cube (if allowed), POI looted flags }`. Terrain itself is regenerated from seed on load — save stays tiny, load stays fast.
- Node respawn: harvested nodes regrow after X minutes of *active play* (no idle/offline timers — clock only ticks in-game), or on re-warp after leaving. Diff stores harvest timestamp in play-time.
- Exact-state resume (per no-idle rule): closing app freezes everything; reopening regenerates terrain from seed and reapplies diffs in place.

## 4. Gameplay integration — never softlock the questbook

Procedural worlds fail factory games when the quest resource doesn't spawn. Hard guarantees:

1. **Quest guarantee pass:** before veil lifts, count primary resource nodes; if below dimension minimum (e.g. <12 clusters), pity-spawn clusters in the guaranteed ring around spawn. The resource your current quest needs is *always* present in harvestable quantity.
2. **Spawn ring:** within ~20 voxels of warp pad: basic nodes + one flat factory pad + no hazards. First minute is always productive.
3. **Density by distance:** common near spawn, rich/rare nodes farther out and near hazards/POIs — exploration is rewarded, never required for basic progress. 2–3 harvest runs per unique ship-part resource (existing questbook rule) holds via node yield tuning, not luck.
4. **Vector Key resources** follow the same guarantee: the signature resource for the *next* key always spawns in the current dimension.
5. **Rich nodes** (3–5× yield, distinct glow) are the exploration jackpot, marked on compass only when close (or globally after Navigation Array ship part — existing part function).
6. **Navigation:** compass strip (beacon = cube, quest resource direction once discovered), minimap (island outline + discovered nodes/POIs), return-to-cube beacon beam visible across the island. Getting lost is never the challenge.
7. **Bots:** hauler/miner bots path on the voxel grid (A* on chunk data, flat pads preferred). Generated terrain must keep slope/step rules bot-safe; factory pads are bot staging zones. Bot cap and roles unchanged.
8. **Hazards** are constant zones (heat drains bot efficiency, spore fog slows, surges pause machines) mitigated by ship parts/machines — never escalating, never forcing exit (no-greed rule).

## 5. Phases

| Phase | Scope | Est. | Exit test |
|---|---|---|---|
| **P0 — Scatter MVP** | Flat-ish generated island (gentle height), instanced cubes, nodes+decor scatter, 2 dimensions (Rust Flats, Ember Hollow), seed in save, guarantees pass, compass/beacon | 3–5 days | Warp → harvest quest resource → return, 10 seeds tested, no softlock, 60 fps POCO |
| **P1 — Terrain & biomes** | Real heightmaps, cliffs, biome tinting, hazard zones, flat factory pads, minimap | 1 week | All 6 MVP dimensions from tables; slope/step feels good with joystick |
| **P2 — POIs & rich nodes** | Shrines, ruins, rich groves, loot/lore, Navigation Array marking | 3–5 days | Exploration loop rewarding; POI never blocks quest path |
| **P3 — Scale (only if needed)** | 160×160 or streamed chunks, greedy meshing, caves/overhangs | 1–2 weeks | Only if playtest says islands feel small; perf soak 20 min POCO |

Estimates assume solo-dev pace with AI assistance and reuse of v0.2 instancing/input. P0 is the next build candidate after controls fix (v0.3).

### Perf tests per phase
- FPS/frame-ms HUD (already in build) at spawn, island centre, hazard zone, with 32 bots + stress items.
- Generation time per dimension (veil duration) on POCO, cold and warm.
- 20-min thermal soak: fps at minute 1 vs 20 (POCO throttles to ~70% peak).
- Seed sweep: automated headless generation of 100 seeds/dimension asserting guarantees (resource counts, spawn ring, POI distance, bot-path connectivity spawn→pads→rich nodes).

### Risks
| Risk | Mitigation |
|---|---|
| Quest softlock from bad roll | Guarantees pass + seed sweep tests (non-negotiable) |
| Terrain fights joystick movement | Slope/step rules, no jump, playtest P0 before P1 height |
| Generation hitch / long veil | Background jobs, instanced buffers, ≤1.5 s budget |
| Seed breaks after update | `genVersion` pinning, deterministic PRNG, sub-stream hashing |
| Scope creep to infinite world | Island-first; P3 gated on playtest evidence |
| Bots stuck on terrain | Grid A*, flat pads, connectivity assert in seed sweep |

## 6. Open decisions for Neonyne

| # | Decision | Recommendation |
|---|---|---|
| D1 | Campaign seed (stable universe) vs re-roll per warp | **Campaign seed**; re-roll as optional late mode |
| D2 | Island size MVP | **96×96** (big enough to explore, small enough to cross fast) |
| D3 | Can player place machines/blocks outside cube on generated land? | **Yes, on flat factory pads only** (deployables); cube stays main factory |
| D4 | Node respawn | **Regrow in active play-time** (~10 min) so a dimension never empties |
| D5 | Seed sharing UI | Show seed code in questbook + dimension card, tap to copy |
| D6 | Caves/underground | **Not in MVP**; revisit P3 (big perf/pathing cost) |
| D7 | Water/lava as terrain level | **Visual + hazard only**, no swimming (controls stay simple) |

*Next step on approval: P0 scatter MVP as v0.4 build (after v0.3 controls fix), Rust Flats + Ember Hollow generated, guarantees pass included from day one.*
