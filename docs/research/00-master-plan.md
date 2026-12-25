# NeoCube — Master Plan

*Synthesis of the six research tracks in this folder (01 market, 02 performance, 03 game design, 04 art pipeline, 05 monetisation/liveops, 06 production/architecture), researched 25 Dec 2026. Decisions already made by Neonyne and treated as fixed: Unity, Android first (POCO X6 Pro 5G target), **voxel art**, Albion-style controls, tower defence scrapped, free assets only, free under-the-hood systems (joystick/inventory), **completely free game — no ads, no IAP (decided 25 Dec 2026)**, **questbook with the overarching goal to build a spaceship — parts need resources from different dimensions, forcing dimension-hopping (decided 25 Dec 2026, design in `07-questbook.md`)**, **no greed/instability-profit mechanic, no idle/offline elements — active play only, dimensions unlocked by crafting items (decided 25 Dec 2026, see §2.2)**, CC0 Kenney kits as placeholder art, no GitHub push until Neonyne says so, parallel subagents preferred.*

*How to read: §1 is the one-page verdict. §2 reconciles where tracks disagreed — those reconciliations are the plan's actual recommendations. §3–§7 are scope, roadmap, budgets, architecture, release. §8 risks, §9 decisions needed from Neonyne, §10 what happens the moment the prototype APK is tested.*

---

## 1. Executive summary + verdict

**Verdict: build it.** NeoCube has a validated premise nobody owns on mobile, a control scheme that attacks the genre's #1 mobile weakness, a production plan a solo dev + AI can actually execute, and a total cash cost to launch of $25. The ceiling is niche (plan for 100k–1M installs, not 10M), but the niche is loyal and evangelises. The main threats are not technical — they are scope creep and onboarding complexity. **NeoCube is completely free: no ads, no IAP, no paid unlock, no cosmetics sales (Neonyne, 25 Dec 2026)** — so there is no Play Billing to build, no conversion funnel to tune, and no revenue to collect; sustainability is hobby/portfolio/community, and monetisation is revisited only if Neonyne asks.

**The wedge (Track 01):** "Cube Warper, but a real mobile game." The warp-your-factory-between-dimensions premise has ~130k CurseForge downloads and a Modpack of the Year 2026 finalist slot, yet requires a PC, Minecraft, ~160 mods and ~9 GB RAM. Warptorio2 (~116k downloads) is the same story inside Factorio. Nobody has shipped it as a pick-up-and-play phone game. Every mobile factory comp (Mindustry 5M+ installs, Sandship 3.6M, shapez mobile 500k+, Builderment) is a disembodied god-view with no character, no dimensions, and touch controls players complain about. NeoCube differentiates on four axes at once: (1) the warp hook, (2) a character you walk around (Neo, Albion controls — closer to Satisfactory/DSP's embodied fantasy, which sells millions on PC), (3) mid-game bots as the progression fantasy ("you mined by hand; now your bots do"), and (4) completely free as branding — *"free, no ads, no timers"* — in a store full of timer-gated clones (the Mindustry model, Track 01).

**The game in one paragraph (Track 03, revised 25 Dec 2026):** an active factory-expedition game — no greed/instability-profit mechanic, no idle/offline production. Craft a dimension's unlock item (a Vector/attunement key made from resources you already have) → warp the cube in → mine/harvest with Neo and bots, build and run the factory against that dimension's hazard and factory modifier → warp out when your goal is done. There is no instability timer paying yield bonuses for staying longer, and nothing produces while the app is closed: the factory runs only while you play, and pausing/backgrounding freezes the sim exactly where you left it. Five ages (Scrap → Mechanical → Electric → Autonomous → Quantum), each ending in a crafted Vector that expands the cube and enables crafting the next dimension unlocks. **The campaign spine is a questbook whose goal is to build a spaceship** (Neonyne, 25 Dec 2026; `07-questbook.md`): a voxel ship grows on a scaffold above the cube in the Void hub, 10 functional parts across 7 chapters + epilogue, and every part needs a unique resource only one dimension family supplies (2–3 harvest expeditions per part, hard cap 3; bulk from your factory while playing) — so the questbook, not a timer or enemy, forces dimension-hopping. Crafted unlocks open dimensions, dimensions supply parts, parts gate the next Vector. It ends in a launch finale, then Deep Vectors/second-ship/free-build post-game. Sessions are active play sessions (short expedition or longer building session); progress comes from playing, never from waiting.

**Why it can work on a phone (Tracks 02, 06):** simulation as numbers on a 10 Hz tick in a plain-C# core, items as counts, GPU-instanced rendering, rigid-part voxel bots, hard entity budgets, and a design bot cap (32 visible) far below the performance ceiling (100–300). The POCO X6 Pro should hold stable 60 fps at 0.80 render scale if budgets in §5 hold — the prototype stress test exists to prove exactly this before content is built on top.

**Money: none, by decision.** Completely free — no ads, no IAP, no Warp Permit/unlock, no cosmetics or expansion sales (§2.1). That deletes whole workstreams (Play Billing, IAP products, restore purchases, ad SDK, pricing/conversion tuning, merchant/payout setup) and turns 'free, no ads, no timers' into the store-page headline. The trade-off is explicit: no revenue; the game is a hobby/portfolio/community project, scoped accordingly. Optional future revisit only if Neonyne asks.

**The five things that decide success:**
1. Touch QoL (placement, mass-upgrade, undo, auto-connect) — the #1 complaint across every comp (Track 01 §3).
2. Onboarding: first mine <60s, automation by minute 3, closed loop by minute 4, first warp <5 min (Track 03) — taught by the questbook spine, with the ship scaffold revealed in the first 10 minutes and Keel & Hull installed by ~25 min (`07-questbook.md`).
3. Performance discipline from the first prototype — shapez mobile and Sandship died exactly when factories got fun (Track 01).
4. Scope discipline: greybox loop → bots/save → closed test → *then* content (Track 06). Content multiplication is the top schedule risk.
5. Administrative lead time: recruiting 20+ closed-test testers starts *now*, in parallel with development, because the 14-day closed test is a calendar gate, not a build gate (Track 05). (Payout eligibility is moot — no revenue, §7.)

---

## 2. Reconciled recommendations (where tracks disagreed)

### 2.1 Monetisation: completely free (user decision, supersedes Tracks 01/05)

Tracks 01 and 05 both recommended free entry + one honest purchase (Track 01: demo → $5.99 full unlock; Track 05: $7.99 "Warp Permit" convenience unlock + optional rewarded ads), and this plan originally reconciled them. **Neonyne overruled both on 25 Dec 2026: NeoCube is completely free — no ads, no IAP, no Warp Permit, no paid unlock, no cosmetics sales.** Track 05's paid models are superseded (dated note added there); its Play-process, ASO, analytics and community research still applies.

**What this means:**
- **No monetisation systems at all:** no Play Billing, no IAP products, no restore-purchases flow, no ad SDK, no premium currency, no pricing/conversion experiments. That is real scope deleted, not deferred.
- **No content gating:** no demo boundary — the full game (all ages/dimensions/bots as shipped) is free for everyone. Progression gates are gameplay (Vectors), never payment.
- **Branding/growth angle:** *"Free. No ads. No timers. No pay-to-win."* on the store page and in every community post — exactly what this audience praises in Mindustry and punishes Sandship/Builderment for lacking (Track 01). Free also maximises installs and word-of-mouth in a niche that grows organically, since paid UA was never viable anyway (§7).
- **Payout eligibility becomes moot for revenue:** no merchant account, no payout bank, no service-fee tier. The Syria/Play merchant-list question (Track 05 §9.1) no longer blocks anything revenue-related (§7). Publishing a *free* app still needs a Play developer account ($25) and the closed-test gate if publishing on Play.
- **Sustainability = hobby/portfolio/community:** scope, cadence and support expectations are set accordingly — ship a complete finite arc (§2.4) that satisfies even if updates slow, sustainable update cadence, no live-service obligations. Success metrics are installs, retention, ratings and community, not ARPU/conversion.
- **Revisit clause:** monetisation is revisited only if Neonyne explicitly asks. Nothing in the architecture should pre-build IAP/ads hooks "just in case" — that would spend the scope this decision just saved. (Track 03's old constraint — never sell offline-cap extensions or warp skips — is moot: there is no offline production at all, §2.2.)

### 2.2 No greed, no idle/offline; dimensions unlocked by crafting (user decision, supersedes Tracks 01/03/06)

Tracks 01/03/06 designed around a "greedy harvest run" (instability timer paying +25%/+50% yield for staying longer, Clean Extraction bonus, Fracture-phase rewards) bridged by capped offline production (60–80% efficiency, 4h→16h cap, welcome-back screen). **Neonyne overruled both on 25 Dec 2026: no greed/instability-profit mechanic, no idle/offline elements — active play only — and dimensions are unlocked by crafting items.** Track 03/07 are being updated to match; this section is the plan of record.

**What this means:**
- **No instability-profit loop:** no yield bonus for staying in a dimension longer, no Clean Extraction/Fracture bonus, no emergency auto-warp clock. A dimension visit ends when the player decides their goal is done. Challenge inside a dimension comes from its hazard + factory modifier (heat, clog, power surges, bot-slowing cold — problems to engineer around), never from a profit timer. Nothing built or banked is ever lost; warping out is always free and safe.
- **No idle/offline production:** the simulation runs only while the player is actively playing. Closing/backgrounding the app freezes the factory exactly as-is (autosave + instant resume to the same state); reopening shows no welcome-back haul, because nothing was produced. No offline cap, efficiency %, stasis research, or clock-cheat defence to design, tune or test — that whole subsystem is deleted, not deferred.
- **Dimensions unlocked by crafting:** each new dimension (or dimension tier) is opened by crafting a specific item — a Vector and/or per-dimension attunement key — from resources available in dimensions already unlocked. The questbook names the item, its recipe and where its ingredients come from ("Craft a Storm Attunement from Magnetite-free Electric components to unlock Storm Reef"), so unlocking is itself a factory goal, in the modded-Minecraft tradition. Crafted unlocks are permanent; revisiting an unlocked dimension never re-charges the key.
- **Progression loop restated:** craft unlock item → warp to new dimension → harvest its unique resource + learn its hazard/modifier → build ship part → part + components enable crafting the next Vector/unlock. The questbook/spaceship spine (§2.5) supplies the "why hop next" that greed timers and offline check-ins used to provide.
- **Session/retention consequence (honest):** without idle check-ins there is no "collect and leave" 2-minute session and no offline reason to return daily. Sessions are active expeditions/building sessions; return hooks are anticipation only — next ship part visibly ghosted on the scaffold, next crafted unlock with exact recipe, pinned quest with bottleneck named. No streaks, expiry, decay or loss-framed notifications (unchanged). See Risk #7.
- **Architecture simplification:** no coarse-step offline replay, no offline equivalence tests, no high-water-mark clock defence (§6). Save = exact sim state; resume = continue ticking. Bots/anchors likewise only work while playing — an anchored dimension is a permanent warp point and bot deployment site during play, not an offline collector.

### 2.3 Art style: voxel (user decision) vs low-poly hybrid (Track 04) vs voxel caution (Track 02)

Track 04 recommended chunky low-poly with chibi proportions and voxel-*like* language, not true voxel meshes; Track 02 warned voxel only pays if destructible voxel terrain is core gameplay. **Neonyne chose voxel.** The plan honours that while absorbing both tracks' warnings:

- **Voxel look, chunky clusters — not fine voxel detail.** Characters, machines, bots, trees and nodes built from large clean voxel blocks with strong silhouettes, readable at isometric distance on a phone (Track 03 art direction). Concept-art density is explicitly out. One accent colour per resource/machine family; teal/cyan + orange identity; glowing cyan warp core as focal point; hazard states via pulsing icon + emissive voxel swap on the exact tile.
- **Voxel meshes, not a voxel simulation.** The factory is machines/bots on a grid inside a bounded cube — there is no destructible voxel terrain to simulate, so we do not pay for a full voxel engine. Machines/bots/Neo are authored voxel models split into **rigid parts** (Track 04's rigging advice + Track 02's rigid-part instancing: 300 bots × 5 parts = 5 draw calls, shader/procedural animation, no skeletal rigs for bots/machines; Neo chunky proportions, blank visor, big boots/pickaxe/backpack core).
- **Greedy meshing where it actually helps:** static dimension terrain/islands/floors as face-culled chunk meshes (32³ or 16×32×16 columns), greedy merging for opaque flat surfaces, meshing in Burst Jobs with budgeted uploads, **texture array not atlas** (greedy UVs >1.0 break atlases), grid DDA picking instead of MeshColliders, never instanced individual terrain cubes (Track 02 §6). If a dimension's terrain is a simple island, a merged authored mesh may beat chunk meshing entirely — decide per dimension, prototype both in the stress scene (§10).
- **Tools:** MagicaVoxel (concepts/static props, fastest static authoring — Track 04 cost table: simple machine 20–60 min voxel vs 45–120 low-poly) + Blockbench (part hierarchies, pivots, keyframe animation for Neo) + Blender (cleanup/decimation). Mixamo only if Neo's proportions pass its auto-rig; plan Generic hand-keyed fallback.
- **Asset-base consequence:** Kenney's CC0 Factory/Nature kits (Track 04's recommended foundation) are low-poly and now clash with the locked style — demote them to greybox/reference only. The **Voxel Character Collection** (free, 30 rigged voxel characters) becomes the on-style placeholder source for Neo/NPCs. Free factory-machine art remains thin (paid kits excluded by the free-only rule), so machines are largely our own voxel models — which protects style coherence anyway. Nature/skybox/UI freebies from Track 04's table still apply after palette recolour; reject anything whose proportions clash (palette fixes colour, not proportions).
- **Coherence system unchanged (Track 04 §3):** ≤32-colour palette, one palette atlas/texture, one shared flat/stepped Shader Graph material, ≤8 scene materials, teal fog + split-tone grading, bloom for emissives only. Dimension identity via voxel palette + signature shapes; ages read through voxel materials (rust → brass → copper/blue → white ceramic/orange → black glass/violet).
- **Licence discipline unchanged:** Asset Store raw files never in a public GitHub repo (Standard EULA, no redistribution); CC0 safe to commit; joystick/inventory are per-seat Extension Assets (≤2 computers); save licence text at download; verify $0 + licence line at acquisition (Track 04 §2.5, §7).

### 2.4 Smaller reconciliations

- **Sim tick rate:** Track 02 said 10–20 Hz, Track 06 said 10 Hz. **Plan: 10 Hz** with render interpolation; raise only if bot movement feels steppy in playtest.
- **Draw-call/tris budgets:** Track 04 (60–100 draws, 100k–250k tris, weaker-floor device) vs Track 02 (≤150 draws, 250k–400k tris on the POCO). **Plan: design to Track 04's floor, treat Track 02's numbers as the POCO stretch ceiling** (§5). POCO runs High tier; a Helio G99/Adreno 610-class floor stays playable at 30 fps.
- **Bot counts:** Track 03's gameplay cap (32 visible bots max, type limits) is far below Track 02's performance ceiling (100–300 rigid-part bots). **Gameplay cap wins** — performance headroom is spent on items/machines/thermals instead. Bots only work while the player plays (§2.2) — no offline/anchored throughput numbers.
- **Session shape (revised §2.2):** no idle check-in session exists. **Plan: short active expedition (~5–10 min: warp in, harvest a named goal, warp out) / building session (15–40 min: expand factory, craft unlock/part)** — nested goals are quest / ship part / Vector, not timers. A session can end cleanly at any warp-out; autosave/resume is exact.
- **MVP size:** Track 06's MVP (2 dimensions, 1 chain) vs Track 03's MVP (6 dimensions, ~20 recipes, 3 ages). **Plan: two-stage MVP** — greybox proof (Track 06 scope) gates content build-out to closed-test MVP (Track 03 scope, trimmed) (§3).
- **Campaign length:** Track 03's 18–30h / five ages is the full arc, not the launch requirement. **Plan: launch at Vector III–IV content depth if needed, Quantum age + Deep Vectors as expansion** — ship a complete finite arc so the game satisfies even if updates slow (Track 01 risk 7).

### 2.5 Questbook & spaceship (user decision, Tracks 07a/07b/07c reconciled in `07-questbook.md`)

Neonyne decided 25 Dec 2026: **questbook structure, overarching goal = build a spaceship, parts need resources from different dimensions.** The three questbook tracks disagreed on part count (5 grouped vs 10), MVP cut, runs-per-part (3–5 + strict freshness vs 2–3 hard cap) and questbook UI (FTB graph vs chapter tabs + vertical spine). Reconciled plan (full design + reconciliation log: `07-questbook.md`):

- **10 functional ship parts across 7 chapters + Deep Vectors epilogue** (Keel & Hull → Cargo Hold → Life Support → Propellant Tanks → Main Engine → Power Core → Navigation Array → Shield Generator → Warp Drive → Quantum Anchor), 74 main + 28 side quests. Every part changes play on install (storage, bot endurance/hazard resistance, warp charge, dimension cards… — part functions that referenced offline cap/instability are redesigned per §2.2), not just the silhouette. Ship scaffold + ghost silhouette docked above the cube in the Void hub is the progress bar, questbook entry point and store screenshot.
- **Forced hopping without grind walls:** each part's unique resource comes from one dimension family, sized at **2–3 focused runs, hard cap 3**; bulk costs payable from factory production while playing. Unique resources never come from contracts/Recycler/rewards (the hop is the game), but banked stockpile counts — no chapter-window freshness expiry.
- **Crafted-unlock loop:** craft Vector/attunement item → dimension unlocks permanently → dimension supplies parts → chapter parts + components enable crafting the next unlock (§2.2). Dimension cards carry an orange **"NEEDED FOR: <PART>"** tag with exact have/need for the pinned quest; locked cards show the exact item to craft and its recipe progress.
- **Questbook UX:** chapter tabs + vertical quest spine + pinned ship-silhouette header + detail bottom sheet (what / how much / where from / unlocks, one-tap Warp-to-source) — not a free-form node graph, which is a PC-mouse UI. One pinned objective on HUD, unchanged.
- **MVP:** Chapters 0–2 + Chapter 3 through Main Engine install = **parts 1–5, ship 50%**, 6 MVP dimensions (§3 Stage B). Locked chapters/parts visible as silhouettes from minute one.
- **Finale:** 5-quest Launch chapter (fuel, charge, crew bots, final checks, launch cinematic — cube becomes the ship's cargo bay), then Deep Vectors + second ship class + free build. Ship naming by player at Keel install recommended (Decision #13); launch-finale vs ship-as-platform endgame is Decision #14.

---

## 3. MVP scope (in / out)

Two stages. **Stage A proves the loop; Stage B is what closed-test players get.** Nothing from Stage B starts until Stage A's gate passes on the POCO (Track 06 milestone rule: AI code velocity must not outpace design validation).

### Stage A — Greybox proof (Track 06 MVP slice)
**In:** 1 cube interior on a grid; 2 dimensions; 3 resources; 1 production chain end-to-end (mine → smelt → assemble); Albion controls (joystick + tap-to-move + tap-node-to-mine, ≤4–5 big right-side buttons: Build / Bots / Warp / Interact); manual mining; place/remove/inspect machines with touch UX first (ghost preview, snap, undo, 48dp targets); one power constraint (global pool, proportional brownout); warp between dimensions, second dimension unlocked by crafting its attunement item; one dimension hazard/modifier to engineer around (no instability/profit timer, §2.2); questbook spine skeleton (pinned objective + chapter tabs) with ship scaffold/ghost above the cube and Keel delivery as the Stage A finale beat (`07-questbook.md`); save/load with exact freeze/resume (no offline production); voxel greybox art (chunky blocks, palette material); device build at target FPS.
**Gate:** loop playable start → warp → harvest → build on device; fun-or-fix verdict from Neonyne's hands, not from a spreadsheet.

### Stage B — Closed-test MVP (Track 03 scope, trimmed to fit)
**In:** Scrap + Mechanical + early Electric ages; **6 dimensions** (from the 8-archetype table, renamed to avoid Cube Warper copying); ~18–22 recipes (≤2 ingredients early, chain depth ≤3); 10–12 machines; **Hauler bot (~60–75 min) + Miner bot (~2h)** with dock/charge limits; Vector I–II with visible cube expansion; per-dimension crafted attunement unlocks; 1 anchored dimension (permanent warp point/bot deployment during play, not offline collection); **questbook Chapters 0–2 + Chapter 3 through Main Engine — ship parts 1–5 installed (ship 50%), scaffold/ghost/delivery celebration, chapter tabs + vertical spine + detail sheet** (`07-questbook.md`); one-objective quest HUD + optional contracts; dimension cards with mandatory "Feeds:" line + orange "NEEDED FOR: <PART>" tag + locked-card crafted-unlock recipe; onboarding script (automation by minute 3, closed loop by minute 4); settings/accessibility pass; analytics + crash reporting live; ~3–4 hours of objective chain.
**Success criteria (Track 03):** first automated line <15 min; first Hauler 60–75 min; player can state next ship part's needs and which dimension feeds it without a wiki; no part takes >3 unique-resource runs; a short active expedition gives visible progress toward the pinned part/unlock; bots helpful but belts/drills still useful; nothing progresses while the app is closed, by design (§2.2).

### 1.0 scope (post-closed-test, gated on metrics)
Electric complete + Autonomous age; **questbook Chapters 4–5 (Power Core, Navigation Array, Shield Generator, Warp Drive, Quantum Anchor) + Launch chapter** as content gates allow; 10 named dimensions (variants via tiers/modifiers); Builder + Tender bots; anchors ×2; alternate recipes; shrines; featured-dimension rotation; production graph. (No cosmetics sales, no purchase — completely free, §2.1.)

### Explicitly out (until proven otherwise)
Tower defence/enemies/core HP (scrapped by Neonyne — permanently out unless revisited); multiplayer/co-op (async blueprint sharing is the cheap substitute, later); fluids as a full system (≤1 fluid per recipe, late); trains; procedural/infinite dimensions; modding; iOS; cloud save (design gzip in now, ship GPGS mirror post-launch); localisation beyond string-table readiness; destructible voxel terrain; ship interior/crew sim/space combat/navigation gameplay (ship = scaffold + 10 bolt-on parts + launch cinematic, `07-questbook.md` §10); subscription; ads/IAP of any kind (§2.1 — completely free); idle/offline production, welcome-back hauls and offline caps (§2.2 — active play only); instability/greed yield bonuses and profit timers (§2.2); PC/Steam port (Phase-2 option — design UI/controls so it isn't a rewrite, Track 01).

**Scope rule (Track 06):** every new idea displaces something. Content multiplies (dimension × resource × recipe × machine × tutorial); warping is a multiplier. New dimension only with a new hazard or factory verb (Track 03).

---

## 4. Phased roadmap with rough effort and gates

Effort = focused build time, solo dev + AI subagents in parallel, free system assets used as planned. Ranges are honest-uncertain; **gates matter more than dates.** Calendar items (tester recruitment) run in parallel from Phase 0 — they are on the critical path even though they need no code.

| Phase | Build | Gate to exit | Effort |
|---|---|---|---|
| **0. Foundations** | Project structure + asmdefs (Core/Game/Editor/Tests), definition ScriptableObjects + registry validation, 10 Hz tick driver, batchmode build script, `.gitignore`/LFS/YAMLMerge (local only — no push until Neonyne says), URP baseline settings (§5), stress-scene perf baseline on POCO, palette + voxel template assets. **In parallel (no code): start recruiting 20+ closed-test testers; lock package name.** (No payout check needed — completely free, §2.1.) | Empty sim ticks; Edit Mode test runs; APK installs; perf baseline recorded | 3–5 days |
| **1. Greybox core loop** | Stage A scope (§3): grid/cube, Albion controls, manual mining, machine placement UX, 1 chain, power pool + brownout, warp + crafted dimension unlock, 2 dimensions, 1 hazard/modifier | Loop playable on device; Neonyne fun-or-fix verdict; placement-task playtest passes | 1–2 weeks |
| **2. Automation** | Hauler + Miner bots (rigid-part instanced, dock/charge/type caps), machine buffers + status UI, questbook Chapters 0–1 (spine/tabs/detail sheet, ship scaffold + Keel/Cargo deliveries), Vector I unlock + cube expansion, dimension cards with NEEDED FOR tags + locked-card unlock recipes | Bots visibly replace manual labour; 15-min session holds together; first-Hauler timing in range | 1–2 weeks |
| **3. Persistence & polish** | Save envelope + atomic writes + migrators + golden fixtures, exact freeze/resume on pause/background (no offline sim, §2.2), settings, accessibility (targets/contrast/text scale/reduce-motion), localisation-ready strings, onboarding script, audio/VFX pass, voxel art pass on Stage B content | Kill app mid-write → save survives; background/resume returns to exact sim state with zero production while away; old fixture migrates; FTUE funnel instrumented | 1 week |
| **4. Content to closed-test MVP** | Stage B scope (§3): 6 dimensions, ages to early Electric, 18–22 recipes, Vector II, 1 anchor, contracts, questbook to Main Engine (parts 1–5, ship 50%). Balance pass with config-driven numbers, incl. runs-per-part vs 3-run cap | 3–4h objective chain completable ending in Engine install; no wiki needed; perf soak passes (§5) | 2–4 weeks |
| **5. Closed test** | Play Console account ($25), keystore + Play App Signing, AAB (API 36, ARM64, IL2CPP) via local batchmode, internal → closed track (≥12 testers opted in continuously ≥14 days — recruit 20+), GameAnalytics + Crashlytics live, weekly builds, crash/FTUE triage | Closed-test requirement satisfied; crash-free ≥99%; tutorial completion ≥75–80%; no save-loss bugs | 1 week + 14-day calendar |
| **6. Soft launch → 1.0** | Community soft launch (r/incremental_games, Discord, itch.io devlogs, ASO) leading with 'free, no ads, no timers'; staged rollout 10% → 50% → 100%; D1/D7 gates (below) | D1 ≥30%, D7 ≥10–12%, rating ≥4.5★; if D1 <25%, fix onboarding before spending launch attention (no conversion gate — completely free) | 2–4 weeks + monitoring |
| **7. Live / free updates** | QoL patches every 2–4 weeks; content every 6–10 weeks as hobby cadence allows; Autonomous/Quantum ages with questbook Chapters 4–6 (parts 6–10 + Launch), Builder/Tender/Prospector/Courier bots, new dimensions, Deep Vectors/second-ship/free-build post-game, GPGS cloud-save mirror — all free updates, no packs/cosmetics sales (§2.1) | Each addition ships behind a playable-build gate; roadmap public in Discord/itch | Ongoing |

**Beta metrics to validate (Tracks 01, 03, 05):** time to first mine/drill/closed loop/warp (<1m/<3m/<5m/<15m); FTUE step funnel; session-length distribution (healthy = expeditions + building sessions, no idle check-ins); % sessions ending at clean warp-out; crafted-unlock completion rate; quest stuck time; crash-free ≥99%; battery drain per 30 min; installs + rating (no conversion metric — completely free).

**Parallelisation note:** art (voxel models per dimension), content data (recipes/dimensions as ScriptableObjects), and code (sim/presentation/UI) are separable workstreams for subagents — with one owner per scene/prefab at a time to avoid YAML merge corruption (Track 06 §3.3).

---

## 5. Performance budgets

Design to the weaker floor, stretch on the POCO (§2.4). All numbers are planning budgets to validate on device — the prototype stress test (§10) is how they get locked. Full detail: Track 02 §§2–4, Track 04 §4.

### Frame budget
- **Stable 60 fps, not 120** (`targetFrameRate = 60` explicitly; mobile default is 30). Locked 30 as battery-saver/thermal-emergency/low tier, with hysteresis.
- Sustained p95 ≈ 11–12 ms per stage (CPU and GPU overlap; 16.67 ms interval). CPU: sim 3–4 ms, animation/physics 1–2, culling/submission 2–3, UI 0.5–1, steady-state GC ≈ 0. GPU: shadow 1–2, opaque 5–7, transparency ≤1.5, post ≤1.5, UI/composition ≤1.
- **Thermals decide:** POCO X6 Pro retains only ~67–71% of peak GPU in prolonged stress. Assume 30–35% loss; judge at minutes 15–20 of a worst-case soak (case off, not charging, fixed brightness), never minute 1.

### Scene budgets
| Metric | Design target (floor) | Stretch ceiling (POCO) |
|---|---:|---:|
| Draw calls / batches | 60–100 | ≤150 (250 if mostly instanced/SRP-batched) |
| SetPass calls | ≤30–50 | 80 |
| Visible triangles | 100k–250k | 250k–400k (~500k max) |
| Visible item instances | 2,000–3,000 | 5,000–8,000 (no shadow cast, chunk-culled) |
| Machine instances incl. animated parts | 500 | 1,000–1,500 |
| Bots rendered | **32 gameplay cap** (Track 03) | perf ceiling 100–300 rigid-part; skinned+Animator <20 |
| Scene materials | ≤8 | ≤8 |
| Texture memory | palette art ≪32 MB resident | ≤250 MB cap |
| Initial download | <150 MB | <200 MB hard (mobile-data warning above) |
| Realtime shadow lights | 1 | 1 |

Per-asset: machines ≤800 tris typical; belt/pipe tile 12–200 instanced; bot 500–2,000; Neo 2,000–8,000; warp core 2,000–5,000 (Track 04 §4).

### Rendering baseline (URP, Unity 6)
Forward path; render scale **0.80 dynamic 0.65–0.85** (UI stays native); MSAA 2× (A/B vs FXAA); HDR/depth/opaque textures **off**; 1 directional light; additional lights off/per-vertex; **hard shadows 1024, 1 cascade**, distance tuned to camera footprint; items/bots cast no shadows (blob/fake AO), machines maybe; minimal post (LUT/vignette, low-iteration bloom for emissives only; no SSAO/DoF/motion blur on default tier); SRP Batcher on; Optimized Frame Pacing on; Vulkan first, GLES3 fallback; incremental GC on. Quality tiers Low/Medium(default)/High, auto-picked from device class + user override (Track 02 §2).

### Instancing rules (the traps that matter)
- In URP, SRP Batcher takes priority on MeshRenderers — the "Enable GPU Instancing" checkbox alone does nothing. Instance from code via `Graphics.RenderMeshInstanced`: **511 instances/call by default, 1,023 with `assumeuniformscaling`**; chunk spatially (per floor / 16×16 region) with tight `worldBounds` (no per-instance culling otherwise).
- `MaterialPropertyBlock` breaks SRP Batcher and excludes renderers from GPU Resident Drawer — avoid on batched objects.
- GPU Resident Drawer (Forward+ + Vulkan) is an A/B experiment once batches exceed ~250–300, not a default. `RenderMeshIndirect` only above ~5–10k visible instances.
- Shader-driven motion: items/belts/pistons/rotors animate from `_Time` + per-instance phase; CPU updates only on enter/leave. Machines shader-animated; bots rigid-part instanced with Burst-computed part matrices; Animator reserved for Neo/hero (<20).
- Voxel terrain: face-culled chunk meshes, greedy for opaque flats, Burst meshing, texture array, DDA picking (§2.3). Never a GameObject/physics object per belt item; never a MeshCollider per chunk rebuild.

### Textures & build
ASTC 6×6 default (4×4–5×5 UI/hero, 8×8 backgrounds); mipmaps on for 3D, off for palette/UI; Read/Write off; palette texture 128²–256² point-sampled, no mips; cap textures at 2048. **IL2CPP + ARM64 only for release** (Mono for dev iteration); stripping Medium + `link.xml` for save/reflection types; .NET Standard 2.1; no Addressables day one (adopt for downloadable dimension packs later); tiny bootstrap scene, fast cold start to playable.

### Acceptance criteria (soak test)
Worst-case factory scene, 20–30 min run: minutes 15–20 p95 frame ≤16.7 ms, GPU p95 ≤12–13 ms, CPU p95 ≤11–12 ms, dynamic resolution not pinned at minimum, thermal status below severe, no repeated p99 hitches, zero steady-state GC spikes. Profile on device (Unity Profiler, Frame Debugger, Memory Profiler; AGI/Arm tools for Mali) — editor numbers are meaningless.

---

## 6. Architecture summary

Full detail: Track 06 §1–§3, Track 02 §1. The one decision that carries the game: **simulation rules never depend on Unity scene objects.**

```
MonoBehaviour shell: Neo, camera, UI, placement/interaction, VFX, free joystick/inventory
        │  commands queued → applied at tick boundaries
NeoCube.Core (plain C#, noEngineReferences): 10 Hz fixed tick, integer ticks/counts,
        seeded RNG, items-as-counts, gap-compressed belts, sleeping machines,
        SoA arrays + Burst Jobs on hot loops
        │  packed instance buffers, chunked by floor/region
Render: Graphics.RenderMeshInstanced (items / machine parts / bot parts, shader motion)
        + SRP Batcher for heterogeneous objects + voxel chunk meshes for terrain
```

- **Assemblies:** `NeoCube.Core` (sim, state, save DTOs, RNG — no Unity references), `NeoCube.Game` (MonoBehaviours, ScriptableObject definitions, UI/input), `NeoCube.Editor` (validators), Edit/Play Mode test assemblies. No assembly per machine type.
- **Data-driven definitions:** Items/Machines/Recipes/Dimensions/Upgrades/Bots as ScriptableObjects in Game, converted to plain Core defs at bootstrap. **Stable string IDs forever** (`item.iron_plate`, `dimension.…`) — never save asset names, enum ordinals, or references as identity. Registry validation at bootstrap (duplicate IDs, broken recipe refs, unreachable unlocks) fails loudly in dev.
- **Tick:** accumulator pattern, cap steps/frame, interpolation alpha for presentation; commands applied at tick boundaries (doubles as a bug-reproduction command log); speed controls change ticks-per-second, never tick meaning; `FixedUpdate`/physics is never the factory clock.
- **Sim performance:** active-list + next-wake-time sleeping machines (50–90% of a mature factory may be blocked/starved — zero work); batched jobs, never a job per machine; no LINQ/allocations/strings in `Tick()`; deterministic entity-ID order; cheap determinism subset (integer state, seeded sim RNG separate from cosmetic RNG, no `Time.time`/`UnityEngine.Random` in Core).
- **No DOTS/ECS for v1** (Track 02 §1.2): ecosystem lacks UI/animation, free assets assume MonoBehaviour, learning cost 3–6 months to full productivity. Hybrid captures most benefit; SoA layout transfers if actively-simulated bots ever exceed ~2–5k (gameplay cap is 32 — they won't).
- **Save:** one versioned JSON envelope per slot in `persistentDataPath` (Newtonsoft), atomic `.tmp` + fsync + `File.Replace` with `.bak`, SHA-256, chained `JObject` migrators, golden fixture per schema version, sanitize-on-load, quarantine corrupt files, save on `OnApplicationPause` + debounced autosave, PlayerPrefs settings-only. Serialize authoritative state with stable IDs; recompute everything derived. `compression` field from day one (GPGS 3 MB/file limit later). **Lock package/company/product names before first public build** or saves "vanish."
- **No offline simulation (§2.2):** sim ticks only while playing; pause/background freezes state, autosave captures it exactly, resume continues ticking. No coarse-step replay, no clock-cheat defence, no welcome-back computation — simpler save and one less subsystem to test.
- **Testing:** Edit Mode = bulk (recipe gating, power, bots, warp, crafted-unlock gating, save/migration, definition validation); Play Mode = small integration suite. **Rule: every sim rule ships with an Edit Mode test.** If a rule can only be tested in Play Mode, logic has leaked into a MonoBehaviour.
- **Localisation/accessibility readiness from day one:** string tables + keys in definitions (no hard-coded player text), Smart Strings for plurals, layout headroom + pseudo-locale; 48dp targets, 4.5:1 contrast, never colour alone (icon+shape+label per resource/state), UI scale 100/125/150%, reduce-motion option, undo everywhere.
- **Build/CI (free):** local headless batchmode builds primary (signed-in Personal licence, warm cache); Unity Build Automation free tier (200 Win/100 Linux/100 Mac min/mo) for manual/tag clean-checkout verification (~5–15 builds/mo); **do not plan on GitHub-hosted GameCI** — Personal is named-user online sign-in only, offline activation is Enterprise/Industry only, containers generally cannot activate (Track 06 §3.1). Optional self-hosted runner later, private repo only.
- **VCS:** Visible Meta Files + Force Text; Unity `.gitignore` before first `git add` (plus keystores, Asset Store raw files); selective Git LFS for large binaries only, never YAML (10 GiB free; every clone/CI pull burns bandwidth); UnityYAMLMerge locally; one owner per scene; scenes built from prefabs + data. **No push until Neonyne says so** — and when that day comes, Asset Store files stay out of any public repo (§2.3).

---

## 7. Release checklist (completely free — no monetisation)

Model per §2.1: no ads, no IAP, no Play Billing. Full process detail: Track 05 (its paid models superseded). **Total unavoidable cash to launch on Play: $25.**

### Payout eligibility: moot (completely free)
Track 05 flagged that Syria may not be on Google Play's developer/merchant registration lists, which would have blocked revenue collection via Play Billing. **With no ads/IAP there is no revenue, no merchant account and no payout to collect — this risk is moot** (§2.1, Decision #1 resolved). What remains if publishing on Play: a developer account ($25 one-time, identity verification) and the closed-test gate below. If even a free-app developer account proves unavailable from Neonyne's country, fallbacks are itch.io / direct APK / F-Droid-style distribution — check account eligibility when registering, not before building.

### Google Play gates (verified Dec 2026, Track 05 §3)
- [ ] Developer account: **$25 one-time**, identity verification + real-device verification (Play Console app, non-rooted Android 10+)
- [ ] **Closed test: ≥12 testers opted in continuously ≥14 days** (personal accounts created after 13 Nov 2023) before production access — recruit **20+**, brief them to stay opted in; production review ≤7 days after applying
- [ ] Target **API 36** (required since 31 Aug 2026; floor rises every August — calendar it)
- [ ] **.aab**, ARM64/IL2CPP, Play App Signing, custom upload keystore created early + backed up in two secure locations, never committed
- [ ] Package name locked forever (e.g. `com.neocube.game` — confirm, §9); versionCode increases every upload; 16 KB page-size support (enforcement tightening 1 Feb 2027 — stay on current 6000.3 patch)
- [ ] Data-safety form + privacy policy URL (required even if collecting nothing; must match actual SDKs — no ads/IAP SDKs keeps this short); content rating; target-audience declaration (not directed at children); declare **no ads, no IAP**; account-free launch (local saves) avoids account-deletion flow
- [ ] No merchant/payout/service-fee setup — completely free, nothing to sell (§2.1)

### Analytics & crash reporting (free)
- [ ] **GameAnalytics** (free, no MAU cap) primary + **Firebase Crashlytics** (free) for IL2CPP native crashes; Play Console vitals weekly
- [ ] ~20 lean events from first closed build: session start/end, FTUE steps, first warp, dimension entered, machine placed, bot unlocked, dimension unlock crafted, ship part installed, crash-free rate (no purchase funnel — completely free)
- [ ] Declare everything in data safety; analytics opt-out in settings; no advertising ID (no ads SDK). Consider whether analytics is worth it at all for a free hobby release — Crashlytics + Play vitals alone is a defensible minimal stack

### ASO & community (free, no paid UA)
- [ ] Title ≤30 chars, brand + keyword (e.g. `NeoCube: Factory Warp`); short description ≤80 with hook (no "idle/offline" keywords — active play only, §2.2); full description leads with fantasy, states "Completely free. No ads. No timers. No pay-to-win."
- [ ] Icon: one bold voxel warp cube, glowing core, readable at 32px, no text (Track 04 §5: 512×512, adaptive 66dp safe zone); feature graphic 1024×500; 6–8 portrait screenshots, first two sell the loop (cube + belts + bots; warp moment), ≤6-word captions; 20–30s preview video, gameplay in first 3 seconds
- [ ] Localise listing (ES/PT/DE/RU/JA/KO) over time; Play Console listing experiments monthly, one change at a time
- [ ] Community: own Discord from closed-test stage (testers = founding members, credits + founder badge/title — earned, never sold); r/incremental_games (~194k) launch post — participate first, respect self-promo rules; also r/factorio, r/feedthebeast, Cube Warper/Warptorio Discords (respectfully, as inspiration — never imply affiliation, Track 01 risk 8); itch.io page + devlogs; 1–2 short GIF/video posts/week during development
- [ ] **No paid UA:** with no revenue there is nothing to pay acquisition back with. Growth is organic/community/creator-led, powered by the 'completely free, no ads, no timers' headline.

### Launch & liveops
- [ ] Staged rollout 10% → 50% → 100%; reply to every review week one; hotfix budget reserved (save-corruption fixes outrank everything, 24–72h)
- [ ] Rating prompt only after a delight moment (first successful warp / bot unlock), never first launch
- [ ] Cadence: QoL/balance every 2–4 weeks (remote config for economy tuning), content every 6–10 weeks, light seasonal dimension variants only — no FOMO battle passes, nothing sold; public roadmap in Discord/itch
- [ ] Soft-launch gates before global push: crash-free ≥99%, tutorial completion ≥75–80%, D1 ≥30%, D7 ≥10–12% (§4)

---

## 8. Top 10 risks with mitigations

| # | Risk | Why it bites | Mitigation |
|---|---|---|---|
| 1 | ~~Payout ineligibility (Syria)~~ **RESOLVED/MOOT** | Was: revenue collection via Play Billing may be impossible (Track 05 §9.1). Completely-free decision (§2.1) removes revenue, merchant account and payouts entirely | No action. Only residual: Play developer-account eligibility for a free app — check at registration; itch.io/direct APK fallback |
| 2 | **Scope / content multiplication** | Dimension × resource × recipe × machine × tutorial multiplies; warping is a multiplier; solo dev drowns (Track 06) | Two-stage MVP (§3); exclusions list; idea-displaces-something rule; new dimension only with new hazard/verb; playable-build gate per phase |
| 3 | **Complexity cliff / onboarding failure** | Modded-Minecraft progression vs median mobile D1 retention 14–27%; unexplained systems killed Cube Warper late game (Tracks 01, 03) | Automation by minute 3, closed loop minute 4; one objective always legible with bottleneck named; recipes ≤2 ingredients early; every machine explained at unlock; stuck detection + ghost layouts; FTUE funnel instrumented |
| 4 | **Touch controls / QoL** | #1 complaint across all comps: clumsy placement, small buttons, no mass-upgrade, belt routing on small screens (Track 01 §3) | Albion hybrid (joystick + tap-to-move + build-mode camera); auto-connect machines; mass-upgrade, undo, copy-cluster; 48dp targets; prototype placement UX before adding buildings; playtest placement tasks specifically |
| 5 | **Performance / thermal collapse as factories grow** | shapez mobile + Sandship died exactly when factories got fun; POCO sustains ~67–71% peak GPU (Tracks 01, 02) | Budgets §5 from prototype day one; items-as-counts + instancing + sleeping machines; design bot cap 32; quality tiers + dynamic resolution; 15–20 min soak acceptance; test one tier below POCO |
| 6 | **Save loss / migration breakage** | Weeks of factory gone = trust destroyed; Sandship/shapez save loss is review poison (Tracks 01, 06) | Atomic writes + `.bak` + daily rotation; schema migrators + golden fixtures; sanitize-on-load; lock package name early; save on pause; corrupt files quarantined, never silent wipe |
| 7 | **No-urgency boredom / retention without idle hooks** | No tower defence, and by decision (§2.2) no greed/instability-profit timer and no idle/offline check-in loop — the two usual mobile urgency/return engines are both out; "calm" can become "boring" and nothing pulls players back daily (Tracks 01, 03) | Purpose instead of pressure: questbook/spaceship spine gives every expedition a named goal ("NEEDED FOR: Engine"), ship visibly growing part by part, next crafted dimension unlock always shown with exact recipe; dimension hazards/modifiers as engineering problems; contracts/shrines during play; launch finale + Deep Vectors (`07-questbook.md`). Retention = anticipation (next part/unlock), never loss/streaks/expiry. Validate in closed test: D1/D7 without idle hooks is the metric to watch (§4) |
| 8 | **Discoverability in a niche** | Paid UA impossible with no revenue; "factory" search returns idle games; realistic ceiling 100k–1M installs (Track 01) | Community-first launch (modpack/factory/incremental audiences already understand the fantasy); ASO; devlog clips; itch.io free build; 'completely free, no ads, no timers' branding; PC/Steam as Phase-2 option where the genre audience concentrates |
| 9 | **Closed-test calendar gate + Play policy drift** | 12 testers × 14 continuous days delays launch weeks after game is ready; API floor rises yearly; data-safety mismatches block updates (Track 05) | Recruit 20+ testers during Phase 2–3; internal track early; current Unity version; minimal SDKs (no ads/IAP at all); declare everything; calendar August API deadline |
| 10 | **Solo live-ops burnout / abandonment perception** | Factory players invest dozens of hours, expect years of updates, punish abandonment (Sandship) (Tracks 01, 05) | Ship complete finite arc (Vector finale) satisfying even if updates slow; free updates over live-service FOMO; hobby-sustainable cadence (QoL 2–4 wks, content 6–10 wks); public roadmap; remote-config tuning instead of constant builds |

*Honourable mentions:* licence/price drift on free assets (verify at acquisition, save licence text — Track 04); Asset Store files in a public repo breaching EULA (gitignore them — §2.3); GameCI licence trap wasting weeks (local batchmode + UBA — §6); keystore loss (double backup, Play reset exists but costs days); IP adjacency to Cube Warper (original names/art/mechanics expression, never market as "Cube Warper mobile" — Track 01); dimension names echoing Cube Warper's gallery must be renamed (Track 03).

---

## 9. Decisions needed from Neonyne

Numbered, each with the recommended default. None block Phase 0–1 except #6 (needed before first public build, not before greybox). #1–#3 resolved by the completely-free decision.

1. ~~**Payout eligibility**~~ — **RESOLVED/MOOT (25 Dec 2026).** Completely free (§2.1): no revenue, no merchant account, no payouts. Residual only: Play developer-account eligibility for a free app, checked at registration (§7).
2. ~~**Monetisation model**~~ — **RESOLVED (25 Dec 2026): completely free — no ads, no IAP, no Warp Permit/unlock, no cosmetics sales.** Supersedes Track 01/05 paid models; revisit only if Neonyne asks (§2.1).
3. ~~**Demo boundary**~~ — **RESOLVED/MOOT:** no demo, no content gating; full game free (§2.1).
4. ~~**Offline numbers**~~ — **RESOLVED/MOOT (25 Dec 2026): no idle/offline elements at all — active play only (§2.2).** No cap/efficiency to tune. Likewise greed/instability-profit is removed by the same decision.
5. **Voxel scope:** Voxel *look* (chunky authored models + meshed static terrain, no destructible voxel world) vs true destructible/buildable voxel terrain? *Default: voxel look (§2.3) — destructible terrain is a different, much larger game.* Also confirm chunky-cluster readability rule over concept-art density.
6. **Package name:** Lock `com.neocube.game` (permanent; protects save path)? *Default: yes, before first public build.*
7. **PC/Steam port timing:** Mobile-only, fast-follow, or design-for-both now? *Default: mobile first, UI/controls kept port-friendly, Steam decision after closed-test metrics (genre audience is on PC; a free Steam/itch release fits the completely-free model).*
8. **Endgame shape:** Launch finale (ship complete) + Deep Vectors/second ship/free build vs prestige/"deep warp" resets vs seasonal dimension drops? *Default: launch finale + Deep Vectors (`07-questbook.md` §9); Quantum age may ship as a free content update. See also #14.*
9. **Localisation:** Launch languages beyond English (factory audiences strong in DE/CN/RU/JP; Arabic/RTL if targeted)? *Default: English at launch, string-table-ready from day one, localise listing first (ES/PT/DE/RU/JA/KO), game languages by demand.*
10. **GitHub push timing:** Still hold all source/art until you say go? *Default: hold (current instruction). When you say go: private repo, Unity `.gitignore`, Asset Store raw files excluded, README fixed.*
11. **Tester recruitment:** Start recruiting 20+ closed-test testers now (Discord/Reddit/friends) in parallel with development? *Default: yes — calendar gate, founding-member treatment.*
12. **Store identity:** Title/ASO direction (`NeoCube: Factory Warp` vs idle-keyword variants) and icon (voxel warp cube, glowing core, no text)? *Default: as §7; thumbnail-test icon at 32px before locking. Avoid leading with "idle/tycoon" — wrong audience expectations (Track 01), despite Track 05's keyword temptation.*
13. **Ship naming:** Player names the ship at Keel & Hull install (name on scaffold, questbook header, launch card; generated default if skipped, renameable)? *Default: yes — cheap, high attachment (`07-questbook.md` §9).*
14. **Finale shape:** Launch = ending + Deep Vectors/second ship/free build (ship leaves, cube remains) vs ship becomes a second warp platform endgame? *Default: launch finale + Deep Vectors; ship-as-platform only if playtest demand proves it — it is a scope multiplier (`07-questbook.md` §9).*
15. **Crafted dimension unlocks:** Vector per age tier + a per-dimension attunement item crafted from already-unlocked resources (permanent unlock, questbook shows recipe + progress)? *Default: yes as §2.2; exact item names/recipes tuned with Track 03/07 updates.*

---

## 10. Immediate next steps (once the prototype APK is tested on the POCO)

The performance prototype (orbit/pinch/tap-place, stress buttons 100–5,000 items, FPS HUD) is the right instrument — make it answer the load-bearing questions before content is built on its assumptions (Track 02 §10).

**Step 1 — Run the stress matrix properly (one phone session, ~1 hour):**
- Baseline first: `targetFrameRate = 60`, render scale 0.80, MSAA 2×, HDR/depth/opaque off, 1 directional light, 1024 hard shadows 1 cascade, items/bots not casting shadows, Optimized Frame Pacing on, Vulkan, IL2CPP ARM64 measured build (note scripting backend in results).
- HUD/logging: smoothed FPS + frame ms plus p95/p99 over rolling 5s, CPU main/render ms, GPU ms (`FrameTimingManager`), batches/SetPass/tris, render scale, session timer; log one line per 5s to a file.
- Items 100 → 500 → 1,000 → 2,500 → 5,000 → 8,000 visible shader-animated instances (2 min settle each, record p95); machines filling the grid then instanced parts to ~1,000; worst-case zoomed-out cube + dimension backdrop and zoomed-in Albion view.
- **Top step: full 15–20 min soak** — case off, not charging, fixed brightness, room temp noted. Judge minutes 15–20 against §5 acceptance criteria, not minute 1.

**Step 2 — A/B toggles in the prototype (cheap, decisive):** render scale 1.0/0.85/0.80/0.70; shadows on/off, 1024 vs 2048; MSAA off/2×/4× vs FXAA; instanced items vs pooled GameObject items (quantifies the instancing win); Forward vs Forward+GPU Resident Drawer at realistic machine counts; packed-struct instances vs Matrix4x4 upload at 5,000. **Add a voxel test scene:** one 32³ face-culled + greedy chunk field vs equivalent authored voxel-cluster meshes, same camera — locks the terrain approach in §2.3 with evidence.

**Step 3 — Lock the design envelope from results:** visible-item ceiling for design (if 5,000 fails but 2,500 passes comfortably, cap by design — chunk culling, item LOD/merging at distance — rather than re-architecting); render scale + AA default; shadow config; whether GPU Resident Drawer earns Forward+; quality-tier definitions. Record numbers in the research folder; update §5 budgets if evidence disagrees.

**Step 4 — Start Phase 0 foundations in parallel subagents:** (a) Core sim skeleton (asmdefs, tick driver, definition registry + validation, first Edit Mode tests); (b) presentation shell (URP baseline, instanced rendering pipeline, voxel palette material + template assets, Albion controls with free joystick); (c) build pipeline (batchmode script, `.gitignore`/LFS setup local-only, status-page wiring for build progress). No GitHub push.

**Step 5 — Non-code critical path, same week:** tester recruitment begins (Decision #11); package name locked (Decision #6); asset register started (free assets verified $0 + licence line saved at acquisition, voxel-first shortlist per §2.3).

**Step 6 — Greybox loop (Phase 1)** only after Steps 1–3 lock the envelope: grid/cube, Albion controls, manual mining, placement UX, one chain, power pool, warp + crafted dimension unlock, 2 dimensions — playable on the POCO for Neonyne's fun-or-fix verdict. Content breadth waits for that verdict.

---

*Sources: Tracks 01–06 and questbook Tracks 07a/07b/07c (reconciled in `07-questbook.md`) in this folder, each fully cited with URLs and check dates (25 Dec 2026). Figures for installs/revenue/prices are third-party estimates — directional, not audited. Re-verify Play requirements, Unity licence terms, and asset prices/licences at the moment each is acted on.*
