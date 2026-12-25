# NeoCube — Questbook & Spaceship (reconciled design)

*Reconciled 25 Dec 2026 from Track A (`07a-questbook-structure.md`, chapters/quests), Track B (`07b-spaceship-parts.md`, parts/dimensions/tuning) and Track C (`07c-questbook-ux.md`, UX/ship visual). **User decision (25 Dec 2026): questbook structure with the overarching goal to BUILD A SPACESHIP; different ship parts need resources from different dimensions, forcing dimension-hopping.** Fixed context: Unity, Android portrait, voxel art, Albion-style controls, five ages Scrap → Mechanical → Electric → Autonomous → Quantum, bots mid-game, tower defence scrapped, **completely free — no ads, no IAP**, CC0 Kenney placeholder art, no GitHub push until Neonyne says so. Consistent with `03-game-design.md` and `00-master-plan.md`; this doc supersedes the three 07x tracks where they differ (see §11 reconciliation log).*

> **Decision note (2026-12-25, Neonyne): NO greed/instability-profit mechanic, NO idle/offline elements, dimensions unlocked by CRAFTING items.** Superseded and removed throughout this doc: instability clock and yield bonuses, Fracture Crystals/phase harvesting (renamed Void Crystal, a normal unique resource), Clean Extraction bonus, emergency auto-warp, Calm/Volatile/Rich card variants, offline production/caps/efficiency, welcome-back, stasis rewards. **Active play only** — factory/bots/anchors run only while playing; closing the app freezes the exact state. **Every dimension beyond Rust Flats is unlocked by crafting its Vector Key** (§3); outbound warps consume factory-produced Warp Charge, return warp is free. Sessions end when the player chooses, cargo is full, or charge is spent.

---

## 1. The one-sentence design

**The questbook is the game's spine, manual and progress bar in one: a voxel spaceship grows on a scaffold above the cube in the Void hub, every chapter bolts functional parts onto it, and every part needs a resource that only one dimension family supplies — so the questbook — and the Vector Keys the player crafts to open each dimension — is what makes the player hop dimensions. No timer, no enemy, no idle accrual.**

Three inherited rules, non-negotiable:

1. **One pinned objective on the HUD, always** (verb + number + why, progress, bottleneck named). The questbook is where you browse; normal play never shows a quest log.
2. **Rewards are never currency and never skip a tier.** No coins/gems/XP — the game is completely free and has no economy to feed. Rewards = unlocks (including Vector Key recipes), exact components for the next step, cube expansion, bot capacity, QoL slots, alternate recipes, earned cosmetics.
3. **Failure costs time/efficiency only — there are no run bonuses to lose.** No quest fails permanently, expires, or is missable. Leaving a dimension early costs nothing; installed parts, crafted keys and banked components are permanent. Nothing accrues, decays or expires while the app is closed.

### Vector Keys, Vector Cores vs ship parts (the loop that closes)

- **Vector Key = dimension door.** A permanent crafted device, one per dimension beyond Rust Flats, installed in the Warp Core (§3 table). Recipe = signature resource from an already-unlocked dimension + a component proving the current age's system. Crafting the key is a quest; first entry is the next quest.
- **Vector Core = age gate** (cube expansion, bot cap) crafted at chapter finales. **Ship part = trophy + function** (visible on the scaffold, permanent, immediately improves play — §3).
- The loop: **craft a Vector Key → enter the new dimension → harvest its unique resource → install the ship part it feeds → part + components enable the next key/Core.** You craft your way outward; building the ship lets you craft further.
- Chapter finale shape (5–7 quests): craft next Vector Key → first entry (hazard + signature resource taught) → build signature machine → automate signature component → deploy/upgrade bot system → install ship part(s) → craft Vector Core → cube expands.
- **Warp Charge** is the consumable counterpart: outbound warp costs 1 charge produced by the factory during active play (store 3 → 5); return to the Void is always free. Charge is a production output, never a real-time cooldown.

## 2. Chapters & parts — the reconciled roster

**10 ship parts across 7 chapters + epilogue.** Track B's 10 functional parts win over Track A's 5 grouped deliveries (grouping hid progress and made chapters feel like single trophies); Track A's chapter frame (intro, one chapter per age, launch, epilogue) wins as the organising structure. Landing Gear (A) folds into Cargo Hold's visual; Command Deck (A) folds into the Quantum Anchor / launch-prep sequence. Parts per chapter are uneven (1/2/2/3/2) because Power Core is an Electric→Autonomous bridge part — that is fine; chapters are age-shaped, not part-count-shaped.

| # | Chapter | Age / time target | Ship parts delivered | Age gate | Dimensions in play | Main / side quests |
|---|---|---|---|---|---|---|
| 0 | **Wake in the Cube** | Intro, 0–10 min | — (scaffold + ghost ship revealed, 0%) | — | Rust Flats (fixed first warp) | 7 / 0 |
| 1 | **Scrap Hull** | Scrap, 10–25 min | **1. Keel & Hull Plating** | Vector Core I | Rust Flats, Ember Hollow | 10 / 3 |
| 2 | **Brass & Glass** | Mechanical, 25–90 min | **2. Cargo Hold**, **3. Life Support** *(starts here, completes early Ch. 3 — see below)* | Vector Core II | + Brasswood, Glass Dunes | 12 / 5 |
| 3 | **The Electric Heart** | Electric, 1.5–4 h | **4. Propellant Tanks**, **5. Main Engine** | Vector Core III | + Storm Reef, Fungal Deep | 14 / 6 |
| 4 | **Crew of Bots** | Autonomous, 4–10 h | **6. Power Core**, **7. Navigation Array**, **8. Shield Generator** | Vector Core IV | + Titanium Shelf, Frozen Archive | 14 / 7 |
| 5 | **Phase Drive** | Quantum, 10–25 h | **9. Warp Drive**, **10. Quantum Anchor / Star Sail** | Vector Core V | + Void Garden, Eventide | 12 / 7 |
| 6 | **Launch** | Finale, ~1 session | Final assembly → launch sequence | — | Player's choice (victory lap) | 5 / 0 |
| 7 | **Deep Vectors** *(epilogue, optional)* | Post-launch | Ship upgrades (cosmetic + QoL), second ship class | Repeatable Deep Vectors | Procedural variants | 0 / repeatable |

**Totals: 74 main quests, 28 side quests (+ repeatable contracts)** — Track A's count, deliberately two orders of magnitude below a GregTech pack. Campaign 18–30 h; a meaningful unlock every 10–20 min early, 30–60 min late. Chapter identity rule (A): each chapter names one signature machine, one signature bot/system, one new hazard, its ship part(s), and one material-palette shift (rust → brass/wood → copper/blue → white ceramic/orange → black glass/violet). If it can't name all five, it's a quest pack, not a chapter.

**Life Support straddles Chapters 2–3 on purpose** (Track B pacing note): the quest starts in Mechanical (biomass from Brasswood understory, ice crystal from Glass Dunes night-frost nodes) and completes once the player crafts the Spore Key and enters Fungal Deep. It teaches "a quest can span a Vector" and gives early Electric an immediate payoff. It counts as a Chapter 2 part for tab/% purposes, installed during early Chapter 3.

### MVP slice (Stage B closed test)

**Chapters 0–2 complete + Chapter 3 through Main Engine install; parts 1–5 installed; 6 MVP dimensions** (Rust Flats, Ember Hollow, Brasswood, Glass Dunes, Storm Reef, Fungal Deep). This reconciles Track A (Ch. 0–2 + early 3, Engine ghosted) with Track B (parts 1–5 completable): the MVP objective chain (~3–4 h) ends with the Engine docking — half a ship (50%, §7) is a far stronger closed-test finale than a ghost. Vector Core III, Power Core and Chapters 4–6 are post-MVP/1.0 content; their questbook tabs and ship parts exist from minute one as locked silhouettes with age/key labels — the full goal is always visible.

---

## 3. The 10 parts: function, chain, dimension, runs

**Every part is functional, not a trophy** (Track B rule 2). Installing a part immediately changes play, so the harvest pays rent. Recipe rules throughout: ≤2 ingredients early, ≤4 ever, chain depth ≤3 early / ≤5 capstone, small readable ratios. "Runs" = focused harvest expeditions in the unique-resource dimension at era-appropriate yield (§5 tuning). Yield is flat — no bonus for staying longer.

| # | Part (chapter) | Unique resource (dimension) | Function when installed | Ship % |
|---|---|---|---|---:|
| 1 | **Keel & Hull Plating** (1) | Ferrite + Copper (Rust Flats) | +Storage; scaffold becomes solid; shipyard view unlocks | 10% |
| 2 | **Cargo Hold** (2) | Timber + Resin (Brasswood / Ember Hollow) | +Storage types, +expedition cargo capacity, +deployable slots | 8% |
| 3 | **Life Support** (2→3) | Biomass + Ice Crystal (Brasswood/Fungal Deep, Glass Dunes) | **Crew systems: +4 active bot slots; Neo + bots ignore light hazard effects (spore/frost/heat slowdowns)** | 10% |
| 4 | **Propellant Tanks** (3) | Oil → Fuel (Fungal Deep) | Warp Charge storage 3 → 5; Fuel Cells craftable in bulk | 8% |
| 5 | **Main Engine** (3) | Magnetite (Storm Reef) + Sulfur (Ember Hollow/Fungal Deep) | Warp Charge production 2×, heavy deployables unlocked, +expedition cargo | 14% |
| 6 | **Power Core** (4) | Charged Quartz (Storm Reef) | Power pool +150%, batteries charge in Void | 10% |
| 7 | **Navigation Array** (4) | Data Shards (Frozen Archive) + Glass Lens (Glass Dunes) | Rich nodes + shrines marked on dimension cards, +1 contract choice, Vector Key recipes −25% bulk cost | 10% |
| 8 | **Shield Generator** (4) | Titanium (Titanium Shelf) + Cryo Salt (Frozen Archive) | Hazard strength −50%, bots immune to hazard disable, heat venting automated | 10% |
| 9 | **Warp Drive** (5) | Void Crystal (Void Garden) | Anchor slots +1, Phase Courier unlock, Deep Key crafting unlocked | 12% |
| 10 | **Quantum Anchor / Star Sail** (5) | Phase Crystal + Chronite (Void Garden / Eventide) | Enables Launch; post-launch NG+ key | 8% |

Ship % weights sum to 100%; MVP (parts 1–5) = **50%**. (Track A's 5-group weights are superseded. Life Support's function is crew/bot capacity + hazard resistance — there is no offline cap for it to raise.)

### Resource chains (raw → component → part)

| Part | Chain | Part cost | Unique-resource runs |
|---|---|---|---|
| 1. Keel & Hull | Ferrite Scrap → Iron Plate; Copper Nodules → Copper Wire; Iron Plate + Copper Wire → **Hull Panel** | 12 Hull Panel + 10 Iron Plate | ~2 Rust Flats (tutorial runs double as teaching) |
| 2. Cargo Hold | Timber → Plank; Resin → Sealant; Plank + Sealant → **Hold Crate**; Brass Plate → Frame | 8 Hold Crate + 6 Brass Frame | ~2 Brasswood |
| 3. Life Support | Biomass → Filter Mesh; Ice Crystal → Coolant Pack; Filter Mesh + Coolant Pack → **Life Cell** | 6 Life Cell + 10 Glass | ~2 Fungal Deep / Glass Dunes |
| 4. Propellant Tanks | Oil → Fuel (Chemical Vat); Iron Plate → Tank Shell; Fuel + Tank Shell → **Fuel Cell** | 8 Fuel Cell + 10 Steel Plate | ~2–3 Fungal Deep |
| 5. Main Engine | Magnetite → Magnet Coil (with Copper Wire); Sulfur → Igniter; Magnet Coil + Igniter + Steel Plate → **Engine Block** | 4 Engine Block + 10 Motor | ~3 Storm Reef |
| 6. Power Core | Charged Quartz → Charge Crystal; Battery + Charge Crystal → **Core Cell**; Core Cell + Circuit → Reactor Segment | 6 Reactor Segment | ~2–3 Storm Reef (revisit with Miner bots) |
| 7. Navigation Array | Data Shard → Star Chart; Sand → Glass → Glass Lens; Star Chart + Glass Lens + Circuit → **Nav Module** | 5 Nav Module | ~2 Frozen Archive + Glass Dunes stockpile |
| 8. Shield Generator | Titanium Ore → Titanium Plate; Cryo Salt → Coolant Cell; Titanium Plate + Coolant Cell + Control Core → **Shield Emitter** | 5 Shield Emitter | ~3 Titanium Shelf |
| 9. Warp Drive | Void Crystal → Warp Lattice; Titanium Frame + Warp Lattice → **Drive Ring Segment** | 6 Drive Ring Segment + 5 Control Core | ~3 Void Garden |
| 10. Quantum Anchor | Phase Crystal → Phase Frame; Chronite → Chronite Cell; Phase Frame + Chronite Cell + Quantum Core → **Anchor Core** | 3 Anchor Core + 1 Singularity Seed | ~2–3 Eventide / Void Garden |

Design notes carried from Track B: **two dimensions per part from Electric onward** (unique + supporting) so part quests alternate cards instead of camping one dimension; **old resources stay relevant** (Iron Plate in parts 1+4, Copper Wire 1+5, Glass 3+7, Titanium 8+9 — early dimensions remain worth anchoring); **byproducts get a home** (sulfur from oil refining feeds Igniters — the ship is the sink that makes byproduct management purposeful).

### Dimension roster (10 named, 6 MVP) — unlocked by crafted Vector Keys

Identity formula: 1 primary + 1 secondary + 1 hazard + 1 factory modifier. Hazards are constant environmental modifiers from arrival — they never escalate on a clock and never force an exit. Names avoid Cube Warper copying.

**Vector Key crafting (the dimension gate):** each key is a permanent crafted device installed in the Warp Core; crafting it is a questbook quest and first entry is the following quest. Recipe rule: signature resource from an already-unlocked dimension + component proving the current age's system, sized from production the player already has flowing (keys are doors, not grind walls; first keys nearly free).

| Dimension | Vector Key recipe (craft to unlock) | Primary (ship use) | Secondary | Hazard | Factory modifier |
|---|---|---|---|---|---|
| **Rust Flats** *(MVP)* | — starting dimension (damaged core default) | Ferrite Scrap (Hull) | Copper Nodules | None (teaching) | — |
| **Ember Hollow** *(MVP)* | **Ember Key:** 10 Iron Plate + 5 Copper Wire | Coal (fuel/power) | Resin, Sulfur traces | Heat builds 2× | Smelters +30% |
| **Brasswood** *(MVP)* | **Brass Key:** 12 Iron Plate + 8 Gear + 5 Coal | Timber (Cargo Hold) | Zinc, Biomass understory | Spore clog (light) | Biomass power +50% |
| **Glass Dunes** *(MVP)* | **Glass Key:** 10 Brass Plate + 5 Mechanism + 10 Resin | Sand/Quartz (Glass, Lens) | Ice Crystal (night frost) | Heat + sand clog | Cooling free at night phase |
| **Storm Reef** *(MVP)* | **Storm Key:** 10 Glass Lens + 15 Mechanism + 10 Brass Plate | Magnetite (Engine), Charged Quartz (Power Core) | Copper (rich) | Power surges/brownouts | Batteries charge free |
| **Fungal Deep** *(MVP)* | **Spore Key:** 20 Glass + 10 Circuit + 10 Filter Mesh | Oil (Propellant), Biomass (Life Support) | Sulfur | Spore clog (full) | Chemical Vats +30% |
| **Titanium Shelf** | **Titan Key:** 15 Steel Plate + 10 Motor + 10 Fuel Cell | Titanium (Shield, Warp Drive) | Bauxite | Gravity pulses knock bots | Alloy Foundry +30% |
| **Frozen Archive** | **Archive Key:** 10 Titanium Frame + 10 Circuit + 5 Fuel Cell | Data Shards (Navigation) | Cryo Salt (Shield coolant) | Bots slow, pipes freeze | Cooling free |
| **Void Garden** | **Void Key:** 5 Nav Module + 5 Shield Emitter + 10 Control Core | Void Crystal (Warp Drive), Phase Crystal (Anchor) | Rare ore | Gravity pulses | Warp Charge builds 2× |
| **Eventide** | **Eventide Key:** 5 Warp Lattice + 10 Control Core + 10 Coolant Cell | Chronite (Quantum Anchor) | Exotic Matter | Chrono fields shift machine timing | Chrono Buffer charges free |

Key order is mostly linear by age (each key's ingredients force the previous dimension), with player choice where recipes allow (e.g. Brasswood vs Glass Dunes order is fixed by ingredients, but *when* to craft each key vs build factory/ship is the player's). Locked dimension cards show the key, its recipe and crafting progress — the next door is always visible and self-chosen.

**Why revisit a dimension after its part is done** (a dimension that exists for one part is a checklist, not a place): (1) bulk relevance — its resources feed later parts/machines/bots/Vector Keys; (2) anchors — anchored Miner/Hauler bots keep working there while the player plays elsewhere in the game (active session only; frozen when the app closes); (3) contracts & one shrine per dimension (permanent small bonus, shown on card, never required); (4) contracts + expedition challenges keep old dimensions in rotation even in Quantum age.

---

## 4. Quest types, graph & dependencies

Eight types (Track A). Every quest is exactly one type; the type determines icon, detection and HUD rendering. No quest requires reading more than one line.

| Type | Objective shape | Detection | Teaches / proves |
|---|---|---|---|
| **Gather** | "Mine 20 Ferrite Scrap" | Item enters inventory/storage (any source unless "by hand" stated) | New resource/dimension |
| **Craft** | "Craft 10 Copper Wire" | Item produced (hand or machine) | New recipe |
| **Build** | "Place a Scrap Furnace" | Machine placed & powered/fuelled once | New machine, placement UX |
| **Automate** | "Produce 10 Iron Plate/min" | Rolling 60 s average ≥ target for 30 s | Throughput thinking |
| **Warp** | "Craft the Glass Key" / "First entry: Glass Dunes" | Key crafted & installed / arrival | Crafted dimension unlocking, dimension identity |
| **Deploy** | "Assign a Hauler route" | Bot has valid route, completes 1 trip | Bot systems |
| **Deliver** | "Deliver 30 Brass Plate to Cargo Bay" | Items submitted to ship scaffold (manual claim) | Chapter finale, stockpile purpose |
| **Optimise** | "Keep Assembler ≥80% uptime for 2 min" | Uptime sampler | Bottleneck fixing (side mostly) |

Rules: Automate quests use a short rolling average, never instantaneous rate or perfect ratios. Gather counts from any source **except** a part's unique resource, which follows §5. If the player already has the items when a quest unlocks, it completes instantly — never punish stockpiling. **Deliver is the only manual-claim type** (claiming a ship part is the satisfying spend; claiming 20 ferrite is not). No kill/combat quests ever (tower defence scrapped), no "wait X minutes", no real-time timers on main quests. Numbers stay small (5–50 early, compacted forms late); a quest demanding 2,000 of anything is a design bug.

### Graph structure (logic from A, presentation from C — §8)

- **Spine (60–70% of main quests):** linear chain; the tutorial and critical path. Strictly linear through Chapters 0–2.
- **Branches (from Chapter 3):** 2 parallel sub-chains (e.g. Engine: power branch vs materials branch), either order, both required (AND-join) at the part/Vector. Choice of order, never of whether.
- **Choice quests (rare, side only):** pick 1 of 2 optional upgrades (OR-dependency); the unchosen one returns later via contracts — never permanently missable.
- **Side quests hang off spine nodes**, unlock when their parent completes, never gate the spine. Cross-chapter dependencies only via Vector Key/Core or ship part.
- **AND is default; OR only for choice quests.** No "any 3 of 5" — unreadable on a phone. Next 2 spine quests always visible with exact costs; beyond that, silhouettes with part icons.
- **No dead ends:** every reward is used later, unlocks a system, or is an earned cosmetic — otherwise the quest is cut.
- **Graph is data, not code:** ScriptableObject definitions, stable string IDs (`quest.ch3.engine_motor`, `ship_part.…`), `requires[]` / `objectives[]` / `rewards[]` / `chapter` / `type` / `pinned_text_key`. Registry validation at bootstrap (no cycles, no unreachable quests, every part reachable, every objective item obtainable in an unlocked dimension); Edit Mode tests cover graph integrity — a broken quest chain is a build failure, not a playtest discovery.

**Pinned-objective selection:** (1) player-pinned quest; else (2) lowest incomplete spine quest in current chapter; (3) if spine is production-blocked, HUD shows it with ETA + bottleneck and a "meanwhile" chip suggesting an available side quest/contract — never an empty slot; (4) an available ship-part Deliver quest outranks side content.

---

## 5. Tuning: forced hopping without grind walls

This section resolves the sharpest A↔B disagreement. Track A sized parts at **≥3–5 warp runs** with a **freshness rule** (key ingredient only counts if harvested in-dimension *while the chapter is active*). Track B capped unique resources at **2–3 runs, hard cap 3**, with bulk payable from automation. **Track B wins on numbers; Track A's intent survives in a softened form:**

- **Unique resource: 2–3 focused runs per part, hard cap 3.** If a part needs a 4th run, the numbers are wrong, not the player. At ~2 parts per age that's 4–6 expedition runs per age — the dimension-hopping heartbeat — inside an age lasting 1–6 hours; the rest is building, automating and contracts. (A's 3–5 runs/part would mean 6–10 runs/age and turns the ship into the Sandship-style grind wall Track 01 warns against.)
- **Softened freshness ("the hop is the game"):** a part's unique resource can only come from **in-dimension harvesting** (by Neo, drills or bots during runs — anchored-bot collection of unique resources counts, it is still dimension-sourced). It **never** comes from contracts, the Recycler, or quest rewards (and there is no offline production). But **stockpile counts**: unique resources harvested on earlier runs — including before the part quest unlocked — are banked and valid. There is no chapter-window expiry. This keeps A's intent (only real expeditions complete a part; the signature decision — which dimension, which key next — stays live) without punishing explorers who harvested early, which A's strict freshness did.
- **Bulk cost is payable from production.** Common-material portions (plates, wire, motors, circuits) should already be flowing from the factory when the unique resource lands. If the player waits on bulk, the questbook names the bottleneck and the fix is a factory decision, not another run.
- **First part is nearly free:** Keel & Hull completes inside the tutorial arc (~15–25 min) from Rust Flats teaching runs — the player sees the ship become real before the first Vector.
- **Run economics:** nodes hold 40–120 units; a standard expedition (player-paced, cargo-limited) banks ~60–150 units of primary resource era-appropriately; yield is flat regardless of stay length. Part costs in §3 are set against that.
- **Anti-wall valves:** contracts award *bulk* components (never unique resources); Recycler converts surplus into missing bulk at a loss; richer nodes farther from the cube reward exploration within a run, not longer stays.
- **Pacing:** Scrap part by ~25 min; Mechanical by ~90 min (Life Support finishing just after the Spore Key is intentional); Electric parts by ~4 h; Autonomous by ~10 h; Quantum + launch 15–25 h. Matches Track 03 campaign length and the MVP 3–4 h chain (parts 1–5).

---

## 6. Rewards, teaching, side quests

**Reward taxonomy** (one per quest from the top applicable row; part quests give several): Unlock (machine/recipe/bot/dimension tier) → Exact components (GregTech rule: reward feeds the next step) → Cube expansion (Vector finales) → Bot capacity (+1 slot/dock/anchor) → QoL slots (blueprint/loadout/pinned recipe) → Alternate recipe → Earned cosmetic (side/completion only, never spine-gating). Banned: currency, XP/levels, loot boxes/random rewards, expiring rewards, streaks, "double reward if you watch…" (no ads — completely free). Every reward deterministic and previewed on the quest node.

**Teaching without walls of text** (questbook = manual, phone-shaped): title ≤5 words; objective = verb + number + why ("Smelt 20 Iron Plate — unlocks Assembler"); flavour ≤90 characters, never load-bearing. First occurrence of every verb gets ghost outline + pulsing tap target + ≤12-word prompt. "Show me" on every quest node flies the camera to the relevant machine/node/card. One new concept per quest, ≤3 novel concepts on screen. Locked content shows exact unlock condition. Bottleneck naming replaces the wiki. Stuck detection (>2 sessions, no progress) offers a hint chip + optional ghost layout, dismissible per chapter. Returning-player skip auto-completes Chapter 0 with the tutorial kit; completion % stays honest.

**Side quests** fill short sessions and sink surplus; they never award exclusive progression components. Categories: Contracts (repeatable, 3 offered, refresh on completion, never expire), Exploration (shrine/rich-node, once per dimension), Optimisation (once per age), Expedition challenges (once per tier — e.g. complete a part harvest with no hand-mining, or one cargo load), Collection (once per chapter). Max one "meanwhile" suggestion in HUD at a time; contracts scale to current age and never demand unique resources.

**Example spine quests** (starting tuning; full tables in Track A §8, adjusted to the §2 roster): Ch. 0 — First Ore (mine 5 Ferrite) → Feed the Core → Hands-Free (drill placed, automation by minute 3) → Close the Loop (minute 4) → First Plates → Something in the Void (scaffold revealed) → The Plan (deliver 10 Iron Plate, Ch. 1 unlocked). Ch. 1 — Copper, Too → Coal Country (Ember Hollow) → Rate, Not Pile (6 Iron Plate/min) → Gears Turning → Vector Core I → **Keel & Hull (10%)**. Ch. 2 — Timber! → Torque Pool → Brass Age → Glass Dunes → First Employee (Hauler granted ~60–75 min) → Vector Core II → **Cargo Hold (18%)**, Life Support started. Ch. 3 — Storm Reef → Let There Be Light → Second Employee (Miner ~2 h) → power/materials branches → **Life Support installed (28%)** → **Propellant Tanks (36%)** → **Main Engine (50%)** = MVP finale. Ch. 4–5 follow the same shape (anchor/Tender/Prospector, Alloy Foundry rate quest, Void Garden key + harvest quest, Phase Courier) to **Warp Drive (92%)** and **Quantum Anchor (100% of parts)**.

---

## 7. Completion % & the ship silhouette

Two honest numbers:

- **Ship %** = installed parts weighted per §3 (Keel 10, Cargo 8, Life Support 10, Propellant 8, Engine 14, Power Core 10, Nav 10, Shield 10, Warp Drive 12, Anchor 8 = 100%). Headline number: questbook header, chapter tabs, Void scaffold. Moves only at part installs — big, rare, celebrated jumps. MVP ends at 50%.
- **Questbook %** = main quests (full weight) + side quests (half weight) / total. Inside the book for completionists; never on the HUD.

The silhouette (in-world scaffold + questbook header, §8): installed parts solid + lit in age materials; current part ghosted teal/orange pulse with sub-component checklist; future parts dark outline with chapter name + Vector Key required. Tapping a part shows sub-components, feeding dimension and progress — the whole campaign plan on one screen, readable in 5 seconds.

---

## 8. UX: the ship is the questbook (Track C, adopted)

### 8.1 Ship in the world

The ship sits on a **docking spine above the cube in the Void hub** (portrait is tall — vertical stacking uses the aspect ratio; cube below, ship above, cyan beam between = the whole game in one screenshot). Sized ~1.5–2× cube width. **Ghost-first rendering:** full silhouette always visible as translucent cyan voxel ghost; delivered parts solid in age materials; scaffold itself grows per chapter. Slow bob (±2°, static with reduce-motion). During dimension runs the ship stays in the Void (fiction: the cube scouts, the ship waits; performance: never render it in dimensions) — presence via HUD ship chip + warp-out bank moment.

**Part delivery (≤4 s, tap-to-skip, Void only):** camera eases out → part lifts on the beam, bots escorting (rigid-part animation) → docks with thunk + teal particle ring + seam flash → brief systems test (engine puff, lights sweep, antenna ping) → chapter node stamps, next quest pins. Full version first install per chapter, short version after. Deliveries never submit mid-run.

Tap ship (generous volume) → questbook at current chapter; HUD chip and pause menu duplicate the path (never the only way in).

### 8.2 Questbook screen: chapter tabs + vertical spine (not a graph)

Track A's FTB-style graph canvas is **overruled** by Track C: free-form node graphs are a PC-mouse UI; on a portrait phone they become pinch-zoom spaghetti with sub-48dp targets. NeoCube's structure is mostly linear, so:

- **Pinned ship-silhouette header** (solid teal = done, orange pulse = current, ghost = future) does the graph's "where am I" job in one glance.
- **Chapter tabs** (one per chapter §2, horizontal scroll, current auto-centred): part icon + mini progress (3/5) + state; completed collapse to a check; future tabs show silhouette + "Needs: Electric age" — visible, not hidden. If two chapters are ever available in parallel, both tabs pulse; spine shows one chapter at a time.
- **Vertical spine:** quest nodes as ≥56dp rows on a one-thumb scroll path; completed ●+check, current ◐ larger + orange pulse + inline progress, future ○ ghost with costs visible, locked silhouette + unlock condition, optional side branches ◇ offset left/right. Branch sub-chains (Ch. 3+) render as two offset mini-spines converging on the AND-join node — dependency logic from §4, no crossing lines. Node states coded by **shape + icon + colour**, never colour alone.
- **Quest detail bottom sheet** (thumb-reachable): title, verb+number+why, have/need/rate/ETA per ingredient, bottleneck named (⚠ + text), source dimension, [📌 Pin objective] [🚀 Warp to source] (deep-links to that dimension card pre-selected — quest → dimension in two taps), Requires/Unlocks chips. Answers what / how much / where from / what it unlocks without leaving the sheet.
- Sticky action bar for the selected quest; back gesture closes sheet → questbook, never exits game.

### 8.3 HUD, dimension cards, feedback, notifications

- **Pinned objective chip** top-left: part icon + quest + progress; second line only for bottleneck/next action; tap → detail sheet. Counter rolls in place on progress; completion check-stamps and morphs to next quest; part-ready becomes orange "🚀 Engine ready — return to Void to install". Cargo gauge + Warp Charge count sit top-centre during expeditions and never compete with the chip; there is no instability meter. ≤4–5 big right-side action buttons unchanged (Albion controls).
- **Dimension card tags (the hopping engine):** if the dimension sources the pinned quest's missing unique resource → orange **"🚀 NEEDED FOR: <PART>"** tag with part icon + exact have/need. Else if it sources any available quest → teal "Feeds: <quest>" line. Else "Stockpile value: High/Med" — never blank. **At most one ship tag per card** (pinned quest wins). Of the 3 cards offered, at least one should source the pinned quest whenever possible; if none can (key not yet crafted), say so honestly ("Engine needs Storm Reef — craft the Storm Key: 10 Glass Lens, 15 Mechanism, 10 Brass Plate"). Locked dimensions show their Vector Key recipe, crafting progress, and the part they will feed. One icon per part, identical across tab/spine/HUD/tag/silhouette.
- **Celebration without nagging:** sub-quest = chip stamp + soft chime (<1 s, non-modal); part ready = orange chip + scaffold beacon, no popup; part installed = §8.1 docking; chapter complete = systems test + new cards announced. No modal reward popups; auto-claim sub-quests, manual Install tap only where the tap is the satisfaction.
- **Notifications:** questbook badge = count of *installable parts* only. No push notifications by default — with no offline accrual there is nothing to collect or miss. Never streak/expiry/guilt framing.
- **Accessibility:** spine rows ≥56dp, tabs/chip ≥48dp, sheet buttons ≥52dp; icon+shape+label everywhere; contrast ≥4.5:1; UI scale 100/125/150% reflows rows without truncating numbers; reduce-motion = static ship, cuts not camera moves, steady highlight not pulse; quest text in string tables (localisation-ready); one-handed throughout.
- **Active only:** no objective progresses while the app is closed. Save = exact frozen state; resume is instant and in place. No welcome-back screen, no offline summary.
- **Implementation (cheap):** data-driven definitions (§4); spine order = authored chapter lists, no graph-layout algorithm; ship = authored voxel part models + ghost-material variants + scaffold set, rigid parts, palette material, ≤8 scene materials, rendered only in Void; Kenney CC0 space kits greybox scaffold/crane/parts until voxel models land; part icons = rendered part thumbnails (most legible, free). Quest states + pinned ID + installed parts in the versioned save envelope; definitions versioned so updates can insert optional branches without breaking spines.

---

## 9. Finale: the launch + post-launch

Installing the Quantum Anchor (part 10) unlocks **Launch Preparation** — a quest chain, not a button (Track B shape, Track A Ch. 6 count of 5):

1. **Fuel the Ship** (Deliver Fuel Cells — Propellant Tanks pay off as a sink; a factory test).
2. **Charge the Warp Drive** (craft and bank a full Warp Charge store, then make one final expedition to any dimension and return; a factory + expedition test).
3. **Crew Aboard** (assign any 3 bots to ship stations; a bots test + farewell tour).
4. **Final Checks** (Optimise: factory ≥90% uptime for 2 min).
5. **Launch** (player-triggered any time after prep): voxel cinematic — the cube unfolds into the ship's cargo bay (the factory *becomes* part of the ship), Neo at the helm, warp flash, credits over a new starfield. ~60–90 s, skippable on repeat. Completion card: campaign time + stats, ship 100%.

A finite, satisfying ending that opens the post-game; nothing is reset or taken away. **Post-launch (Chapter 7, Deep Vectors):** procedurally-varied Deep Dimension cards framed as charting new space (alternate recipes, bot fleet modules, earned ship cosmetics, shrine upgrades); **second ship class** (e.g. wider Hauler-class hull, variant part costs emphasising different dimensions — NG+ reusing the roster, factory carries over, player-started); **free-build sandbox** toggle (unlimited resources, all dimensions — screenshot/community mode); contracts + expedition challenges continue, no expiry, no FOMO. Whether the launched ship additionally becomes a **second warp platform** (ship-as-platform endgame) is an open decision for Neonyne (master plan §9) — UX supports either; silhouette header becomes a "voyage log" post-launch. Default: launch finale + Deep Vectors, ship-as-platform only if playtest demand proves it (scope).

**Ship naming:** player names the ship at Keel install (Track C recommendation, adopted as default — cheap, high attachment; name appears on scaffold, questbook header, launch card, screenshots). Open decision for Neonyne to confirm (master plan §9); default yes, with a sensible generated name if skipped, renameable later.

---

## 10. Risks, scope guardrails, instrumentation

| Risk | Mitigation |
|---|---|
| Questbook becomes a railroad; sandbox dies | Branches from Ch. 3, side quests, contracts, free building always allowed — quests gate *unlocks*, never *permission to play*; overbuilding auto-completes later quests |
| Ship part = grind wall (Sandship lesson) | 3-run hard cap on unique resource (§5); bulk from automation; functional payoff per part; first part nearly free |
| Freshness frustrates stockpilers | Softened rule (§5): dimension-sourced only, but banked stock counts, no chapter expiry; clearly flagged on quest/card |
| Dimension feels like a shopping list | 4 revisit hooks (§3); hazard + modifier change behaviour, not just palette |
| Ship scope creep (interiors, crew sim, space combat) | Ship = scaffold + 10 bolt-on parts + launch cinematic. No interior, no combat, no navigation gameplay — explicitly out |
| Graph/spine unreadable on phone | Spine + tabs + silhouette header (§8.2); HUD shows one quest; book is for browsing |
| MVP ship looks unfinished | Locked silhouettes + age labels; 5 installed parts = 50% already reads as "half a ship" |
| Launch ends the game emotionally | Post-launch announced inside the launch sequence; Deep Vectors + second ship + free build |
| Content cost: 74 hand-placed quests | Quests are data; spine doubles as tutorial + balance gates; MVP ships Ch. 0–2 + Ch. 3 to Engine (~40 quests) |

**Instrumentation (from first playable):** quest start→complete time; stuck-quest rate (>2 sessions no progress); pin usage; side-quest take rate; runs-per-part and runs-per-Vector-Key (validate the 3-run cap); part-delivery session count; chapter completion funnel; % players who can state next part's needs (playtest prompt). Targets: spine quest median ≤1 session early, ≤3 late; no spine quest >2 sessions without a completion point.

---

## 11. Reconciliation log (what differed, what won, why)

| Disagreement | Resolution |
|---|---|
| Part count: A = 5 grouped deliveries (Keel&Hull, Cargo+Gear, Engine, Life+Nav, Warp+Deck); B = 10 parts; C = ~6 chapters/~24 quests (agnostic) | **10 parts (B) across 7 chapters + epilogue (A frame).** More install moments = more progress feedback; Landing Gear → Cargo visual, Command Deck → Anchor/launch prep. C's counts were illustrative, not a roster. |
| MVP cut: A = Ch. 0–2 + early 3 (Engine ghosted); B = parts 1–5 completable | **Ch. 0–2 + Ch. 3 through Engine install, parts 1–5 = 50%.** B's cut, expressed in A's chapters; a docked Engine beats a ghost as the closed-test finale. |
| Runs per part: A = ≥3–5; B = 2–3, hard cap 3 | **B wins: 2–3, hard cap 3** (§5). A's sizing risks the grind wall both tracks warn against. |
| Freshness: A = key ingredient only counts harvested this chapter; B = unique never from contracts | **Softened A:** unique resource must be dimension-sourced (never contracts/Recycler/rewards) but banked stockpile counts, no chapter expiry (§5). |
| Vector/part order: A = Vector then part; B = parts required for next Vector | **Loop:** Vector unlocks dims → parts → parts + components craft next Vector (§1). Part install is the celebration, Vector the gate. |
| Questbook UI: A = FTB graph canvas; C = chapter tabs + vertical spine | **C wins** (§8.2): graph is a PC-mouse UI; spine + silhouette header + detail sheet for portrait phone. A's dependency logic (§4) is retained underneath. |
| Ship placement: A = beside/above cube; B = next to/around/above; C = docked above on spine | **C: above the cube on a docking spine** — portrait aspect + screenshot readability (§8.1). |
| ~~Offline-cap reward: A = stasis at Keel; B = Life Support function~~ | **Superseded 2026-12-25:** no offline elements; Life Support = bot capacity + hazard resistance (§3). |
| Ship % weights: A = 5 groups; B = unweighted | **10-part weights summing to 100%, MVP = 50%** (§3/§7). |
| Finale: A = 5 launch quests; B = 4-step prep + launch; C = open question | **5-quest Launch chapter** (B's prep chain + Final Checks), then Deep Vectors/second ship/free build (§9). Ship-as-platform left as Neonyne decision. |
| Ship naming: C only | **Adopted as default yes** (name at Keel install), flagged as Neonyne decision (§9). |
| **2026-12-25 user decision: no greed/instability, no idle/offline, crafted dimension unlocks** | Instability/yield bonuses/Fracture/Clean Extraction/emergency auto-warp/Calm-Volatile cards removed; offline production/caps/welcome-back/stasis removed (active play only, exact-state save); Life Support function changed to bot capacity + hazard resistance; Cargo/Engine/Nav/Shield functions adjusted; dimensions gated by crafted **Vector Keys** (§3) with craft + first-entry quests; outbound warp consumes factory-produced Warp Charge, return free. |

*Sources: Tracks 07a/07b/07c in this folder; Track 03 (ages, Vectors, dimensions, bot timing, onboarding, reward rule, retention ethics); master plan (completely-free decision, MVP stages, budgets, accessibility, save architecture). Part costs and run counts are starting tuning targets for playtest, not final numbers.*
