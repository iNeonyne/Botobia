# NeoCube — Questbook Structure (Track A)

*Design track A, 25 Dec 2026. Context: 3D voxel mobile factory game (Unity, Android, completely free — no ads/IAP), factory inside a cube warping between dimensions, Albion-style controls, bots mid-game, five ages Scrap → Mechanical → Electric → Autonomous → Quantum, greedy-harvest instability loop, MVP = 6 dimensions / ~20 recipes / Scrap + Mechanical + early Electric. **New user decision (25 Dec 2026): questbook structure (FTB Quests-style) with the overarching goal to BUILD A SPACESHIP; different ship parts need resources from different dimensions, forcing dimension-hopping.** Consistent with `03-game-design.md` and `00-master-plan.md`; where this doc adds ship-part deliveries, they sit on top of the existing Vector gates rather than replacing them.*

---

## 1. The one-sentence design

**The questbook is the game's spine, manual, and progress bar in one: every chapter ends by bolting a visible part onto the spaceship, and every ship part is made of resources that only exist in different dimensions — so the questbook, not a timer or an enemy, is what makes the player hop dimensions.**

Three rules inherited from Track 03 and non-negotiable here:

1. **One pinned objective on the HUD, always.** The questbook is where you *browse*; the HUD shows exactly one quest (verb + number + why, progress, bottleneck named). No scrolling quest log in normal play.
2. **Rewards are never currency and never skip a tier.** GregTech rule (Track 03): reward = exact components for the next step, unlocks, cube expansion, bot slots, stasis (offline cap), blueprint slots, earned cosmetics. There is no coins/gems/XP layer — the game is completely free and has no economy to feed.
3. **Failure costs bonus/time only.** No quest can fail permanently, expire into a loss, or be missable. Rush/optional quests expire bonus-only and re-offer.

### How the spaceship goal replaces "Vector" as the visible finale

Track 03 already has each age end in a crafted **Vector** (warp key) that expands the cube and opens dimension tiers. The spaceship decision gives that spine a *face*:

- **Vector = capability** (new dimension tier, cube expansion, bot cap). **Ship part = trophy** (visible on the ship silhouette, permanent, screenshot-able).
- Each age finale is now a two-step delivery: **install the Vector** (unlock) → **deliver the ship part it enables** (celebration). In practice they are one quest chain of 5–7 steps (Track 03's chapter-finale shape): discover resource → build signature machine → automate signature component → deploy/upgrade bot system → craft Vector + part components → install Vector → deliver part → cube expands, ship grows.
- The ship is physically present: a voxel ship scaffold floats beside/above the cube in the Void hub, filling in part by part. The player *sees* 40% of a spaceship, not a progress bar that says 40%.

**Why this forces dimension-hopping (the user's intent, made mechanical):** every ship part has 2–4 sub-components, and **each sub-component's key resource exists in exactly one dimension archetype** (or one tier of it). A part cannot be completed from one dimension, one stockpile, or offline production alone — at least one ingredient must be harvested in-dimension during the chapter (see §5, "freshness" rule). Dimension cards' mandatory **"Feeds:"** line (Track 03) now names the ship part: *"Feeds: Engine Assembly — needs Storm Reef magnetite."*

---

## 2. Chapters

Seven chapters: intro, one per age, finale. Plus an optional epilogue chapter that never blocks anything. Chapter = questbook tab + ship part + Vector gate.

| # | Chapter | Age / time target | Ship part delivered | Vector gate (from Track 03) | Dimensions in play | Main quests | Side quests |
|---|---|---|---|---|---|---|---|
| 0 | **Wake in the Cube** | Intro, 0–10 min | — (ship scaffold revealed, 0%) | — | Rust Flats (fixed first warp) | 7 | 0 |
| 1 | **Scrap Hull** | Scrap, 10–25 min | **Keel & Hull Frame** | Vector I: 20 Iron Plate, 10 Copper Wire, 5 Gear | Rust Flats, Ember Hollow | 10 | 3 |
| 2 | **Brass & Glass** | Mechanical, 25–90 min | **Cargo Bay + Landing Gear** | Vector II: 30 Brass Plate, 15 Mechanism, 10 Glass Lens | + Brasswood, Glass Dunes | 12 | 5 |
| 3 | **The Electric Heart** | Electric, 1.5–4 h | **Engine Assembly** | Vector III: 25 Motor, 20 Battery, 10 Circuit, 5 Sulfur Crystal | + Storm Reef, Fungal Deep | 14 | 6 |
| 4 | **Crew of Bots** | Autonomous, 4–10 h | **Life Support + Navigation Array** | Vector IV: 20 Titanium Frame, 15 Control Core, 10 Coolant Cell, 5 Data Shard | + Titanium Shelf, Frozen Archive | 14 | 7 |
| 5 | **Phase Drive** | Quantum, 10–25 h | **Warp Drive + Command Deck** | Vector V: 10 Quantum Core, 10 Phase Frame, 5 Chronite Cell, 1 Singularity Seed | + Void Garden, Eventide | 12 | 7 |
| 6 | **Launch** | Finale, ~1 session | **Final assembly → launch sequence** | — (consumes all parts) | Player's choice (any) | 5 | 0 |
| 7 | **Deep Vectors** *(epilogue, optional)* | Post-ending | Ship upgrades (cosmetic + QoL) | Repeatable Deep Vectors | Procedural variants | 0 | Repeatable |

**Totals: 74 main quests, 28 side quests (+ repeatable contracts).** That is deliberately two orders of magnitude below a GregTech pack's hundreds (Track 03) — mobile scale, every quest hand-placed, zero filler "craft 500 X" padding. Campaign 18–30 h; a meaningful unlock every 10–20 min early, 30–60 min late.

**MVP slice (Stage B closed test):** Chapters 0–2 complete + Chapter 3 through the Miner Bot and first Engine sub-component (~3–4 h objective chain, Track 03). The ship silhouette shows Keel/Hull + Cargo Bay installed and Engine ghosted — enough to prove the fantasy. Chapters 4–6 are 1.0/expansion content; their quest *slots* exist in the book as locked silhouettes so the goal is visible from minute one.

### Chapter identity rules

- Each chapter has: one **signature machine**, one **signature bot/system**, one **new hazard**, one **ship part**, one **material palette shift** (rust → brass/wood → copper/blue → white ceramic/orange → black glass/violet, Track 03 art direction). If a chapter can't name all five, it's not a chapter, it's a quest pack.
- Chapter tab in the questbook shows the ship part icon + % complete. Locked chapters show the part silhouette and the Vector required — never a blank "???".
- Completing a chapter is a **physical event**, not a toast: cube floor expands (8×8 → 12×12 → second floor…), ship part flies in and bolts on with voxel particles, new dimension cards unlock, chapter-complete card shows time taken + next part preview.

---

## 3. Quest types

Eight types. Every quest is exactly one type; the type determines its icon, detection rule, and HUD rendering. No quest requires reading more than one line.

| Type | Icon idea | Objective shape | Detection | Teaches / proves |
|---|---|---|---|---|
| **Gather** | Pickaxe + item | "Mine 20 Ferrite Scrap" | Item enters inventory/storage (any source counts unless "by hand" stated) | New resource, new dimension |
| **Craft** | Hammer + item | "Craft 10 Copper Wire" | Item produced (hand or machine) | New recipe |
| **Build** | Ghost block | "Place a Scrap Furnace" | Machine placed & powered/fuelled once | New machine, placement UX |
| **Automate** | Rate gauge | "Produce 10 Iron Plate/min" | Rolling 60 s average rate ≥ target (not perfect ratios) | Throughput thinking — the factory-game verb |
| **Warp** | Portal | "Warp to Glass Dunes" / "Extract at Fracture (75%+)" | Arrival / manual warp in instability band | Dimension identity, greed loop |
| **Deploy** | Bot head | "Assign a Hauler route" | Bot has valid route/order and completes 1 trip | Bot systems |
| **Deliver** | Crate → ship | "Deliver 30 Brass Plate to Cargo Bay" | Items submitted to ship scaffold (manual claim = the spend moment) | Chapter finale, stockpile purpose |
| **Optimise** | Wrench + % | "Keep Assembler ≥80% uptime for 2 min" | Uptime sampler | Bottleneck fixing (side quests mostly) |

Rules:
- **Automate quests measure a short rolling average**, never instantaneous rate, and accept ≥ target for 30 s — teach rates without Factorio-perfect ratio puzzles (Track 03).
- **Gather counts from any source** (hand, drill, bot, offline) *except* ship-part key ingredients, which carry the freshness rule (§5). Anti-grind: if the player already has the items when the quest unlocks, it completes instantly — never punish stockpiling.
- **Deliver is the only manual-claim type.** Everything else auto-completes/auto-claims with a toast. Claiming a ship part *is* the satisfying spend; claiming 20 ferrite is not.
- **No kill/combat quests, ever** (tower defence scrapped). No "wait X minutes" quests. No real-time timers on main quests.
- Numbers stay small and readable (5–50 early, compacted forms late: 1 Dense Iron Block = 20 Iron Plate, Track 03). A quest demanding 2,000 of anything is a design bug.

---

## 4. Quest graph & dependencies

FTB Quests dependency graph, mobile-presented: the book shows the graph; the HUD shows one node.

### Structure per chapter

```
        [side] [side]
           \    /
[spine] → [spine] → [spine] → [branch A] ─┐
                              → [branch B] ─┴→ [Vector] → [Ship Part] → next chapter
```

- **Spine (60–70% of main quests):** strictly linear chain. This is the tutorial and the critical path. Linear through Chapters 0–2 (Track 03: linear Scrap–Mechanical, then branching).
- **Branches (from Chapter 3):** 2 parallel sub-chains (e.g. Engine: *power branch* vs *materials branch*), completable in either order, both required (AND-join) at the Vector. Player choice of order, never of whether.
- **Choice quests (rare, side only):** pick 1 of 2 optional upgrades (alternate recipe A vs B). OR-dependency; the unchosen one becomes available later via contracts — never permanently missable.
- **Side quests hang off spine nodes** (unlock when their parent completes, never gate the spine). Shown smaller, off the main path, greyed until unlocked.
- **Cross-chapter dependencies are only via Vector/ship part.** No quest in Chapter 3 secretly requires an unfinished Chapter 2 side quest. If it matters, it's on the spine.

### Dependency rules

- **AND is default; OR only for choice quests.** No quest requires "any 3 of 5" — unreadable on a phone.
- **Unlock visibility:** next 2 spine quests always visible with exact costs (Track 03 retention-by-anticipation); beyond that, silhouettes with part icons. Side quests visible once parent completes.
- **No dead ends:** every quest's reward is either used by a later quest, unlocks a system, or is an earned cosmetic. A quest whose reward is never used gets cut.
- **Graph is data, not code:** quests are ScriptableObject definitions (stable string IDs `quest.ch3.engine_motor`, Track 06 architecture) with `requires[]`, `objectives[]`, `rewards[]`, `chapter`, `type`, `pinned_text_key`. Registry validation at bootstrap: no cycles, no unreachable quests, every ship part reachable, every objective item obtainable in an unlocked dimension. Edit Mode tests cover graph integrity — a broken quest chain is a build failure, not a playtest discovery.

### Pinned-objective selection (which quest the HUD shows)

1. If player manually pinned a quest in the book → show that (pin persists until complete or unpinned).
2. Else lowest incomplete spine quest in current chapter.
3. If spine blocked on production (rate quest, waiting on stockpile) → HUD shows it with ETA + bottleneck; a "meanwhile" chip suggests an available side quest/contract. Never show an empty objective slot.
4. Ship-part Deliver quest, once available, always outranks side content.

---

## 5. Ship parts & forced dimension-hopping

The core new mechanic. Each part = 2–4 sub-components; each sub-component = one dimension's signature resource processed through that age's machines.

| Ship part (chapter) | Sub-components | Dimension each forces | Age system it proves |
|---|---|---|---|
| **Keel & Hull Frame** (1) | Iron Frame ×4; Copper Busbar ×2 | Rust Flats (ferrite/copper); Ember Hollow (coal to smelt at rate) | Hand-mine → furnace → bench |
| **Cargo Bay + Landing Gear** (2) | Brass Plating ×6; Glass Canopy ×2; Timber Struts ×4 | Brasswood (zinc/timber); Glass Dunes (sand/quartz) | Torque pool, belts, Press/Mixer, Hauler |
| **Engine Assembly** (3) | Motor Cluster ×3; Battery Bank ×2; Sulfur Igniter ×1 | Storm Reef (magnetite/salt); Fungal Deep (sulfur/oil/biomass) | Electric grid, Assembler, Chemical Vat, Miner |
| **Life Support + Nav Array** (4) | Titanium Pressure Hull ×4; Coolant Loop ×2; Nav Core ×1 | Titanium Shelf (titanium/bauxite); Frozen Archive (cryo salt/data shards) | Anchors, Alloy Foundry, Tender/Prospector |
| **Warp Drive + Command Deck** (5) | Phase Coil ×3; Chronite Regulator ×1; Singularity Seed ×1 | Void Garden (phase crystal); Eventide (chronite/exotic matter) | Quantum Assembler, Phase Gate, Courier |
| **Launch** (6) | Fuel load; final checks; crew (bots) boarding | Player's choice — victory lap in favourite dimension | Everything, at leisure |

**Anti-shortcut rules (so hopping is real, not theoretical):**
- **Freshness:** each part has ≥1 *key ingredient* flagged "harvest in-dimension this chapter" — stockpiled/offline/anchored production counts for bulk components, but the key ingredient quest (a Gather or Warp type) only progresses from in-dimension harvesting while the chapter is active. This is the Warptorio lesson inverted (Track 03): safe/idle play must not be optimal, and the signature decision (which dimension, how greedy) must stay live.
- **One dimension = one bottleneck solved** (Track 03): the dimension card's "Feeds:" line names the exact sub-component. If a player asks "why would I go there?", the card answers in <5 seconds.
- **No part completable in one run.** Sub-components are sized so a part needs ≥3–5 warp runs across ≥2 dimensions, interleaved with factory building in the Void. A part is a chapter's worth of sessions, not a shopping trip.
- **Old dimensions stay relevant:** later parts reuse early resources in compacted form (Dense Iron Block in Titanium Pressure Hull), so anchors/bots in old dimensions keep paying off (Track 03 economy discipline).

---

## 6. Rewards (no currency, ever)

Reward taxonomy, in priority order. A quest gives **one** reward from the top applicable row; ship-part quests give several.

| Reward | Example | Used for |
|---|---|---|
| **Unlock** | Machine, recipe, bot type, dimension tier, build-menu item | Spine quests introducing systems |
| **Exact components** | "Reward: 5 Gear" (the next quest needs 5 Gear) | GregTech rule — reward feeds next step, never skips tier |
| **Cube expansion** | Floor 8×8 → 12×12, second floor, exterior change | Vector/ship-part finales |
| **Bot capacity** | +1 active bot slot, +1 dock pad, +1 anchor | Bot Deploy quests, chapter finales |
| **Stasis (offline)** | Cap 4h → 8h → 12h → 16h; efficiency +10% | Milestone quests (earned, never sold — completely free) |
| **QoL slots** | +1 blueprint slot, +1 saved expedition loadout, +1 pinned recipe | Optimise/side quests |
| **Alternate recipe** | Cast Gear (cheaper/slower) vs Precision Gear | Exploration/contracts/Prospector finds |
| **Earned cosmetic** | Bot livery, cube skin trim, ship paint, founder badge | Side/shrine/completion quests only — never spine-gating |

Anti-patterns banned: currency, XP/levels, loot boxes/random rewards, expiring rewards, streaks, "double reward if you watch…" (no ads — completely free), rewards that are only useful if bought into. Every reward is deterministic and previewed on the quest node before completion ("Reward: Hauler Bot + 1 dock slot").

---

## 7. Teaching without walls of text

The questbook *is* the manual (modded-Minecraft lesson, Track 03) — but a phone manual is pictures and verbs, not paragraphs.

- **Quest text budget:** title ≤5 words ("Feed the Core"), objective line = **verb + number + why** ("Smelt 20 Iron Plate — unlocks Assembler"), flavour line ≤90 characters, optional, never load-bearing. If it needs a second sentence to be completable, the quest is redesigned, not documented.
- **Show, don't tell:** first occurrence of every verb gets a ghost outline + pulsing tap target + arrow (place drill here, drag belt there). Prompts ≤12 words, completable reading nothing (Track 03 onboarding). "Show me" button on every quest node: camera flies to the relevant machine/node/dimension card and pulses it.
- **One new concept per quest, ≤3 novel concepts on screen** (Track 03). A quest introducing the Assembler does not also introduce fluids.
- **Unlock preview = motivation:** greyed build-menu items and locked chapter tabs show exact unlock condition ("Complete: The Electric Heart"). The why is always visible before the grind.
- **Bottleneck naming over calculators:** pinned quest shows need, current rate/min, ETA, and the bottleneck by name ("Waiting on: Copper Wire — Smelter starved"). This replaces the wiki.
- **Stuck detection:** quest active >2 sessions with no progress → contextual hint chip + optional ghost layout for that quest's machine setup (Track 03). Hint is offered, never forced; dismissing it snoozes it for the chapter.
- **Skip for veterans:** returning-player skip grants the tutorial kit and auto-completes Chapter 0 (Track 03). Questbook marks skipped quests complete — completion % stays honest.

---

## 8. Example quests (exact objectives & rewards)

Representative spine quests per chapter. Numbers are starting tuning, consistent with Track 03 (hand-mine ~60–100 items total in opening; Vector costs as tabled there).

### Chapter 0 — Wake in the Cube (intro, first 10 min)

| # | Quest (type) | Objective | Reward |
|---|---|---|---|
| 0.1 | First Ore (Gather) | Mine 5 Ferrite Scrap | — (counter teaches tap-to-move) |
| 0.2 | Feed the Core (Deliver) | Deliver 5 Ferrite Scrap to Cube Core | Portable Drill blueprint; cube lights up |
| 0.3 | Hands-Free (Build) | Place Portable Drill on a Ferrite node | Drill mines alone — automation by minute 3 |
| 0.4 | Close the Loop (Build) | Connect Drill → Core with 1 belt segment | Storage Crate unlock; closed loop by minute 4 |
| 0.5 | First Plates (Craft) | Smelt 10 Iron Plate | Scrap Furnace Mk I recipe |
| 0.6 | Something in the Void (Warp) | Warp to Rust Flats (fixed, gentle) | Ship scaffold revealed; questbook opens |
| 0.7 | The Plan (Deliver) | Deliver 10 Iron Plate to ship scaffold | Chapter 1 unlocked; Keel silhouette shown |

### Chapter 1 — Scrap Hull (Scrap)

| # | Quest (type) | Objective | Reward |
|---|---|---|---|
| 1.1 | Copper, Too (Gather) | Mine 15 Copper Nodules in Rust Flats | Copper Wire recipe |
| 1.2 | Wire It Up (Craft) | Craft 10 Copper Wire | Hand Bench upgrade slot |
| 1.3 | Coal Country (Warp) | Warp to Ember Hollow; mine 10 Coal | Burner Drill unlock |
| 1.4 | Rate, Not Pile (Automate) | Produce 6 Iron Plate/min | Storage Crate ×2 capacity |
| 1.5 | Gears Turning (Craft) | Craft 5 Gear | — (feeds Vector I exactly) |
| 1.6 | Vector I (Deliver) | Deliver 20 Iron Plate + 10 Copper Wire + 5 Gear | Vector I installed; Brasswood + Glass Dunes cards; cube 8×8 → 10×10 |
| 1.7 | Keel & Hull Frame (Deliver) | Deliver 4 Iron Frame + 2 Copper Busbar (key ingredient: Ember Hollow coal, harvested this chapter) | **Ship part installed (12%)**; Chapter 2; stasis cap 4h → 8h |

*(Remaining Ch.1 spine quests cover furnace fuel, second drill, and first instability Resonance extraction — "Warp out at 40%+ instability" (Warp type) teaching the greed loop with a Clean Extraction bonus.)*

### Chapter 2 — Brass & Glass (Mechanical)

| # | Quest (type) | Objective | Reward |
|---|---|---|---|
| 2.1 | Timber! (Gather) | Harvest 20 Timber in Brasswood | Saw unlock |
| 2.2 | Torque Pool (Build) | Build Steam Crank; reach 30 Torque capacity | Belt + Inserter Arm unlock |
| 2.3 | Brass Age (Craft) | Craft 15 Brass Plate (copper + zinc) | Press unlock |
| 2.4 | Glass Dunes (Warp) | Warp to Glass Dunes; gather 15 Sand + 5 Quartz | Mixer unlock; heat hazard introduced |
| 2.5 | First Employee (Deploy) | Assign a Hauler Bot route; complete 1 trip | **Hauler Bot + 1 dock slot** (granted, ~60–75 min) |
| 2.6 | Mechanisms (Automate) | Produce 4 Mechanism/min | Blueprint slot +1 |
| 2.7 | Vector II (Deliver) | Deliver 30 Brass Plate + 15 Mechanism + 10 Glass Lens | Storm Reef + Fungal Deep cards; cube → 12×12 |
| 2.8 | Cargo Bay (Deliver) | Deliver 6 Brass Plating + 2 Glass Canopy + 4 Timber Struts (key: Glass Dunes quartz) | **Ship part installed (28%)**; Chapter 3; +1 active bot slot |

### Chapter 3 — The Electric Heart (Electric) — branch example

Spine to 3.3, then **Power branch** (3.4a Generator → 3.5a Battery Bank → 3.6a "Hold 100 kW capacity" Automate) and **Materials branch** (3.4b Fungal Deep sulfur → 3.5b Chemical Vat → 3.6b Circuit ×10) in either order; AND-join at Vector III.

| # | Quest (type) | Objective | Reward |
|---|---|---|---|
| 3.1 | Storm Reef (Warp) | Warp to Storm Reef; mine 15 Magnetite | Generator unlock; surge hazard |
| 3.2 | Let There Be Light (Build) | Build Generator + Battery Bank; power 3 machines | Electric Furnace unlock |
| 3.3 | Second Employee (Deploy) | Mark a node; Miner Bot delivers 20 ore to crate | **Miner Bot** (~2 h); +1 dock pad |
| 3.5b | Sulfur & Oil (Gather) | Harvest 10 Sulfur + 5 Oil precursor in Fungal Deep | Chemical Vat; byproduct rule taught (slow, never stall) |
| 3.7 | Vector III (Deliver) | Deliver 25 Motor + 20 Battery + 10 Circuit + 5 Sulfur Crystal | Titanium Shelf + Frozen Archive; second cube floor |
| 3.8 | Engine Assembly (Deliver) | Deliver 3 Motor Cluster + 2 Battery Bank + 1 Sulfur Igniter (key: Storm Reef magnetite) | **Ship part installed (47%)**; Chapter 4; anchor limit 1 → 2 |

### Chapters 4–6 (finale shape, abbreviated)

- **4.x Crew of Bots:** Anchor Beacon deploy quest ("Leave 3 bots anchored in Titanium Shelf"), Tender + Prospector unlocks, Alloy Foundry Automate quest (Titanium Frame/min), Frozen Archive data-shard Gather (bots slowed — hazard quest), Vector IV, **Life Support + Nav Array (68%)**, stasis 12h → 16h.
- **5.x Phase Drive:** Void Garden Fracture-harvest quest ("Extract 5 Phase Crystal at Fracture instability" — greed loop mastery), Quantum Assembler build, Phase Courier deploy, Eventide chronite Gather, Vector V, **Warp Drive + Command Deck (92%)**.
- **6.x Launch (5 quests):** Fuel the Ship (Deliver, any dimension — victory lap) → Crew Aboard (Deploy: assign any 3 bots to ship) → Final Checks (Optimise: factory ≥90% uptime, 2 min) → **Launch** (cinematic; ship leaves, cube remains) → New Game+ / Deep Vectors unlocked, ship silhouette complete at 100%, completion card with campaign time + stats. Post-launch free play continues; nothing is taken away.

---

## 9. Optional & side quests

Side quests fill check-in sessions and sink surplus; they **never** award exclusive progression components (or they become mandatory chores, Track 03).

| Category | Example | Reward | Cadence |
|---|---|---|---|
| **Contracts** (repeatable) | "Deliver 100 Iron Plate" / "Recycle 50 surplus" | Battery Cells, Stabilisers, warp charge, alternate recipe chance→deterministic after N | 3 offered, refresh per session; Rush variant bonus-only expiry |
| **Exploration** | "Survey Glass Dunes shrine" / "Find a rich Quartz node" | Permanent +5% harvester speed (shrine), rare-node marker | Once per dimension |
| **Optimisation** | "Assembler ≥80% uptime, 2 min" / "Zero clogged intakes for a full run" | Blueprint slot, QoL slot, earned cosmetic | Once per age |
| **Greed challenges** | "Clean Extraction at 90%+ instability" / "Bank 200 items in one run" | Ship paint, bot livery, title | Once per tier; repeatable stat tracking |
| **Collection** | "Harvest every resource type in Chapter 3 dimensions" | Questbook badge, ship trim cosmetic | Once per chapter |

Rules: max 3 side quests pinned/visible in HUD chip (one "meanwhile" suggestion at a time); side completion counts toward chapter % at half weight (§10) so 100% is achievable but main-path players aren't punished; contracts scale to current age and never demand dimension-exclusive key ingredients.

---

## 10. Completion % & the ship silhouette

Two numbers, both honest:

- **Ship %** = parts installed / total parts, weighted by chapter (Keel 12%, Cargo 16%, Engine 19%, Life Support/Nav 21%, Warp Drive/Deck 24%, Launch 8% — sums to 100%). This is *the* headline number: shown on questbook cover, chapter tabs, and the Void hub scaffold. It only moves at chapter finales — big, rare, celebrated jumps.
- **Questbook %** = main quests complete (full weight) + side quests (half weight) / total. Shown inside the book for completionists; never on the HUD (pressure-free).

**Ship silhouette UI:** voxel ship rendered in the questbook header and physically in the Void. Installed parts solid + lit; current chapter's part ghosted teal with sub-component checklist; future parts dark outline with chapter name + Vector required. Tapping a part shows its sub-components, which dimension each feeds from, and progress — the whole campaign plan on one screen, readable in 5 seconds. This screen *is* the answer to "what am I building toward?" (Track 03's third clock).

---

## 11. UI notes

- **HUD (in-game):** one pinned quest card top-left: icon + verb/number/why + progress bar + bottleneck line. Tap → opens questbook at that node. "Meanwhile" chip appears only when spine is production-blocked. No other quest UI in normal play; ≤4–5 big right-side action buttons unchanged (Albion controls).
- **Questbook screen:** chapter tabs across top (part icon + %); graph canvas below — spine left→right, branches above/below spine, side quests smaller off-path; node = icon + title + progress ring; completed = filled teal, available = orange pulse, locked = silhouette + requirement. Pinch-zoom + pan; "centre on current quest" button. Ship silhouette header collapsible.
- **Quest detail (tap node):** title, one-line flavour, objective checklist with counts, reward preview, dependency lines highlighted, [Pin] [Show me] buttons. Nothing else. No lore paragraphs.
- **Dimension card integration:** "Feeds:" line names ship sub-component + quest ("Feeds: Engine Assembly — 8/15 Magnetite"); card gets a quest icon when it feeds the pinned quest. Choosing a dimension is choosing a quest step.
- **Completion moments:** spine quest = toast + progress tick (<2 s, non-blocking); Vector = cube expansion sequence; ship part = full-screen 3–4 s bolt-on cinematic, skippable, ship % counts up. Chapter-complete card: part installed, time, next part + dimensions preview, [Keep building] [Warp now].
- **Accessibility:** 48dp targets, icon+shape+label (never colour alone), quest text in string tables (localisation-ready), reduce-motion disables cinematic camera moves, UI scale 100/125/150% (master plan §6).
- **Offline:** quests progress from offline production for Craft/Automate/Deliver-stockpile objectives; Warp/Gather-key-ingredient/Deploy objectives never progress offline (no decisions offline, Track 03). Welcome-back card names any quest that became completable: "Engine Assembly ready to deliver."

---

## 12. Risks & tuning notes

| Risk | Mitigation |
|---|---|
| Questbook becomes a railroad; factory sandbox dies | Branches from Ch.3, side quests, contracts, free building always allowed — quests gate *unlocks*, never *permission to play*; overbuilding ahead auto-completes later quests |
| Ship parts feel like Vector reskins | Part sub-components force ≥2 dimensions + freshness rule; physical scaffold + cinematic; part % is headline progress |
| Freshness rule frustrates stockpilers | Applies to 1 key ingredient per part only, clearly flagged "harvest in-dimension"; bulk counts from anywhere; amount sized to 1–2 runs |
| Quest numbers grind | Small readable numbers, compacted forms late, Automate quests over Gather-500; playtest gate: no spine quest >2 sessions without a completion point |
| Graph unreadable on phone | Spine-first layout, side quests off-path, centre-on-current, HUD shows one quest; graph is for browsing, not navigation |
| Content cost: 74 hand-placed quests | Quests are data (ScriptableObjects); spine quests double as tutorial + balance gates; MVP ships Ch.0–2 + early 3 (~35 quests) |

**Instrumentation (from first playable, extends Track 03):** quest start→complete time per quest; stuck-quest rate (>2 sessions, no progress); pin usage; side-quest take rate; ship-part delivery session count; % players who can state next part's needs (playtest prompt); chapter completion funnel. Target: spine quest median ≤1 session early, ≤3 sessions late (labelled "project" quests excepted).

---

*Sources/consistency: `03-game-design.md` (ages, Vectors, dimensions, bot timing, onboarding script, reward rule), `00-master-plan.md` (MVP slice, completely-free decision, architecture/data-driven definitions, accessibility). FTB Quests structure reference: https://minecraftmodwiki.com/en/mods/ftb-quests/ (via Track 03).*
