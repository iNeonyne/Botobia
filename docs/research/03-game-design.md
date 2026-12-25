# NeoCube — Game Design Research

*Track 3 of 6. 3D mobile factory game: factory inside a cube warping between dimensions; modded-Minecraft-style progression; early hands-on mining/building, mid-game bots; no tower defence; Albion-style controls (isometric third-person, tap-to-move/joystick, tap-to-interact, right-side action buttons); active play only.*

> **Decision note (2026-12-25, Neonyne): NO greed/instability-profit mechanic and NO idle/offline elements.** Superseded and removed: instability clock, yield bonuses for staying, Fracture Crystals, Clean Extraction bonus, emergency auto-warp, Calm/Volatile cards, Stabilisers, offline production/efficiency/caps, welcome-back, stasis. **Active play only** — the factory and bots run only while the game is being played; closing the app freezes the exact state. **Dimensions are unlocked by crafting items** (Vector Keys, §Dimension design). Run pressure now comes from crafted Warp Charge consumption, finite nodes, cargo/deployable limits, and dimension hazards as constant environmental modifiers — never from a profit timer. Sessions end when the player chooses, cargo is full, or charge is spent.

## Executive summary

NeoCube is an **active expedition-and-factory game**, not a tower-defence game and not an idle game. The player crafts a key to a new dimension, warps the cube in, harvests with Neo, drills and bots, feeds the factory, and warps home when the objective is done, cargo is full, or Warp Charge is spent. There is **no instability clock and no reward for staying longer**: yield is flat, hazards are constant environmental modifiers to build around, and leaving early costs nothing. The long-term pull is the questbook goal — **build a spaceship**, part by part, with each part needing a unique resource from a different dimension (see `07-questbook.md`).

Three nested goals structure play:

| Goal | Duration | Question |
|---|---|---|
| Expedition | One warp visit, player-paced | "What did I come here for, and is cargo full yet?" |
| Quest/objective | One session | "Can I finish this delivery/craft/unlock in this sitting?" |
| Ship part / age | Several sessions | "Which part am I building, and which dimension feeds it?" |

Progression uses **five ages — Scrap → Mechanical → Electric → Autonomous → Quantum** — because bots deserve their own age: they change how the player plays, not just what they own. **Dimensions are unlocked by crafting Vector Keys** from resources of dimensions already open plus a component proving the current age's system; each age also ends with ship-part installs and a crafted Vector Core that expands the cube. Target campaign 18–30 hours; meaningful unlock every 10–20 min early, 30–60 min late.

**Active play only.** The factory, bots and anchored outposts run only while the game is open and being played. Closing the app autosaves and freezes the exact state — no offline production, no welcome-back haul, no caps, no efficiency percentages. A short session is still satisfying because one expedition or one quest step completes in minutes and progress is permanent, not because anything accrued while away.

**MVP scope:** Scrap + Mechanical + early Electric, 6 dimensions (each gated by a crafted Vector Key), ~18–22 recipes, 10–12 machines, Hauler + Miner bots, ship parts 1–5, one anchored dimension, ~3–4 hours of objective chain. Everything else is later.

## Proposed design pillars

1. **Craft your way outward.** New dimensions are earned by crafting Vector Keys from what earlier dimensions provide. No timer, enemy or profit clock decides when a run ends — the player does.
2. **Every age removes a felt annoyance.** Hand-mining → drills; carrying → belts/haulers; refuelling → electric grid; revisiting → anchors/bots; storage/waste → quantum recycling. Never unlock a machine merely because it is faster.
3. **One objective, always legible.** HUD shows exactly one primary objective with progress and the current bottleneck named. The dimension card answers in <5 seconds: what do I get, what is the hazard, what does the warp cost, does it feed my current goal?
4. **Bots automate attention, not decisions.** Bots never choose destinations, design layouts, craft Vector Keys/ship parts or unlock tech. Player remains best at new things; bots win by parallelism while the player is actively playing.
5. **Mobile-readable simulation.** Global Torque/power pools instead of shaft/cable routing; proportional brownout instead of blackout; recipes ≤2 ingredients early, ≤4 ever; chain depth ≤3 early, ≤5 capstone only.
6. **Respect the interruption.** Autosave continuously, resume instantly at the exact frozen state, a completion point every few minutes, and zero penalty for closing the app at any moment — nothing ticks, decays or accrues while away.
7. **Retention by anticipation, not loss or idle hooks.** Visible next ship part and next Vector Key with exact costs, ship silhouette filling in, quest progress. No streaks, expiring rewards, decay, offline caps, or loss-framed notifications.

## Art direction: voxel (decided 2026-12-25)

Art style is **voxel**. Design implications:

- **Chunky voxel clusters, not fine voxel detail.** Concept-art density (tiny cubes, busy surfaces) will not read on a phone at isometric distance and costs performance. Build characters, machines, bots, trees and nodes from large, clean voxel blocks with strong silhouettes — readable at arm's length, in sunlight, at minimum zoom. If a machine's function isn't guessable from its silhouette + one accent colour, simplify it.
- **Readability is a design system, not polish.** One accent colour per resource/machine family (teal/cyan + orange identity palette; glowing cyan warp core as the focal point); hazard states (clog, heat, brownout, disabled bot) shown by a single pulsing icon + emissive voxel swap on the exact tile, never by subtle texture change. Nodes glow in their resource colour; richness shown by cluster size/crystal count, not text.
- **Dimension identity via voxel palettes.** Each dimension archetype gets a distinct voxel palette + signature shapes (e.g. Copper Graveyard: rust/orange blocks, broken machine husks; Frostbloom: white/pale-blue, chunky ice crystals; Azurewood: teal cube foliage, glowing orange fruit). Palette + silhouette must identify the dimension in a thumbnail — this is also what makes dimension cards visually scannable.
- **Ages read through voxel materials.** Scrap = rusted browns, exposed gears; Mechanical = brass/wood; Electric = copper coils, blue insulation, lamps; Autonomous = white ceramic, orange bot shells; Quantum = black glass, violet emissive, floating voxel shards. Age recognisable from a screenshot.
- **Grid honesty.** Voxel blocks align to the cube's build grid; ghost previews, snap placement and blueprint stamps are literal voxel outlines. Bots and Neo use chunky proportions (big boots/pickaxe/backpack core) so tap targets and facing direction read clearly under Albion-style controls.

## Core loop: Craft Key → Warp → Harvest → Build → Ship Part → Craft Next Key

**Check the questbook's next ship part → see which dimension feeds it → craft that dimension's Vector Key if locked → spend Warp Charge to warp in → scout and tap-mine/deploy harvesters → feed the cube factory → work around the dimension's hazard → warp home when the objective is done or cargo is full → process, deliver the part, craft the next key.**

Between expeditions the cube sits in a calm **Void/Hub** state: no timer, no hazards — building, crafting and planning happen here, and the ship scaffold above the cube shows exactly what is being built toward. Warping is always a deliberate, player-timed choice. Nothing in the game rewards staying in a dimension longer, and nothing punishes leaving.

### Standard expedition (player-paced, satisfying exit any time)

Mobile sessions are short and interruptible; one benchmark summary puts the median session around 5–6 minutes, several times a day (https://salutgames.net/blog/short-session-games), other analyses put it at 3.1–5.1 minutes depending on market (https://egmatic.com/blog/mobile-game-ui-design-patterns-that-convert, https://gamedesign.gg/articles/mobile-game-design/). Treat these as directional. Consequence: an expedition must be worthwhile well before every node is exhausted, and resumable exactly where it was left.

| Phase | Player action | Feedback |
|---|---|---|
| Arrival | Cube materialises; tap-to-move/joystick out; 3–5 glowing nodes within one screen | Dimension banner, hazard + modifier icons, quest tracker ("NEEDED FOR: ENGINE 14/20") |
| Hands-on harvest | Tap node → auto-path and mine; right-side buttons Mine / Deploy / Recall | Node depletes in 4–6 hits; quest progress within 60s |
| Set up | Place 1–3 portable harvesters/intakes; check smelter/assembler queues | Raw → parts conversion starts; cargo gauge filling |
| Work the field | Bots auto-harvest (mid-game); player manages power/heat/clog and scouts richer nodes | Flat yield throughout — richer nodes are farther away, not time-gated |
| Wrap up | Objective met, cargo full, or player done → warp home (return is always free) | Haul summary; nothing lost, nothing left behind |
| Bank & build | Process haul; deliver quest/part; craft next Vector Key or queue production | Clean session ending: warp again / build / close safely |

Short variants: **5-minute session** (one quest step or one focused harvest in an unlocked dimension), **20-minute build session** (Void, redesign floor, craft keys/parts). Closing the app mid-expedition freezes everything exactly; reopening resumes in place.

### What replaces run pressure

No instability, no yield bonuses, no emergency auto-warp. The constraints that shape an expedition are all things the player can see and plan around:

- **Crafted Warp Charge:** each outbound warp consumes 1 charge produced by the factory during active play (below). Charge is a production output, not a real-time cooldown and not a profit timer.
- **Finite nodes + cargo capacity:** nodes deplete; cargo/deployable capacity fills. "Full" is the natural, satisfying end of a run.
- **Dimension hazards as constant environmental modifiers:** heat, spore clog, surges, gravity pulses — present from arrival, mitigated by machines, gear and ship parts (e.g. Shield Generator), never escalating to force an exit.
- **Ship-part needs:** the questbook names the resource and dimension; that purpose, not a clock, is why the player hops.

Satisfactory is the reference pole — "no fail state and no clock," progression via milestone tiers gated by Space Elevator phase deliveries (https://slashkeys.com/guides/satisfactory/walkthrough, https://satisfactory.fandom.com/wiki/Milestones). NeoCube adopts that calm delivery spine directly, with ship parts as the phases and crafted Vector Keys as the dimension gates. Warptorio2's punitive warp timer and its degenerate safe-idle meta (https://mods.factorio.com/mod/warptorio2/faq; https://mods.factorio.com/mod/warptorio-space-age/discussion/68b9ebed695f0a2b428f48e7) are explicitly rejected: no timer, and no idle play to degenerate into.

### Warp costs

No real-time cooldowns. Outbound warping costs **1 Warp Charge**, crafted/produced by the cube factory during active play (~90s of powered production early, store 3 → 5 with Propellant Tanks). Charge ties expedition frequency to factory health — a factory decision, not a waiting timer; early game grants enough charge that it never blocks the tutorial arc. **Return warp to the Void is always free** — the player can never be trapped or taxed for leaving. Fresh nodes each visit; nothing left behind is ever lost (deployables/bots/items auto-recall — deliberately rejecting Warptorio's left-behind rule). Repeating a dimension is allowed and expected (part resources take 2–3 runs); there is no depletion penalty for returning.

## Dimension design

**Identity formula: 1 primary resource + 1 secondary + 1 hazard + 1 factory modifier.** If a dimension can't be described in one sentence, it isn't distinct enough for mobile. Cube Warper advertises 20+ dimensions (https://www.curseforge.com/minecraft/modpacks/cube-warper) — right for a PC modpack, scope/readability risk on mobile. NeoCube: **8 archetypes** recombined by tier/modifiers (10–12 named variants at full launch; 6 in MVP). Variety from modifiers first, new worlds only when they add a new hazard or factory verb.

| Dimension | Primary | Secondary | Hazard | Factory modifier |
|---|---|---|---|---|
| Copper Graveyard (desert) | Copper | Scrap / silicon sand | Heat builds 2× faster | Smelters +30% |
| Frostbloom Fields | Ice crystal / water | Biomass | Bots slow, pipes freeze (clog) | Cooling free |
| Brine Deep | Salt / chemicals | Oil precursor | Corrosion wears deployables | Chemical plants +30% |
| Azurewood | Wood / resin | Fibre | Spore clog on intakes | Biomass power +50% |
| Void Garden | Void Crystal | Rare ore | Gravity pulses knock bots/items | Warp Charge builds 2× |
| Ember Core | Coal / sulfur | Iron (rich) | Extreme heat | Power generation +50% |
| Static Storm | Charged quartz | Copper (rich) | Power surges / brownouts | Batteries charge free |
| Verdant Ruins | Stone / concrete mix | Ancient components | Overgrowth blocks nodes | Builder bots +30% |

(Names partly echo Cube Warper's gallery — Copper Graveyard, Frostbloom, Blood Ocean, Azurewood: https://www.curseforge.com/minecraft/modpacks/cube-warper/gallery. Rename to avoid direct copying.)

Resource rules:
- **One dimension = one bottleneck solved.** The card says exactly which contract/upgrade it feeds.
- **Nodes finite per visit, generous in total** (e.g. 40–120 units) — depletion forces movement within the run.
- **Rich nodes spawn farther from the cube.** Effort = distance and hazard exposure, not a clock or enemies.
- **No mandatory setup repetition.** A Cube Warper reviewer's main complaint was rebuilding a stone generator in almost every dimension (https://moddex.gg/modpack/cube-warper/reviews/5115). Deployables must be one-tap and auto-connect to cube intake; if setup takes >30s, the run is too short for it. Mid-game upgrade: saved expedition loadout auto-deploys on arrival.

**Gating — dimensions are unlocked by crafting Vector Keys.** Each dimension beyond the starting Rust Flats has a **Vector Key**: a permanent crafted device installed in the Warp Core. Its recipe combines a signature resource from an already-unlocked dimension with a component proving the current age's system (e.g. Ember Key from Rust Flats iron/copper; Storm Key needs Glass Lenses, so Glass Dunes comes first). Crafting a key is a questbook quest; first entry to the dimension is the next quest, teaching its hazard and signature resource. Keys are never consumed, never sold, and never awarded by contracts/offline play — the player makes every door they walk through. Cube Warper's craftable vectors granting dimension access are the inspiration (https://moddex.gg/modpack/cube-warper/reviews/5115); NeoCube makes each key dimension-specific so the questbook can point at exactly one next door. Full key table: `07-questbook.md` §3.

Optional **Shrines/Anomalies**: one per dimension, permanent small bonus (e.g. "+5% harvester speed"), never required, always shown on the card.

**Dimension card UI** must show: resources with richness, hazard, factory modifier, shrine, warp charge cost, and a mandatory **"Feeds:"** line naming the current quest/ship part it advances (or "Stockpile value: High" — never blank). Icons + colour + text, never colour alone. Locked dimensions show the Vector Key required, its recipe, and progress toward crafting it.

## Fail states without tower defence

Core principle: **failure costs time or efficiency — never progress, and never a bonus, because there are no run bonuses.** Every state readable on a phone, fixable in 1–2 taps.

| Fail state | Trigger | Effect | Recovery | Lost |
|---|---|---|---|---|
| Heat Overload | Heat meter full | Smelters/assemblers pause in sequence | Tap Vent (30s cd), Heat Sink, or warp; auto-vents slowly | Production time |
| Intake Clog | Spore/frost/overgrowth, mixed items | One intake lane stops; pulsing icon on exact tile | Tap clog → cleared in 3s; later auto-filter | Throughput on one lane |
| Power Brownout | Demand > supply | All machines slow proportionally (60% power = 60% speed), lights dim | More generation/battery, pause a machine, or accept | Speed only |
| Bot Disabled | Hazard (pulse/freeze/surge) | Bot stops, beacon icon | Tap → reboot 5s; auto-reboot upgrade later | Bot uptime; bots never destroyed |
| Deployable Wear | Corrosion/heat | Efficiency drops to 50% floor | Repair tap (Scrap) or recall; auto-repair in Void | Efficiency only |
| Contract Unfinished | Not finished | Stays open indefinitely; no expiry | Finish whenever | Nothing |

Proportional brownout follows Factorio's electric system, where insufficient power slows all machines proportionally (https://wiki.factorio.com/index.php?title=Electric_system&oldid=207508) — far more mobile-friendly than total fuse trips: the factory visibly limps and the fix is obvious. Deliberately absent: enemies, turrets, walls, core HP, player death, item loss on warp.

## Progression: five ages

Central rule: **every age removes an annoyance already felt, introduces one new decision, and automates one previously manual job.**

Reference lessons:
- **Factorio:** each science pack consumes earlier systems' products, so tiers prove you automated the previous stage; oil is a wall, not just a resource (https://game.lb-product.com/en/games/factorio/guides/factorio_progression). NeoCube: each Vector Key requires a signature resource from an unlocked dimension + one component proving the age's system; each ship part requires a unique resource from its dimension.
- **Satisfactory:** frequent milestones + occasional large phase deliveries unlocking tier groups (https://satisfactorybase.com/guides/tiers-milestones, https://satisfactory.fandom.com/wiki/Milestones). NeoCube: objectives = milestones, ship parts = Space Elevator phases, Vector Keys = dimension gates.
- **Create (mod):** material ages (Andesite → Copper → Brass → Precision) are more memorable than numbered tiers (http://tech.9minecraft.net/create/progression-guide-andesite-brass-train/). NeoCube ages change materials/colours visibly: rusted scrap → brass/belts → copper coils/blue insulation → white ceramic/orange bot shells → black glass/violet light. Recognisable from a screenshot.
- **Mekanism:** Basic→Ultimate factory tiers process 3/5/7/9 items in parallel, replacing walls of machines (https://forgebase.johnhalls.com/atm10/mods/mekanism/guide/5.0). NeoCube: machines **upgrade in place** (Mk II = 2 parallel lanes, Mk III = 3 lanes/efficiency); never require 4 copies of a machine to reach the next Vector. Cube space is a puzzle, not repetition.
- **GregTech:** readable power ladder (voltage ×4 per tier), overclock = 2× speed for 4× power (https://wiki.gtnewhorizons.com/wiki/EU). Borrow the ladder and the speed/efficiency choice, not explosions or voltage mistakes: wrong connection shows "Needs Electric power" and pauses safely. Overclock modes: Efficient 0.75× speed/0.5× power; Normal 1×/1×; Overclocked 1.75×/3× + heat.

### Progression table

| Age | Target time | New dimensions / resources | Key machines & unlocks | Annoyance removed | Age gate (Vector Core) |
|---|---|---|---|---|---|
| **0. Scrap** | 0–25 min | Rust Flats (Ferrite Scrap, Copper Nodules, Stone); Ember Hollow (Coal, Resin) | Hand Bench, Scrap Furnace, Burner Drill, Storage Crate, Cube Core | — (teaches mine/smelt/build by hand) | **Vector Core I:** 20 Iron Plate, 10 Copper Wire, 5 Gear |
| **1. Mechanical** | 25–90 min | Brasswood (Timber, Zinc); Glass Dunes (Sand, Quartz) | Steam Crank/Waterwheel (Torque pool), Belt, Inserter Arm, Press, Mixer, Saw, Mechanical Drill, Hauler Bot | Carrying between machines; hand-crafting plates/gears/wire | **Vector Core II:** 30 Brass Plate, 15 Mechanism, 10 Glass Lens |
| **2. Electric** | 1.5–4 h | Storm Reef (Magnetite, Salt); Fungal Deep (Biomass, Sulfur, Oil) | Generator, Battery Bank, Electric Furnace, Assembler, Chemical Vat, Pump/Tank, Miner Bot, Builder Bot | Refuelling each machine; waiting at one station; hand-mining common ore | **Vector Core III:** 25 Motor, 20 Battery, 10 Circuit, 5 Sulfur Crystal |
| **3. Autonomous** | 4–10 h | Titanium Shelf (Titanium, Bauxite); Frozen Archive (Cryo Salt, Data Shards) | Bot Dock Mk II/III, Anchor Beacon, Tender + Prospector Bots, Alloy Foundry, Refinery, Logistics Port, Blueprint Table, Sorter, Recycler | Revisiting old dimensions for bulk; manual load/unload; rebuilding repeated layouts | **Vector Core IV:** 20 Titanium Frame, 15 Control Core, 10 Coolant Cell, 5 Data Shard |
| **4. Quantum** | 10–25 h | Void Garden (Phase Crystal, Antimatter Motes); Eventide (Chronite, Exotic Matter) | Quantum Assembler, Matter Recycler, Phase Gate, Chrono Buffer, Singularity Reactor, Vector Forge | Storage limits, byproduct disposal, warp friction, bottlenecks | **Vector Core V / ending:** 10 Quantum Core, 10 Phase Frame, 5 Chronite Cell, 1 Singularity Seed |

Post-ending: **Deep Dimensions** — repeatable procedurally-varied dimensions unlocked by crafted Deep Keys, with restrictions/modifiers. Endgame without another tech tree.

Each Vector Core completion must be dramatic and physical: cube floor expands (e.g. 8×8 → 12×12 → second floor), new bot type/cap, faster Warp Charge production, visible exterior change. Each Vector Key craft is smaller but still physical: the key slots into the Warp Core and the new dimension's card lights up. The player *sees* progress — matters more on mobile than a tech-tree node.

**Economy discipline:** 12–14 raw resources, 22–28 intermediates, 8–10 finished components, 5 Vector Core components, ≤2 genuinely new raw resources per age. Every new item must appear in ≥3 recipes or be a Vector/objective component, else reuse an existing item. Old resources stay relevant with changing roles (iron: main material → cheap bulk; coal: fuel → carbon for steel/filters/batteries; stone → concrete/insulation/shielding). Late recipes use compacted forms (1 Dense Iron Block = 20 Iron Plates) instead of demanding thousands of weak resources. Core chains stay short, e.g. `Ferrite Scrap → Iron Plate → Gear/Rod/Mechanism`, `Copper → Ingot → Wire → Coil → Motor`, `Zinc + Copper → Brass → Brass Plate → Mechanism`.

**Power as pools, not wiring:** Mechanical = global Torque pool (Drive I 30, Drive II 60); Electric = kW pool (Generator 40 kW, Improved 100, Geothermal/Storm 250, Quantum 1,000; machines 2–15 kW). Capacity decisions, not cable routing. Keep generators/batteries/lights/brownout visuals so power doesn't become an invisible number.

Machine roster highlights per age are in the table; notable specifics: Storage Crate holds 4 item types ×100; player hand-mines only ~60–100 items total in the opening (more = tap-grind); Assembler handles 2-ingredient components (motors, circuits, bot parts); Anchor Beacon leaves bots + outpost working in a dimension while the player plays elsewhere (active session only — everything freezes when the app closes); Blueprint Table stamps repeated machine groups; Recycler converts surplus/byproducts to Scrap/Carbon/Flux at a loss.

## Bot design

Principle: **bots automate attention, not decisions.** Player still decides dimension, node, route, blueprint, priority, power allocation. Bots never discover objectives, craft Vector Keys/ship parts, activate shrines, collect unique quest items, or warp independently.

Order matters: **Hauler first** (solves carrying, the annoyance felt by late Mechanical; granted via objective reward with a route-setting tutorial), **Miner second** (early Electric, after drills/belts are understood), **Builder third** (mid-Electric, after manual layout is learned). Warning from Mindustry: a Mono mining unit outputs ~2.33 items/sec before travel — comparable to ~6 Mechanical Drills (https://mindustry-unofficial.fandom.com/wiki/Mono) — an early unrestricted miner obsoletes drills, belts and hand-mining at once. NeoCube's first miner must be valuable because it works *while the player does something else*, not because it out-mines everything.

| Bot | Unlock | Job | Starting performance | Limitation |
|---|---|---|---|---|
| Hauler | Late Mechanical, ~60–75 min | Move items between two marked points | Carry 20, 3.2 m/s, 90s battery | One route + one item filter; can't mine/build |
| Miner | Early Electric, ~2 h | Mine player-marked node → linked crate/port | 0.35 items/s, carry 20, 120s battery | Marked nodes only; hardness limit; slower than player/drill |
| Builder | Mid-Electric, ~2.5–3 h | Build player-placed ghosts/blueprints from storage | 1 machine / 8s | Can't design layouts; first-of-kind needs confirmation |
| Tender | Autonomous, ~4–5 h | Refuel/repair/battery-swap/urgent loads inside cube | Carry 10, cube-only | Small capacity; can't replace belts for bulk |
| Prospector | Autonomous, ~5–6 h | Survey, reveal node richness, mark rares, surface samples | 35 m radius | No bulk mining; rares still need player/Miner |
| Phase Courier | Quantum, ~12 h | Teleport small high-value loads between anchors | Carry 5, 20s cooldown | Terrible bulk throughput, expensive power |

**Caps (three simultaneous limits):** dock slots, command bandwidth (active bots), anchor limit.

| Stage | Active bots | Anchored dimensions | Bots/anchor |
|---|---|---|---|
| Mechanical | 2 | 0 | 0 |
| Electric | 6 | 1 | 3 |
| Autonomous | 14 | 2 | 6 |
| Quantum | 24 | 3 | 8 |
| Deep Dimensions | 32 max | 4 | 10 |

Hard cap ~32 visible bots protects performance, pathfinding and readability; further progression improves speed/capacity/charging, not count. Type limits within cap: Miners ≤40%, Haulers ≤40%, Builders ≤4, Tenders ≤4, Prospectors ≤2, Couriers ≤3 — prevents all-Miner fleet as the only strategy.

**Upgrades by fleet module, never per-bot** (selecting 20 individual bots is poor mobile UX): Cargo 20→35→50; Speed 3.2→4.0→4.8 m/s; Battery 90–120s→180→300s; Miner rate 0.35→0.55→0.80/s; Builder 8→5→3s/machine; Charge 20→15→10s. Mk II costs Motors+Batteries, Mk III Control Cores+Titanium Frames.

**Anti-trivialisation:**
- Player mining ~1.2 items/s basic → 2.5/s upgraded; Miner Mk I 0.35/s; Mechanical Drill 0.6/s; Electric Drill 1.0/s; Quantum Extractor 2.0/s (suitable nodes only). Bots win by parallelism.
- **Hardness gates** per bot tier (Scrap/Mechanical → Magnetite/Sulfur/Oil → Titanium/Bauxite → Phase Crystal/Chronite). Owning many bots can't skip a dimension's progression.
- **Charging throughput** is the real limiter, as in Factorio's logistic network where roboport charging queues throttle robots (https://wiki.factorio.com/Logistic_network): Dock Mk I/II/III = 2/4/6 pads, charge 10–20s, low-battery bots slow to 60%, never stranded.
- **Belts stay best for bulk:** belt ~2 items/s vs Hauler 20 items/30s round trip ≈ 0.67/s. Belts = continuous bulk in cube; Haulers = awkward routes/outposts; Tenders = urgent small; Couriers = rare components.
- **Anchors scarce** (1 dimension initially): choosing where to leave miners is a real decision. Anchored production needs storage, power cells/generator, Logistics Port, periodic visits.
- Miners deposit into **local** storage, not global — drills, belts, haulers and outposts stay meaningful.
- Standing orders late-game ("mine Primary, return when full") run only while the game is being played; there is no AFK/offline bot work, so bots never substitute for playing.

## Recipe complexity limits

| Rule | Scrap–Mechanical | Electric–Autonomous | Quantum |
|---|---|---|---|
| Ingredients/recipe | 1–2 | 2–3 | 3–4 max |
| Chain depth from raw | ≤3 | ≤4 | ≤5, capstone only |
| Outputs | 1 | 1, occasionally +byproduct | 1 + recoverable byproduct |
| Cycle time | 2–6s | 4–12s | 8–20s |
| Batch | 1–5 | 1–10 | 1–5 high-value |
| Fluids/recipe | 0 | ≤1 | ≤1 |

No ordinary recipe needs 5 ingredients; make advanced components from more-processed ingredients, not more icons. Ratios small and readable (1→1, 2→1, 1→2, 3→2, 5→4 for efficiency) — never LCM puzzles. Recipe UI shows inputs, time, power; pinned objective shows need, current rate/min, ETA, and **bottleneck by name** — worth more on mobile than a production calculator. Evoke modded-Minecraft depth through branching/recombination, not chain depth (modpack players have JEI, big screens, keyboards, hundreds of hours; NeoCube players have a phone).

**Byproducts:** Factorio advanced oil processing outputs three fluids at once and stalls entirely if one backs up (https://wiki.factorio.com/index.php?title=Oil_processing&oldid=207868) — a great PC puzzle, a mobile frustration trap. NeoCube rules: none before Electric; one per recipe; immediate use/disposal unlocked simultaneously; dedicated buffer; full buffer slows machine to 25%, never stops it; Recycler/vent always disposes at a loss (Satisfactory's AWESOME Sink is the universal-outlet precedent: https://guides-factory.com/guides/satisfactory-fluid-by-product-water-recycling-management-guide). Byproducts are opportunities, not traps.

**Alternate recipes** are optional efficiency choices (Cast Gear cheaper/slower vs Precision Gear faster), unlocked via exploration/contracts/Prospector finds — never required, never behind random drops.

## Quest / objective structure

HUD: **exactly one primary objective** (name, progress, bottleneck, [Pin recipe] [Show machine]), up to 3 checklist substeps, one optional contract. No scrolling quest log in normal play. FTB Quests shows the dependency-graph structure modpacks use (https://minecraftmodwiki.com/en/mods/ftb-quests/); NeoCube borrows the structure, presents one guided objective instead of a quest-book canvas. GregTech-style packs run hundreds of quests with rewards being next-step parts that "never skip a tier" (https://www.curseforge.com/minecraft/modpacks/gregtech-restored) — adopt the reward rule at mobile scale: ~8–12 quests per age, reward = exact components for the next step.

Rotate objective types to avoid "craft X" repetition: Gather, Build, **Automate** (produce N/min — teaches rates; measure short rolling average, not perfect ratios), Explore/survey, Deploy (assign bot route), Deliver (ship-part components), Optimise (80% uptime for 2 min), Choose (pick one of two optional upgrades). Within an age, 2–3 secondary objectives can be done in player-chosen order; only the primary is displayed. Optional contracts sink surplus and fill short sessions (deliver 100 plates → Battery Cells; recycle 50 → alternate recipe; survey → rare node marker) but never award exclusive progression components, or they become mandatory chores.

Each chapter finale is a 5–7 step chain: craft the next Vector Key → first entry to the new dimension → build signature machine → automate signature component → deploy/upgrade bot system → deliver ship part(s) → craft Vector Core → cube expansion/transformation.

Quest text = **verb + number + why** ("Smelt 20 Iron Plate — unlocks Assembler"); the why is the unlock preview. Auto-complete/auto-claim during onboarding; manual claim only where claiming is the satisfying spend moment (ship parts/Vector Cores). Every post-Tier-1 quest completable in one short session, or labelled a project ("~3 sessions") for honest expectations. Stuck detection: quest active >2 sessions with no progress → contextual hint/ghost layout, don't wait for a wiki visit.

## Session design (active play only)

**No idle elements.** Production, bots and anchored outposts run only while the game is open. Closing the app freezes the exact state; reopening resumes it. There is no offline yield, no welcome-back screen, no cap to hit and nothing to collect — a session's value comes entirely from what the player does in it. Short sessions work because objectives are sized to complete in minutes and all progress is permanent.

| | Short session (5–10 min) | Building session (15–40 min) |
|---|---|---|
| Intent | "One quest step / one focused harvest." | "Redesigning / expanding / entering a new dimension." |
| Actions | Warp to the dimension the pinned quest names → harvest → warp home → deliver/craft | Craft Vector Key → first entry → place/re-route → test throughput → deliver ship part |
| Must contain | Visible progress in first minute, one completed step, clear next objective | One new problem, one layout puzzle solved, one unlock or near-unlock |
| Must not contain | Menu archaeology, inventory sorting, warp animation >3s, waiting on timers | Dead waiting, mandatory hand-mining grind |
| Exit state | Exact state saved; next goal pinned | Same + half-finished project saved as ghost/blueprint |

Expedition arc: **arrive → harvest toward the named objective → set up deployables/bots → cargo fills / objective completes → warp home free → process and deliver.** Completable at every minute mark — interruption at any point loses nothing, because the state freezes as-is and yield never depends on how long the player stayed.

Pacing numbers: first meaningful win <90s from first launch; completion points every few minutes; Warp Charge produced actively and never a wall-clock cooldown; hand-mining satisfying for first ~30–60 min total, then rapidly obsoleted by drills/bots. Non-negotiables: continuous autosave, instant resume to exact state (not main menu), no punishment for closing mid-action, fast cold start to playable.

## Save & interruption (no offline simulation)

Save = exact state, versioned, autosaved continuously and on pause/background. On load, the game resumes precisely where it froze: same dimension, same cargo, same queues, same bot orders. **No time-away calculation of any kind** — no offline production, no decay, no expiry, no clock-cheat surface. This deletes the entire offline-sim/welcome-back/cap apparatus (and its bugs) from the design and the codebase. Anchored outposts and bots work while the player is active elsewhere in the game; when the app closes, they freeze with everything else.

## Onboarding / tutorialisation

Reference lessons:
- **Factorio:** Wube's retrospective (FFF #241) found new players spent ~30–45 min in the old tutorial before reaching automation; shipped freeplay teaches exactly one transport verb at a time (hand-carry → adjacency → belt+inserter → train → robots), gated by research, with refuelling irritation as designed motive for electricity (https://teemo.dev/game-design/factorio/systems/onboarding-and-first-session/). Steal one-verb gating, annoyance-as-motivation and ghost placement; compress 35–60 min to first closed loop into ~8–12 min — mobile won't grant an hour.
- **Satisfactory:** Tier 0 is the tutorial — six sequential HUB upgrades, each unlocking exactly the next building; then Tiers 1–2 open with player choice; onboarding skippable (https://satisfactory.fandom.com/wiki/Milestones). Best model for NeoCube's spine: sequential Cube Core ladder for ~6 steps, then branching tiers; every milestone shows unlocks before payment.
- **Mindustry:** tutorial sectors as objective checklists; campaign sectors ordered to match research so each sector matches your unlocks — "a campaign that teaches you instead of testing you" (https://blog.manugames.com/mindustry-v8-a-factory-game-fan-s-guide-to-your-first-hours-on-serpulo/). NeoCube: dimensions are sectors; first 4–5 dimensions are a teaching sequence (one resource + one machine each, needed node visible from cube on arrival); environmental pressure (finite nodes, hazards, cargo limits) replaces wave pressure.
- **Modded Minecraft quest books:** quest = manual (https://minecraftmodwiki.com/en/mods/ftb-quests/, https://www.curseforge.com/minecraft/modpacks/cube-warper). Cube Warper's book is reportedly very linear; NeoCube linear for Scrap–Mechanical, then branching.
- **Mobile FTUE generally:** real gameplay in 10–20s, one mechanic per step, session one ends with visible win + visible next goal, permissions deferred until after first win; FTUE completion >80% associated with roughly double D1 vs leaky tutorials (directional benchmarks: https://www.gametactics.io/blog/mobile-game-retention-benchmarks).

### First 5 minutes script

No account/permissions/settings before play. Movement taught by a node 5 metres away, not a joystick diagram.

| Time | Beat | Verb taught | Withheld |
|---|---|---|---|
| 0:00–0:20 | Cold open inside dim cube, Core pulses, quest "Mine 5 Ferrite", node glows outside hatch | Tap-to-move (implicit) | Everything; HUD = quest + count |
| 0:20–1:00 | Tap node, mine, chunks fly in, counter 1/5…5/5 | Mine, collect | Crafting |
| 1:00–1:45 | "Feed the Core" — Ferrite drains in, cube lights up, hatch opens. **First win.** Reward: Portable Drill blueprint | Deliver, Core/milestone | Build menu beyond drill |
| 1:45–3:00 | Ghost outline on node: "Place the Drill" — snap, one tap. Drill mines alone; quest completes while watching | Place building; automation exists | Belts, power, rotation |
| 3:00–4:00 | Ore piles outside, Core inside: ghost belt path, drag one auto-routed segment, ore flows in. **First closed loop** | Transport (one verb) | Splitters/inserters as concepts |
| 4:00–5:00 | Core Upgrade 1 mostly banked by the loop; submit → Smelter + first Warp Charge; sky changes colour; "Craft the Ember Key when ready" | Milestone ladder, warp exists | Dimension choice (first warp fixed, gentle) |

Rules: ≤3 novel concepts at once; just-in-time prompts ≤12 words, completable reading nothing (glow + ghost + arrow); impossible to fail (misplaced drill picked up free); **automation by minute 3, closed loop by minute 4** — the single biggest mobile adaptation; skip option for returning players granting the tutorial kit.

Progressive disclosure: Tier 0 (0–15 min) move/mine/Core/drill/belt/warp; Tier 1 (15–60 min) smelter, simple power, storage, 2nd dimension; Tier 2 (1–4 h) assembler + 2-step recipes, splitters, Vector Key crafting; Tier 3 (4–10 h) first bot (haul), blueprints, hazards; Tier 4+ bot mining, multi-dimension intake, advanced processing, cube expansion. HUD mirrors this (rates/min with smelter, bottleneck warnings with assembler, production graph late). Advanced functions greyed with unlock condition — sequenced, not hidden (https://frameworks.majidzadeh.ir/en/frameworks/progressive-onboarding).

## Retention hooks (ethical)

Temporal dark patterns — streak/FOMO daily rewards, limited-time events, loss-aversion prompts, urgency countdowns — are core tactics in top-grossing games, denser on mobile, under growing regulatory scrutiny (https://www.researchgate.net/publication/403318279_Designing_for_monetization_A_taxonomy_of_dark_patterns_in_top-grossing_GaaS_video_games). NeoCube rule: **retention from anticipation and agency, never fear of loss.** Banned: resetting streaks, expiring rewards, factory decay, loss-framed pushes, countdown offers, tiny caps sold back.

Hooks that work without them:
1. **The ship silhouette:** next part always visible with exact costs and its feeding dimension; the scaffold above the cube fills in part by part. The player leaves knowing what the next session builds.
2. **The next Vector Key:** a locked dimension card showing its crafted key recipe is a concrete, self-chosen goal ("two more Glass Lenses and Storm Reef opens").
3. **Unlock anticipation:** next 2 milestones always shown with exact costs; greyed buildings in build menu.
4. **Player-set goals:** pin own project with self-chosen target; game tracks and celebrates.
5. **Visible mastery:** production graph, efficiency %, before/after rates, cube visibly growing/lighting per age.
6. **Contracts without expiry:** optional contracts refresh when completed, never expire, never award unique ship-part resources — surplus sinks and variety, not obligations.
7. **No notifications needed:** with no offline accrual there is nothing to remind the player to collect. Default is no push notifications at all.

Monetisation-agnostic: all of the above works with zero monetisation (and NeoCube is completely free — no ads, no IAP). Nothing is sold, so no cap, timer or shortcut exists to sell back.

## MVP scope vs later

**MVP (first playable):** Scrap + Mechanical + early Electric; 6 dimensions; ~18–22 recipes; 10–12 machines; Hauler + Miner bots; Vector Keys for dimensions 2–6 + Vector Cores I–II; ship parts 1–5; 1 anchored dimension; objective chain ~3–4 hours. Success criteria: first automated line <15 min; first Hauler 60–75 min; first Miner ~2 h; player can state next ship part's and next Vector Key's needs without a wiki; a 5-min active session gives visible progress; bots helpful but belts/drills still useful.

**Later:** Builder/Tender/Prospector/Phase Courier; Autonomous + Quantum ages; anchors ×2–4; Deep Dimensions; shrines; alternate recipes; expedition challenge board; blueprints/schematics polish; production graph.

## Risks

| Risk | Mitigation |
|---|---|
| Run-pressure boredom (no timer, no enemies) | Purpose from questbook: every expedition feeds a named ship part; finite nodes + cargo + hazards shape the run; player sets the pace |
| Idle/AFK expectations from genre | Active-only is stated up front; short sessions still complete objectives; exact-state resume makes stopping free |
| Dimension sameness | Strict identity formula; hazard + modifier must change behaviour, not just palette |
| Setup tedium per run | One-tap auto-connect deployables; saved expedition loadout auto-deploys (mid-game) |
| Clog/heat unreadable on phone | One pulsing icon on exact tile, HUD warning chip, tap-to-focus; max 1 active clog early; chunky voxel silhouettes (see Art direction) |
| Warp Charge becomes a waiting wall | Charge is factory-produced during play, stored 3→5, return warp free; early game over-supplied; tune so charge is a planning input, never a wait |
| Bots trivialise factory | Local deposit, hardness gates, charging limits, slower than drills, type caps, scarce anchors |
| Bot pathfinding/performance | 32-bot hard cap, simple route lanes, pooled animation, lower update rate for distant bots |
| Recipe/item bloat | Hard ingredient/depth limits; new item must serve ≥3 recipes or a Vector |
| Dimension revisit tedium | Anchors, Logistics Ports, compacted resources, Phase Couriers before bulk demands hurt |
| Byproduct backup deadlock | Slowdown not stoppage, generous buffers, auto overflow recycling when unlocked |
| Power invisible | Visible generators/batteries/lights, proportional brownout |
| Objective railroad | Optional contracts, alternate recipes, dimension choice, interchangeable secondary unlocks |
| Number inflation | Complexity/parallelism/component value over 20 → 2,000 jumps |
| Tutorial too slow / too shallow | Closed loop ~4 min, instrument FTUE funnel; stuck detection + ghost layouts |
| Short session becomes chores | One real objective per short session; rotate which system presents it |
| Scope creep to 20 dimensions | 8 archetypes × tiers × modifiers; new dimension only with new hazard/verb |
| Dimension-key grind wall | Key recipes sized from already-flowing production; questbook shows exact progress; first keys nearly free |

**Validation instrumentation from first playable:** time to first mine/drill/closed loop/warp (targets <1m/<3m/<5m/<15m); FTUE step funnel; session-length distribution; % sessions ending at clean exit; runs per ship part and per Vector Key; quest stuck time; which pinned goal was active on return.

## Sources

- Cube Warper (CurseForge): https://www.curseforge.com/minecraft/modpacks/cube-warper · gallery: https://www.curseforge.com/minecraft/modpacks/cube-warper/gallery · review: https://moddex.gg/modpack/cube-warper/reviews/5115
- Warptorio2 FAQ: https://mods.factorio.com/mod/warptorio2/faq · mod summary: https://nxeon.cloud/mods/factorio/warptorio2 · Space Age feedback: https://mods.factorio.com/mod/warptorio-space-age/discussion/68b9ebed695f0a2b428f48e7
- Satisfactory milestones: https://satisfactory.fandom.com/wiki/Milestones · tiers: https://satisfactorybase.com/guides/tiers-milestones · walkthrough: https://slashkeys.com/guides/satisfactory/walkthrough
- Factorio progression: https://game.lb-product.com/en/games/factorio/guides/factorio_progression · electric system: https://wiki.factorio.com/index.php?title=Electric_system&oldid=207508 · oil: https://wiki.factorio.com/index.php?title=Oil_processing&oldid=207868 · logistic network: https://wiki.factorio.com/Logistic_network · onboarding: https://teemo.dev/game-design/factorio/systems/onboarding-and-first-session/
- Mindustry Mono: https://mindustry-unofficial.fandom.com/wiki/Mono · background sectors: https://store.steampowered.com/news/app/1127400/view/2901970123589416905 · offline simulation removal: https://steamcommunity.com/games/1127400/announcements/detail/503959959835247175 · campaign: https://blog.manugames.com/mindustry-v8-a-factory-game-fan-s-guide-to-your-first-hours-on-serpulo/
- Create progression: http://tech.9minecraft.net/create/progression-guide-andesite-brass-train/ · Mekanism tiers: https://forgebase.johnhalls.com/atm10/mods/mekanism/guide/5.0 · GregTech EU: https://wiki.gtnewhorizons.com/wiki/EU · FTB Quests: https://minecraftmodwiki.com/en/mods/ftb-quests/
- (Idle/offline sources removed 2026-12-25 — active play only by user decision.)
- Mobile sessions/FTUE/retention: https://salutgames.net/blog/short-session-games · https://egmatic.com/blog/mobile-game-ui-design-patterns-that-convert · https://gamedesign.gg/articles/mobile-game-design/ · https://www.gametactics.io/blog/mobile-game-retention-benchmarks · https://frameworks.majidzadeh.ir/en/frameworks/progressive-onboarding · dark patterns: https://www.researchgate.net/publication/403318279_Designing_for_monetization_A_taxonomy_of_dark_patterns_in_top-grossing_GaaS_video_games
