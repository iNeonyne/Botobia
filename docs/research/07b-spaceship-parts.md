# NeoCube — Questbook Track B: Spaceship Parts × Dimensions × Resources

*Design track B, 25 Dec 2026. Builds on Track 03 (game design) and the master plan. New fixed decision from Neonyne: **the overarching goal is to build a spaceship. Different parts need resources from different dimensions, forcing dimension-hopping.** Completely free game, voxel art, five ages Scrap → Mechanical → Electric → Autonomous → Quantum, bots mid-game, no tower defence.*

## Executive summary

The spaceship is the questbook's spine. The cube is not just a factory — it is a **shipyard**: from the first minutes, a voxel ship scaffold sits in the Void hub next to (eventually around/above) the cube, and every age completes 2 ship parts that visibly bolt onto it. By launch, the player has built the ship they have been looking at for 15–25 hours.

Three rules make this work instead of becoming a grind wall:

1. **Every part needs one resource that only one dimension family supplies.** You cannot finish the ship from your favourite dimension. The questbook's "Feeds:" line on dimension cards (Track 03) now has a permanent target: *"Feeds: Main Engine — needs Magnetite (Storm Reef)."*
2. **Every part is functional, not a trophy.** Hull = more cube/storage space. Engine = faster warp charging. Life Support = bigger offline cap. Navigation = better dimension cards. Shielding = slower instability. Installing a part immediately changes how the game plays, so the grind pays rent.
3. **No part costs more than ~3 focused harvest runs of its unique resource**, and most of its bulk cost is common materials your factory already produces offline. Unique resources are the *reason to hop*; bulk materials are the *reason to automate*. If a part needs a 4th run, the numbers are wrong, not the player.

**Ship roster: 10 parts, 2 per age.** MVP (Scrap + Mechanical + early Electric, Vector I–II) covers parts 1–5 and 6 MVP dimensions. Launch sequence is the campaign finale; post-launch is Deep Dimensions + a second ship class + free build.

## How the ship fits existing systems

- **Vectors vs ship parts:** Vectors (Track 03) remain the age gates that expand the cube and unlock dimension tiers. Ship parts are the *visible goal* those Vectors serve. Each age: Vector unlocks the dimensions → dimensions supply the parts → installing both parts of an age is required (alongside the Vector components) to craft the next Vector. This closes the loop: you hop dimensions to build the ship; building the ship lets you hop further.
- **The scaffold:** a voxel ship frame in the Void hub, visible from minute ~10 (quest: "Lay the Keel"). Each part installs with a short animation and a permanent visual change — plating, engine glow, spinning nav dish, shield bubble shimmer. The ship is the progress bar you can walk around. It is also the store-page screenshot.
- **Questbook presentation:** one primary objective on HUD (unchanged). The questbook screen itself is the ship diagram: 10 part slots, each showing installed / in-progress (with exact missing resources and which dimension supplies them) / locked (age + Vector required). Tapping a missing resource highlights the dimension card that feeds it. No scrolling quest log; the ship *is* the log.
- **Warp Charge economy unchanged:** warping costs factory-produced charge; emergency warp free. Ship parts reduce friction (engine, nav, shield) rather than adding new currencies.

## The 10 ship parts

| # | Part | Age | Unique resource (dimension) | Function when installed |
|---|---|---|---|---|
| 1 | **Keel & Hull Plating** | Scrap | Ferrite + Copper (Rust Flats) | +Storage, ship scaffold becomes solid; unlocks shipyard view |
| 2 | **Cargo Hold** | Mechanical | Timber + Resin (Brasswood / Ember Hollow) | +Storage types, +offline storage cap |
| 3 | **Life Support** | Mechanical | Biomass + Ice Crystal (Fungal Deep* / Frostbloom†) | Offline cap 4h → 8h, efficiency +10% |
| 4 | **Propellant Tanks** | Electric | Oil → Fuel (Fungal Deep) | Warp Charge storage 3 → 5, cheaper Volatile warps |
| 5 | **Main Engine** | Electric | Magnetite (Storm Reef) + Sulfur (Ember Hollow/Fungal Deep) | Warp Charge production 2×, instability clock +2 min |
| 6 | **Power Core (Reactor)** | Electric→Autonomous | Charged Quartz (Storm Reef) | Power pool +150%, batteries charge in Void |
| 7 | **Navigation Array** | Autonomous | Data Shards (Frozen Archive) + Glass Lens (Glass Dunes) | 4th dimension card offered, free reroll ×2, shrine preview |
| 8 | **Shield Generator** | Autonomous | Titanium (Titanium Shelf) + Cryo Salt (Frozen Archive) | Instability rate −20%, hazard strength −25% |
| 9 | **Warp Drive** | Autonomous→Quantum | Fracture Crystal (Void Garden) | Anchor slots +1, Phase Courier unlock, Deep Dimension access |
| 10 | **Quantum Anchor / Star Sail** | Quantum | Phase Crystal + Chronite (Void Garden / Eventide) | Finale part: enables Launch; post-launch NG+ key |

\* Fungal Deep is MVP dimension 6 (early Electric in Track 03); Life Support quest starts in Mechanical with biomass from Brasswood understory nodes, completed once Fungal Deep opens — see pacing note below.
† Frostbloom is a post-MVP dimension; MVP Life Support uses Ice Crystal from Glass Dunes night-frost nodes (secondary resource) so MVP needs no extra dimension. When Frostbloom ships, it becomes the rich source.

### Part-by-part resource chains

Recipe rules honoured throughout: ≤2 ingredients early, ≤4 ever, chain depth ≤3 early / ≤5 capstone, small readable ratios. "Runs" = focused greedy-harvest runs in the unique-resource dimension at era-appropriate yield (see Tuning). Bulk/common costs are deliberately payable from stockpile/offline production.

| Part | Chain (raw → component → part) | Part cost | Unique-resource runs |
|---|---|---|---|
| 1. Keel & Hull | Ferrite Scrap → Iron Plate; Copper Nodules → Copper Wire; Iron Plate + Copper Wire → **Hull Panel** | 12 Hull Panel + 10 Iron Plate | ~2 Rust Flats runs (also the tutorial dimension — runs double as teaching) |
| 2. Cargo Hold | Timber → Plank; Resin → Sealant; Plank + Sealant → **Hold Crate**; Brass Plate (Copper+Zinc) → Frame | 8 Hold Crate + 6 Brass Frame | ~2 Brasswood runs |
| 3. Life Support | Biomass → Filter Mesh; Ice Crystal → Coolant Pack; Filter Mesh + Coolant Pack → **Life Cell** | 6 Life Cell + 10 Glass (Glass Dunes sand) | ~2 Fungal Deep / Glass Dunes runs |
| 4. Propellant Tanks | Oil → Fuel (Chemical Vat, +Sulfur byproduct sink); Iron Plate → Tank Shell; Fuel + Tank Shell → **Fuel Cell** | 8 Fuel Cell + 10 Steel Plate | ~2–3 Fungal Deep runs (oil nodes rich but clog hazard) |
| 5. Main Engine | Magnetite → Magnet Coil (with Copper Wire); Sulfur → Igniter; Magnet Coil + Igniter + Steel Plate → **Engine Block** | 4 Engine Block + 10 Motor | ~3 Storm Reef runs (the Electric-age expedition) |
| 6. Power Core | Charged Quartz → Charge Crystal; Battery + Charge Crystal → **Core Cell**; Core Cell + Circuit → Reactor Segment | 6 Reactor Segment | ~2–3 Storm Reef runs (revisit with Miner bots — feels different) |
| 7. Navigation Array | Data Shard → Star Chart; Sand → Glass → Glass Lens; Star Chart + Glass Lens + Circuit → **Nav Module** | 5 Nav Module | ~2 Frozen Archive runs + Glass Dunes stockpile |
| 8. Shield Generator | Titanium Ore → Titanium Plate; Cryo Salt → Coolant Cell; Titanium Plate + Coolant Cell + Control Core → **Shield Emitter** | 5 Shield Emitter | ~3 Titanium Shelf runs |
| 9. Warp Drive | Fracture Crystal → Warp Lattice; Titanium Frame + Warp Lattice → **Drive Ring Segment** | 6 Drive Ring Segment + 5 Control Core | ~3 Void Garden runs (Fracture-phase harvesting — greed loop at its purest) |
| 10. Quantum Anchor | Phase Crystal → Phase Frame; Chronite → Chronite Cell; Phase Frame + Chronite Cell + Quantum Core → **Anchor Core** | 3 Anchor Core + 1 Singularity Seed (Vector V component) | ~2–3 Eventide/Void Garden runs, endgame bots doing bulk |

Notes:
- **Two dimensions per part from Electric onward** (unique + supporting), so a part quest naturally alternates cards instead of camping one dimension. Same-archetype fatigue (−15% after 3 consecutive, Track 03) reinforces this.
- **Old resources stay relevant:** Iron Plate is in parts 1, 4; Copper Wire in 1, 5; Glass in 3, 7; Titanium in 8, 9. Early dimensions remain worth anchoring for bulk — which is what anchors/bots are for.
- **Byproducts get a home:** Sulfur (oil refining) feeds Igniters; the ship is the sink that makes byproduct management feel purposeful instead of punitive.

## Dimension roster

Identity formula per Track 03: 1 primary + 1 secondary + 1 hazard + 1 factory modifier. Names avoid direct Cube Warper copying. **MVP = 6 dimensions** (Scrap → early Electric, parts 1–5 completable). **Full launch = 10 named dimensions** across 8 archetypes with tier/modifier variants.

### MVP 6

| Dimension | Age unlocked | Primary (ship use) | Secondary | Hazard | Factory modifier |
|---|---|---|---|---|---|
| **Rust Flats** | Scrap (start) | Ferrite Scrap (Hull) | Copper Nodules | None (teaching) | — |
| **Ember Hollow** | Scrap | Coal (fuel/power) | Resin, Sulfur traces | Heat builds 2× | Smelters +30% |
| **Brasswood** | Mechanical (Vector I) | Timber (Cargo Hold) | Zinc, Biomass understory | Spore clog (light) | Biomass power +50% |
| **Glass Dunes** | Mechanical (Vector I) | Sand/Quartz (Glass, Lens) | Ice Crystal (night frost) | Heat + sand clog | Cooling free at night phase |
| **Storm Reef** | Electric (Vector II) | Magnetite (Engine), Charged Quartz (Power Core) | Copper (rich) | Power surges/brownouts | Batteries charge free |
| **Fungal Deep** | Electric (Vector II) | Oil (Propellant), Biomass (Life Support) | Sulfur | Spore clog (full) | Chemical Vats +30% |

### Post-MVP 4 (Autonomous → Quantum)

| Dimension | Age unlocked | Primary (ship use) | Secondary | Hazard | Factory modifier |
|---|---|---|---|---|---|
| **Titanium Shelf** | Autonomous (Vector III) | Titanium (Shield, Warp Drive frames) | Bauxite | Gravity pulses knock bots | Alloy Foundry +30% |
| **Frozen Archive** | Autonomous (Vector III) | Data Shards (Navigation) | Cryo Salt (Shield coolant) | Bots slow, pipes freeze | Cooling free |
| **Void Garden** | Quantum (Vector IV) | Fracture Crystal (Warp Drive), Phase Crystal (Anchor) | Rare ore | Gravity pulses, fast instability | Warp Charge builds 2× |
| **Eventide** | Quantum (Vector IV) | Chronite (Quantum Anchor) | Exotic Matter | Time dilation: hazards tick faster, yield +50% base | Chrono Buffer charges free |

Tier variants (Rich/Calm/Volatile cards, modifier rolls) multiply these 10 into 15+ card flavours without new art sets — palette + signature shapes per dimension (Track 03 art direction), variants shift palette temperature/density.

### Why revisit a dimension after its part is done

A dimension that only exists for one part is a checklist, not a place. Each dimension keeps four revisit hooks:

1. **Bulk relevance:** its resources feed later parts, machines, bots and Vector components (table above). Rust Flats iron never stops mattering; it just gets automated.
2. **Anchors:** leaving Miner/Hauler bots anchored turns a finished dimension into income — the revisit becomes a 2-minute collection check-in, not a re-grind.
3. **Contracts & shrines:** optional contracts sink surplus for alternate recipes/upgrades; one shrine per dimension gives a permanent small bonus, shown on the card, never required.
4. **Featured rotation + Volatile cards:** predictable weekly featured dimension (bonus density, nothing exclusive) and opt-in Volatile variants (7-min clock, up to +100% yield) make old dimensions the best place for a greedy run even in Quantum age. Fracture Crystals only spawn in the Fracture phase everywhere — late-game greed runs in early dimensions stay profitable.

## Tuning: no grind walls

Greedy-harvest run economics (Track 03 numbers): nodes hold 40–120 units; a standard 8–12 min run that pushes into Resonance/Fracture banks roughly **60–150 units of primary resource** era-appropriately (hand-mining early, drills/bots later), plus secondary. Part costs above are set so:

- **Unique resource: 2–3 runs per part, hard cap 3.** At 2 parts per age, that's 4–6 expedition runs per age — the dimension-hopping heartbeat — spread across an age lasting 1–6 hours. The rest of the age is building, automating and contracts.
- **Bulk cost: payable from production.** Common-material portions (plates, wire, motors, circuits) should already be flowing from the factory/offline by the time the unique resource lands. If the player is waiting on bulk, the questbook names the bottleneck and the fix is a factory decision, not another run.
- **First part is nearly free:** Hull Plating completes inside the tutorial arc (~15–25 min) from Rust Flats teaching runs. The player sees the ship become real before the first Vector.
- **Pacing across ages:** Scrap parts done by ~25 min; Mechanical by ~90 min (Life Support may finish just after Vector II opens Fungal Deep — intentional, it teaches "quest spans a Vector"); Electric parts by ~4 h; Autonomous by ~10 h; Quantum + launch 15–25 h. Matches Track 03 campaign length and MVP 3–4 h objective chain (parts 1–5 + Vector II).
- **Anti-wall valves:** Clean Extraction +10% and Fracture bonuses reward greedy runs with part progress; contracts can award *bulk* components (never unique resources — hopping stays mandatory); Recycler converts surplus into missing bulk at a loss; offline production fills bulk but **never unique resources** (no offline warping — the hop is the game).
- **Failure never deletes part progress:** installed parts are permanent; crafted components are banked items; emergency auto-warp loses only the run bonus. A bad run costs minutes, never a part.

## Finale: the launch

Installing the Quantum Anchor (part 10) unlocks **Launch Preparation**, a short quest chain instead of a button:

1. **Fuel the ship:** deliver Fuel Cells (Propellant Tanks finally pay off as a sink) — produced, not harvested; a factory test.
2. **Charge the Warp Drive:** hold Warp Charge at max through one Volatile run in any dimension — a greed test.
3. **Crew the bots:** assign Hauler/Miner/Builder to ship stations — a bots test, and a farewell tour of systems.
4. **Launch:** player-triggered, any time after prep. Voxel cinematic: cube unfolds into the ship's cargo bay (the factory *becomes* part of the ship — the emotional payoff of the whole premise), Neo at the helm, warp flash. Credits roll over the ship in a new starfield. ~60–90 seconds, skippable on repeat.

The launch is a **finite, satisfying ending** (master plan risk 10: ship a complete arc) that also opens the post-game. Nothing is reset or taken away.

## Post-launch loop

1. **Deep Dimensions (endgame):** procedurally-varied dimension cards with multipliers, restrictions and modifier stacks (Track 03 Deep Vectors), now framed as charting new space from the ship. Rewards: alternate recipes, bot fleet modules, ship cosmetics (earned, never sold — completely free game), shrine upgrades.
2. **Second ship class:** a new hull (e.g. a wider "Hauler-class" ship) with variant part costs emphasising different dimensions — NG+ that reuses the whole roster with new priorities, not new content multiplication. Optional, player-started, factory carries over.
3. **Free build:** sandbox toggle post-launch — unlimited resources, all dimensions, blueprint playground. Zero pressure, pure factory toy; also the screenshot/community mode.
4. **Contracts & featured rotation** continue as the check-in layer. Weekly expedition dimension available all week, no FOMO (Track 03 retention rules unchanged).

## MVP cut line

Ships in closed-test MVP: parts 1–5 (Hull, Cargo Hold, Life Support, Propellant Tanks, Main Engine), 6 MVP dimensions, ship scaffold + install animations for 5 parts, questbook ship-diagram screen. Parts 6–10 visible in the diagram as locked silhouettes with age labels — the full ship is always visible as the goal, even in MVP. That single screen sells the whole game.

## Risks specific to this track

| Risk | Mitigation |
|---|---|
| Part = grind wall (Sandship timer lesson) | 3-run hard cap on unique resource; bulk from automation; functional payoff per part |
| Dimension feels like a shopping list | 4 revisit hooks (bulk, anchors, contracts/shrines, featured/Volatile); hazard+modifier change behaviour, not just palette |
| Ship scope creep (interiors, crew sim, space combat) | Ship is scaffold + 10 bolt-on parts + launch cinematic. No interior, no combat, no navigation gameplay. Explicitly out |
| Questbook becomes a wiki | Ship diagram shows exact missing items + feeding dimension; tap resource → highlight card; bottleneck named |
| MVP ship looks unfinished | Locked silhouettes + age labels frame it as a goal; 5 installed parts already read as "half a ship" |
| Launch ends the game emotionally | Post-launch Deep Dimensions + second ship + free build announced in the launch sequence itself |

---

*Sources: Track 03 (dimension formula, ages, instability/greed tuning, bot caps, offline rules) and master plan §§2–3 (MVP scope, completely-free decision) in this folder. Part costs and run counts are starting tuning targets for playtest, not final numbers.*
