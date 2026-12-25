# NeoCube Research Track 1 — Market & Competitors

*Researched 25 December 2026. NeoCube: 3D mobile factory game (Unity, Android first, POCO X6 Pro 5G target) — a factory inside a cube that warps between dimensions to harvest resources. Inspired by Cube Warper (Minecraft modpack), Factorio, Mindustry, modded-Minecraft progression, mid-game automation bots, Albion Online-style controls. Tower defence scrapped. Free assets only. Solo/small-team scope.*

---

## Executive summary

1. **The factory/automation genre is proven, durable, and still growing — but it is a PC-first niche.** Factorio passed 3.5M copies by Christmas 2022 at ~500k copies/year with a strict no-sale $35 price, and its Space Age expansion sold 400k+ copies in its first days and 1M+ within a year. Satisfactory passed 5.5M copies by Feb 2024; Dyson Sphere Program passed 2.5M by Dec 2023; shapez + shapez 2 have sold 2M+ combined. These are multi-million-copy, 96–98% positive games — the audience is real, loyal, and willing to pay premium prices. It is just not a mass-market mobile audience.
2. **On mobile, the genre splits into two very different markets.** (a) "Real" factory games — Mindustry (5M+ Google Play installs, ~9.6M estimated total installs, 4.5★, free, no ads/IAP), Sandship (3.6M installs, 4.5★), Builderment (4.2★ Google Play / 4.6★ iOS), shapez mobile (500k+ installs, 4.3–4.4★) — reach hundreds of thousands to a few million installs. (b) Idle/tycoon games wearing factory clothes — Idle Miner Tycoon (150M downloads by 2022), Idle Factory Tycoon — reach tens of millions but are clicker/manager games with almost no factory design. NeoCube belongs to (a); do not benchmark expectations against (b).
3. **The warp premise is validated but not yet owned by a standalone game.** Cube Warper reached ~130k CurseForge downloads, was a CurseForge Modpack of the Year 2026 finalist, and grows ~800 downloads/day; Factorio's Warptorio2 has ~116k mod downloads. Players call the hexahedron "SUPER fun" and the concept "super unique" — but both are mods requiring a PC, Minecraft/Factorio, and hours of setup. Nobody has shipped "warp your factory between dimensions" as a polished, pick-up-and-play mobile game. That is NeoCube's differentiation wedge.
4. **The #1 killer on mobile is controls and QoL, not content.** Across Builderment, shapez mobile and Sandship reviews, the recurring complaints are: clumsy placement, small buttons/misclicks, no mass-upgrade, tedious belt routing on a small screen, performance collapse as factories grow, and save loss. Praise goes to: no ads, no pay-to-win, smooth performance, satisfying automation. NeoCube's Albion-style character controls (joystick/tap-to-move + right-side buttons) plus auto-connecting machines directly attack the genre's biggest mobile weakness — if executed well, this is a genuine edge, not just a style choice.
5. **Monetisation: this audience hates timers and loves paying once.** Sandship's most-hated feature is wait timers you pay gems to skip ("Better if it was paid, without this donation system" is a recurring review sentiment). Mindustry's free/no-ads/no-IAP model is praised constantly. Premium mobile indies (Balatro $9.99 → ~$22M mobile revenue; Stardew Valley $4.99 → ~$26M) prove factory-adjacent audiences pay upfront. Recommended model: **free download with a generous demo/first dimensions, one-time unlock ($4.99–$7.99), no ads, no timers, no premium currency.** Optional later: cosmetic packs / dimension DLC.
6. **Session design must serve two clocks.** Mobile-wide, top-quartile games average ~5-minute sessions, 5+ sessions/day; strategy games run longer (~37 min average session length in Adjust's 2025 data) and factory players happily play hours (Builderment Steam median reviewer playtime 14h; Cube Warper completion ~91h). NeoCube should be built around a **3–10 minute warp run** (warp in → harvest → build → warp out) that stacks into long factory-design sessions, with capped offline production so a 2-minute check-in always feels rewarding.
7. **Biggest risks:** (i) niche ceiling — realistic success is 100k–1M installs, not 10M; (ii) complexity cliff — modded-Minecraft progression can overwhelm mobile players without a quest-guided on-ramp; (iii) performance/battery on mid-range Android as factories scale; (iv) discoverability — paid UA is unaffordable at this niche's ARPU (strategy CPI ~$1.03), so growth must come from community/creator/organic channels.

---

## 1. Audience size signals

### 1.1 PC automation: the genre's centre of gravity

| Game | Signal | Price | Notes |
|---|---|---|---|
| Factorio | 3.5M copies by Dec 2022 (official, Wube), ~500k/yr run rate; Space Age 400k+ in first days, 1M+ by Oct 2025; 97–98% positive | $35, never discounted; expansion $35 | The genre anchor. Long tail is the story: steady sales years after launch, word-of-mouth driven. |
| Satisfactory | 5.5M copies by Feb 2024; 97% positive | $39.99 | 3D first-person factory; proves 3D + walk-around-your-factory works and sells. |
| Dyson Sphere Program | 2.5M+ by Dec 2023 (publisher), 96–97% positive | $19.99 | Small team (5 people at launch), mech character + interplanetary scale. |
| shapez / shapez 2 | 1.3M + 700k+ (2M+ combined), 98% positive at shapez 2 launch | ~$10 / ~$25 tier | "Calm" abstract factory; shapez 2 sold 150k in first EA weekend, 273k in month one vs 90k forecast. |
| Cube Warper (modpack) | ~130k CurseForge downloads, ~800/day growth, Modpack of the Year 2026 finalist | Free (needs Minecraft Java) | Direct premise validation. |
| Warptorio2 (Factorio mod) | ~116k downloads | Free (needs Factorio) | The original warp-factory concept; still updated (Space Age version ~15k). |

Sources: Factorio sales milestones and no-sale policy — https://gamacharts.com/blog/factorio-success-story ; https://levvvel.com/statistics/factorio/ . Satisfactory/DSP/shapez figures — https://plarium.com/en/blog/best-games-like-factorio/ ; https://www.cosmicstarships.com/game-reviews/dyson-sphere-program-review/ ; https://www.gamingonlinux.com/2024/09/shapez-2-is-a-huge-success-selling-over-270000-in-the-first-month-future-plans-detailed/comment_id=269881 ; https://www.gamesradar.com/games/simulation/steam-blocked-this-factorio-homages-early-access-release-5-times-so-its-developer-threw-caution-to-the-wind-with-a-full-release-instead-and-now-hes-sold-2-million-copies/ . Cube Warper — https://www.curseforge.com/minecraft/modpacks/cube-warper ; https://modscraper.app/minecraft/mods/78164 ; https://www.curseforge.com/community-picks/minecraft/moty2026-finalists-spotlight . Warptorio2 — https://mods.factorio.com/mod/warptorio2/dependencies?direction=in&sort=type&filter=all .

**Read:** the total addressable audience for "real" factory games is in the low millions of committed players, overwhelmingly on PC. They are high-retention, high-willingness-to-pay, and evangelical (Factorio/shapez growth is famously word-of-mouth and streamer-driven). A mobile game does not need to convert all of them — converting even 1–3% of the PC factory audience plus mobile-native strategy players is a strong indie outcome.

### 1.2 Mobile factory games: the actual comp set

| Game | Installs / rating | Model | Read |
|---|---|---|---|
| Mindustry | 5M+ Google Play tier; ~9.6M estimated installs; 4.5★ (140k ratings); still ~89k downloads/month | Free, no ads, no IAP (Android); $1.99 iOS | The mobile factory king. Factory + tower defence + RTS, open source, tiny size (~75–100MB), regular updates. Proof a deep factory game can thrive on phones. |
| Sandship: Crafting Factory | 3.6M installs; 4.5★ (180k ratings) | Free + gem IAP $1.99–$19.99, timers | Closest thematic comp (factory on a moving vessel). Loved concept/art; timers, bugs and abandoned development are the complaints. Updates effectively stopped ~2023–24. |
| Builderment | 4.2★ Google Play (1.3k ratings), 4.6★ iOS (3.4k ratings); Steam port $14.99, ~5k copies, 69% Mixed | Free + gem IAP, optional ads | Casual Factorio-like. Mobile players praise no forced ads/no P2W; complain about small-screen belt management, slow progression, no offline progress. Steam port shows mobile→PC price resistance ("mobile is free and identical"). |
| shapez (mobile, Playdigious) | 500k+ installs; 4.3–4.4★ (7.3k ratings) | Free demo to ~level 7, then one-time unlock (~$7) | Great game, divisive port: clumsy touch placement, zoom limits, blueprint friction, FPS collapse in big factories. Shows demand + the exact failure modes to avoid. |
| Idle Miner Tycoon / Idle Factory Tycoon | 150M / tens of millions downloads | F2P idle, ads + IAP | Different genre (manager clicker). Only relevant as a warning: "factory" keyword traffic on mobile is mostly idle-game traffic. |

Sources: Mindustry — https://play.google.com/store/apps/details?id=io.anuke.mindustry ; https://www.appbrain.com/app/mindustry/io.anuke.mindustry ; https://storetally.com/android/io.anuke.mindustry . Sandship — https://www.appbrain.com/app/sandship:-crafting-factory/com.rockbite.sandship ; https://gameloi.com/en/sandship-crafting-factory/ . Builderment — https://play.google.com/store/apps/details?id=com.builderment.builderment&hl=en ; https://appshunter.io/ios/compare-apps/1558592038-6450830779/builderment-vs-shapez-factory-game ; https://steam.reviews/games/2414110 . shapez mobile — https://play.google.com/store/apps/details?id=com.playdigious.shapez ; https://www.appbrain.com/app/shapez/com.playdigious.shapez . Idle — https://www.pocketgamer.biz/idle-miner-tycoon-hits-150-million-downloads/ .

**Read:** a good mobile factory game can reach 500k–5M installs over years, mostly organically, with a long tail if updated. Mindustry's numbers are the ceiling case (free + open source + a decade of updates); Sandship/Builderment/shapez-mobile (0.5M–3.6M) are the realistic comp band for a paid/unlock model. None of them has NeoCube's warp-between-dimensions hook or a character you walk around with — the shelf is not crowded.

### 1.3 Mobile market context

- Mobile is ~56% of global games revenue ($113.3B of $201.6B in 2025, Newzoo model); ~3B mobile players. Store IAP revenue ~$82B (Sensor Tower). The ocean is huge; NeoCube fishes a specific cove.
- Retention is brutal: median Day-1 retention ~14–27% depending on dataset, Day-30 under 1–4%. Onboarding quality decides everything.
- Paid acquisition is expensive: average CPI $0.56 in 2025 (+30% YoY); strategy CPI ~$1.03. At a $5 unlock with store cut, paid UA only works with exceptional conversion — plan for organic/community growth.
- Premium mobile works for the right games: Balatro (~3.4M downloads, ~$22.2M, $9.99, no IAP/ads), Stardew Valley (8.2M downloads, ~$26.3M, $4.99), Terraria (~$31.8M). Paid-app median price for indie ports ~$7.99 Google Play / $8.99 App Store. Minecraft ($6.99) is perennially the #1 paid Android game — sandbox/building audiences do pay upfront on mobile.

Sources: https://ataygames.com/mobile-gaming-statistics-2026 ; https://gamedevreports.substack.com/p/adjust-gaming-app-insights-report ; https://moonetix.com/academy/monetization/mobile-game-monetization-statistics ; https://mobilegamer.biz/the-indie-games-quietly-making-millions-on-mobile/ ; https://gamacharts.com/blog/how-many-indie-hits-reach-consoles-and-mobile ; https://getappniche.com/top-paid-apps .

---

## 2. Competitor deep dives

### 2.1 Cube Warper (Minecraft modpack) — the premise comp

Warp an evolving factory inside a central Hexahedron through 20+ custom dimensions; Create + Immersive Engineering + AE2 + Botania; FTB quest book; Minecraft 1.20.1 Forge.

**What players praise**
- The hexahedron mechanic itself: "SUPER fun"; teleporting the whole cube is visually satisfying and "super unique" within Minecraft.
- Linear, staged quest design — "I love a quest mod pack like this"; each stage introduces dimensions/resources to collect.
- Automation puzzles that force unusual setups ("so many weird and interesting things no other pack really ever makes you do"); shrine puzzles called the highlight.
- Calm pacing relative to combat packs; author actively made it more casual over updates (easier automation, endgame requirements nerfed ×20→×5).

**What players complain about**
- Repetitive setup tax: setting up a stone generator in nearly every dimension, up to ~30 minutes of repeated work per dimension if done wrong. The single most-cited gameplay flaw.
- No fast travel/flight; minimap disabled by default — traversal friction.
- Performance: immersive-portals lag late-game; 4GB RAM fine early, 6GB+ later; server test used ~9.2GB idle. Players build away from the cube to de-render it.
- Knowledge gaps: late-game machines introduced in quests without in-quest explanations; prior Create experience advised.
- Length/burnout: ~91h completion for a slow player; endgame ingredient grind caused burnout.

Sources: https://moddex.gg/modpack/cube-warper ; https://moddex.gg/modpack/cube-warper/reviews/5024 ; https://moddex.gg/modpack/cube-warper/reviews/5115 ; https://freaksmc.com/modpacks/cube-warper .

**Lessons for NeoCube:** keep the cube, the dimension-hopping, and the quest-staged progression. Kill the setup tax (machines/bots should make re-establishing in a new dimension fast and fun, never a repeated chore), explain every machine in-game at unlock, and compress 91 hours of modpack into a mobile-appropriate arc (see §4). Performance discipline is existential — Cube Warper players forgive lag because it's a free mod; paying mobile players won't.

### 2.2 Warptorio (Factorio mod) — the ancestor

Build your base on a platform that warps planet to planet, escaping biters before they overwhelm you (~116k downloads for Warptorio2; Space Age remake ~15k and actively updated). The pressure timer (warp or be overrun) is the core tension. NeoCube has scrapped tower defence, so the equivalent tension must come from instability/hazards/economics rather than enemies — the warp-or-else pressure is worth keeping in a forgiving form (rising instability = rising yield + rising risk, emergency auto-warp instead of death). Source: https://mods.factorio.com/mod/warptorio2/dependencies?direction=in&sort=type&filter=all .

### 2.3 Factorio — the quality bar

3.5M+ copies, $35 never on sale, 97–98% positive, ~500k copies/year years after launch, expansion converting 400k+ buyers in days. Factorio proves: (a) factory players pay full price and don't need discounts; (b) polish, QoL and simulation integrity are the product; (c) the long tail rewards years of updates and community trust; (d) "the factory must grow" is a retention engine no live-ops calendar can match. NeoCube cannot out-Factorio Factorio on depth — and shouldn't try. It wins on portability, session shape, character presence, and the warp hook. Sources: https://gamacharts.com/blog/factorio-success-story ; https://iga.outright.io/games/factorio/ .

### 2.4 Mindustry (mobile) — the mobile ceiling

5M+ Play installs (~9.6M estimated), 4.5★, free with no ads/IAP on Android, ~75MB, updated for years, open source with mod support. Reviews repeatedly say: "no ads/in-app purchases… extremely polished… feels like a full PC game… solid controls once you learn them." Complaints centre on learning curve/touch friction and time-consuming sessions. Note: Mindustry's hook includes tower defence + RTS, which NeoCube has scrapped — so NeoCube must replace that action layer with the warp/instability loop and character/bot activity, or it risks feeling like "Mindustry without the exciting part." Sources: https://play.google.com/store/apps/details?id=io.anuke.mindustry ; https://playdb.com/games/mindustry/ .

### 2.5 Sandship — the cautionary tale

3.6M installs, 4.5★, beautiful factory-on-a-vessel concept — and a graveyard of complaints: wait timers (30min–8h) skippable with gems, quest-gated progression that feels like "click where the hand points until you reach a purchase," production bugs at complexity, save/account loss, hard caps (20-recycler limit) that kill scaling, and development abandonment. Players explicitly say they'd rather pay full price than be timer-gated. NeoCube is thematically adjacent (factory in a travelling vessel) — Sandship proves demand for that fantasy on mobile and maps every monetisation/design landmine to avoid. Sources: https://gameloi.com/en/sandship-crafting-factory/ ; https://www.appbrain.com/app/sandship:-crafting-factory/com.rockbite.sandship ; https://apppricer.com/app/1440385758 .

### 2.6 Builderment — the casual on-ramp comp

Casual, chill factory builder; 4.6★ iOS with 87% positive written reviews; praised for addictive automation, no ads/no pay-to-win pressure, smooth performance. Complaints: small buttons/misclicks, tedious extractor placement/orientation, slow research/progression, game stops when closed (no offline progress), thin endgame, and on Steam: no mass-upgrade (click every building), clumsy belt snapping, $14.99 seen as steep vs free mobile. One telling review: loved it for 10 hours, quit because "systems, belts, factories and deposits are too hard to keep track of on such a small screen." Sources: https://gamebrain.co/game/builderment ; https://play.google.com/store/apps/details?id=com.builderment.builderment&hl=en ; https://steamradar.net/web/games/2414110/builderment .

### 2.7 shapez (PC + mobile) — the simplification proof

Abstract, calm, no enemies, no resource scarcity pressure — and 2M+ copies across the series. Proves factory fun survives radical simplification if the core loop (build → watch it flow → optimise) is intact and polish is high. The mobile port (500k+ installs, free demo → unlock) shows both demand and failure modes: clumsy placement/cancel, two-finger camera conflicts, tiny zoom-out, broken-feeling blueprints, FPS death in large factories, save loss. NeoCube's auto-connect machines (no manual belt spaghetti) is exactly the kind of simplification shapez validates — provided placement/undo/camera feel effortless. Sources: https://www.appbrain.com/app/shapez/com.playdigious.shapez ; https://appsupports.co/6450830779/shapez-factory-game/negative-reviews ; https://gamacharts.com/games/shapez-2 .

### 2.8 Idle factory games — the anti-comp

Idle Miner Tycoon (150M downloads) and Idle Factory Tycoon prove "factory" as a theme sells at massive scale when reduced to tap/upgrade/prestige. But that audience expects ads, timers and numbers-go-up, not spatial factory design; chasing them would destroy NeoCube's identity and put it against Kolibri/Ubisoft-scale live-ops machines. Borrow only two things: (a) offline earnings as a return hook, (b) prestige/reset loops as optional long-term structure (e.g. "deep warp" resets) — never the monetisation. Source: https://www.pocketgamer.biz/idle-miner-tycoon-hits-150-million-downloads/ .

### 2.9 Albion Online — controls & monetisation lessons

Albion runs the full PC sandbox MMO on phones with cross-play. Controls: virtual joystick (snaps to press point) and/or tap-to-move, right-side ability buttons (≤~7), tap-to-target, tap nodes to gather, pinch/interface zoom, performance sliders (particles, shadows, visible characters). Reviewers say controls "work well" for an MMO but UI is small, drag-to-aim misfires, phones run hot after ~45 min, and PC players keep an edge in reaction content. Monetisation: free-to-play, optional Premium (~$17.99/month US) as a progress multiplier (fame/yield boosts, learning points) rather than a content gate; premium currency tradable for in-game silver, so grinders can earn Premium — praised as far less pay-to-win than typical mobile MMOs, though selling currency for silver draws complaints.

**Lessons for NeoCube:** (1) offer both joystick and tap-to-move from day one, with tap-node-to-walk-and-mine; (2) cap right-side buttons at ~4–5 big targets (Build, Bots, Warp, Interact) — factory building needs bigger targets than MMO skills; (3) ship performance settings early (quality tiers, item-count caps) — heat/battery complaints kill sessions; (4) if a subscription ever appears, make it a convenience multiplier earnable in-game, never a content gate — but for a solo-dev single-player game, a one-time unlock fits better than Premium. Sources: https://scoredapps.com/games/albion-online/ ; https://dataview-solutions.co.uk/albion-online-mobile-explained-controls-cross-play-and-performance/ ; https://albiononline.com/changelog/QUEEN%20PATCH%2011 ; https://minireview.io/mmorpg/vendetta-online-3d-space-mmo/games-like .

---

## 3. What players praise and complain about (synthesis)

**Praise (design for these)**
- No ads, no pay-to-win, no forced purchases (Mindustry, Builderment, shapez).
- Satisfying automation flow — watching systems run themselves (all comps).
- A distinctive hook executed well (Cube Warper's hexahedron, Sandship's vessel, shapez's abstraction).
- Polish, smooth performance, small install size, regular updates (Mindustry).
- Guided progression with clear next goals (Cube Warper quest book, shapez levels).
- Chill/no-pressure option alongside depth (shapez, Builderment).

**Complaints (design against these)**
- Touch controls: clumsy placement, accidental builds, camera/build-mode conflicts, small buttons (shapez mobile, Builderment).
- Missing QoL: no mass-upgrade, no copy/paste that works at zoom, no prioritise/pause, tedious repeated setup (Builderment, Cube Warper stone gens).
- Performance collapse and battery/heat as factories grow (shapez mobile, Sandship, Albion).
- Wait timers and gem-skips; progression that feels like a funnel to the store (Sandship).
- No offline progress / game stops when closed (Builderment); save loss (Sandship, shapez mobile).
- Thin or capped endgame: hard limits that stop scaling, nothing to do after the tech tree (Sandship, Builderment).
- Unexplained systems; needing a wiki/Discord to progress (Cube Warper late game).
- Abandoned development (Sandship) — factory players invest dozens of hours; they punish feeling stranded.

---

## 4. Session length & game shape

- Mobile baseline: top-quartile games ~5.2-min average sessions, 5.3–5.7 sessions/day, 22–24 min/day; strategy games average much longer sessions (~37.5 min, Adjust 2025) and lead session growth (+57% in 2025). Factory players are session-length outliers: 10+ hour Builderment honeymoons, 14h median Steam reviewer playtime, 91h Cube Warper completion.
- **Design implication — two nested loops:**
  1. **Warp run (3–10 min):** pick a dimension card → warp in → mine/harvest with Neo + bots → place/adjust machines → instability rises (yield up, risk up) → warp out with loot. Completable in one bus ride; always ends with a reward beat.
  2. **Factory session (20–60+ min):** redesign layouts, unlock tiers (Scrap → Mechanical → Electric → Quantum), chase quest objectives, optimise ratios. For the Factorio-brained evening session.
- **Check-in loop (30–120 sec):** capped offline production (e.g. 2–8h), bot reports, one-tap collect, quest nudge. This is the retention glue mobile needs and Builderment lacks.
- Save anywhere, resume instantly, never punish closing the app. Emergency auto-warp instead of death/game-over; offline = safe, no damage. (Matches earlier NeoCube design direction; comps validate it.)

Sources: https://ataygames.com/mobile-gaming-statistics-2026 ; https://gamedevreports.substack.com/p/adjust-gaming-app-insights-report ; https://blog.playio.co/global-mobile-gamer-behavior .

---

## 5. Pricing & monetisation models

| Model | Comp evidence | Fit for NeoCube |
|---|---|---|
| Premium upfront ($4.99–$9.99) | Stardew $4.99→~$26M mobile; Balatro $9.99→~$22M; Minecraft $6.99 #1 paid Android; Factorio $35 no-sale | Strong fit, but upfront price suppresses installs/discovery for an unknown IP. |
| Free demo → one-time unlock | shapez mobile (free to ~level 7, ~$7 unlock, 500k+ installs) | **Best fit.** Removes install friction, lets the warp hook sell itself, matches audience ethics. Unlock after 2–3 dimensions / first bot tier, priced $4.99–$7.99. |
| Free + cosmetic IAP | Albion vanity; idle-game skins | Viable later (Neo skins, cube themes, bot skins) once there's an audience; never sell power/resources. |
| Free + timers/gems | Sandship — most-hated feature, review poison | **Avoid entirely.** This audience explicitly prefers paying once. |
| Ads (forced/rewarded) | Idle games; Builderment praised for lacking them | Avoid forced; at most optional rewarded in demo version — safer to skip and use "no ads" as a store-page selling point, Mindustry-style. |
| Subscription (Albion Premium) | Works for live MMO with economy | Poor fit for solo single-player; skip. |
| DLC expansions | Factorio Space Age 1M+ at $35; shapez 2 as sequel | Great long-term: dimension packs / new tiers as paid DLC once base game proves out. |

**Recommendation:** Free download → generous demo (tutorial + Rust Flats + Glass Void + first automation) → one-time unlock $5.99 (test $4.99 vs $7.99; regional pricing on). "No ads. No timers. No pay-to-win. Pay once." as explicit store copy — it's what every comp's fans praise and what Sandship's fans beg for. Add Google Play Pass / Apple Arcade consideration later; both suit premium-leaning catalogues.

---

## 6. Differentiation opportunities

1. **"Cube Warper, but a real mobile game."** The premise has 130k modpack downloads and an award nomination, yet requires PC + Minecraft + 160 mods + ~9GB RAM. NeoCube is the only way to play it on a phone in 5-minute runs. Market directly to Cube Warper/Warptorio/FTB audiences (Reddit, Discord, YouTube modpack creators) — they already understand the fantasy.
2. **A character, not a cursor.** Every mobile factory comp is a disembodied god-view. Neo walking the cube, mining by hand early, then commanding bots, gives avatar attachment, Albion-style controls, and a mascot for store art/social — closer to Satisfactory/DSP's embodied factory fantasy, which sells millions on PC.
3. **Bots as the mid-game fantasy.** Modded-Minecraft progression where each tier removes an annoyance (miner/hauler/builder bots) is a proven retention arc (Create/AE2 players love it) that no mobile comp offers. "You mined by hand. Now your bots do." is a trailer-ready beat.
4. **Dimensions as content cards.** Each dimension = new resources + hazard rule + visual identity (like Warptorio planets / Cube Warper dims). Content scales by adding cards, not systems — solo-dev friendly, DLC friendly, and each warp feels like a level, solving factory games' "one big map" session problem.
5. **Touch-first QoL as a feature, not a port.** Auto-connecting machines (no belt spaghetti), mass-upgrade, big targets, undo, blueprint-lite (copy a machine cluster), one-thumb play. Every comp review section begs for this; shipping it is differentiation.
6. **Ethical monetisation as branding.** In a store full of timer-gated factory clones, "pay once, no ads, no timers" is a headline, exactly as Mindustry's reputation shows.

---

## 7. Risks

1. **Niche ceiling.** Realistic outcome band: 100k–1M installs, with 500k+ (shapez mobile) a good result and multi-million (Mindustry/Sandship) exceptional. Revenue math at $5.99 unlock, ~30% store cut, 5–15% demo→unlock conversion: 500k installs → 25k–75k unlocks → ~$105k–$315k gross-to-dev. Plan scope/budget to that band; treat anything above as upside. (Conversion rates are planning assumptions, not comp data — validate in soft launch.)
2. **Complexity cliff.** Modded-Minecraft progression + factory ratios + dimension hazards can crush mobile onboarding (median D1 retention ~14–27% industry-wide). Mitigation: one quest objective at a time, recipes ≤2 ingredients early, first warp in <2 minutes, first automation in <10 minutes, every machine explained at unlock.
3. **Mobile performance/battery.** Shapez mobile and Sandship die exactly when factories get fun. Mitigation: simulate as numbers on a tick, instanced items, hard entity budgets, quality tiers, test on POCO X6 Pro 5G-class hardware (and one tier below) from the first prototype.
4. **Controls risk.** Albion controls are proven for movement/combat, unproven for factory building. Mitigation: hybrid scheme (character movement + god-view build mode toggle), big targets, undo everywhere, playtest placement tasks specifically.
5. **No tower defence = no built-in urgency.** Mindustry/Warptorio get tension from enemies. NeoCube must manufacture tension via instability/hazards/economics — and make sure "calm" doesn't become "boring" (shapez proves calm can work; Builderment shows thin endgame can't).
6. **Discoverability.** Paid UA at ~$1 CPI doesn't pencil out; store search for "factory" returns idle games. Mitigation: community-first launch (modpack/factory subreddits, Discord, itch.io demo, YouTube/TikTok warp clips), Steam page later for the PC factory audience (Builderment's Steam port was weak, but shapez/Factorio show PC is where this genre's money and evangelists live — a PC version is a strategic option, not a launch requirement).
7. **Solo-dev live-ops burden.** Factory players expect updates for years and punish abandonment (Sandship). Mitigation: ship a complete, finite arc (e.g. reach the Edge / final Vector) so the game is satisfying even if updates slow; roadmap dimensions as DLC, not promises.
8. **IP adjacency.** Cube Warper/Warptorio are inspirations, not assets: original name (NeoCube ✓), art, dimension names, and mechanics expression must stay clearly distinct; don't market as "Cube Warper mobile."

---

## 8. Concrete recommendations for NeoCube

**Positioning**
1. Pitch: *"Your factory lives in a cube. Warp it between dimensions, harvest, automate with bots, warp out before instability tears it apart. A real factory game built for phones — no ads, no timers, pay once."*
2. Store keywords/ASO: factory, automation, cube, warp, dimension, bots, idle (secondary), tycoon (avoid leading with it — wrong audience expectations).

**Design (market-driven)**
3. First 10 minutes: mine by hand in <60s, place first machine <3 min, first warp <5 min, first automation loop <10 min. One quest at a time, always visible.
4. Warp run = 3–10 min core session; dimension cards show resources/hazard/safe-duration before committing; instability raises yield and risk; emergency auto-warp, never hard death.
5. Bots unlock mid-game in visible tiers (miner → hauler → builder), each removing a named annoyance; bot count is the prestige flex.
6. QoL checklist from comp complaints: mass-upgrade, undo, copy-cluster, prioritise/pause per machine, auto-connect logistics, big touch targets, both joystick + tap-to-move, build-mode camera, offline production (capped, safe), cloud save + local save robustness.
7. Content scope for 1.0: 6–8 dimensions, 4 progression tiers, finite finale (final Vector / Edge of the Universe), endless warp mode after. Dimensions are the DLC unit.
8. Performance budget as a design constraint: instanced items, tick simulation, entity caps, quality tiers, <150MB install target (Mindustry ~75MB sets expectations), 60fps on POCO X6 Pro 5G, playable 30fps one tier below.

**Monetisation**
9. Free demo (2 dimensions + first bot) → $5.99 one-time unlock, regional pricing, no ads/timers/premium currency. Cosmetics + dimension DLC later only if audience exists.

**Go-to-market**
10. Community-first: devlogs/clips aimed at r/factorio, r/feedthebeast, r/incremental_games, Cube Warper/Warptorio Discords, factory YouTubers/streamers (shapez was saved by streamers). Itch.io/Android open beta for feedback; soft-launch to measure demo→unlock conversion and D1/D7 retention before full release.
11. Keep a PC/Steam port as a Phase-2 option — that's where the genre's paying audience concentrates; design controls/UI so a port isn't a rewrite.
12. Metrics to validate in beta: tutorial completion, time-to-first-warp, D1/D7 retention (beat 25%/8% to be healthy for the niche), demo→unlock conversion (target ≥8%), session length distribution (healthy = bimodal 5-min + 30-min), crash-free rate, battery drain per 30 min.

---

## 9. Open questions

1. **Price point:** $4.99 (Stardew tier, volume) vs $7.99 (shapez-unlock tier, margin)? Needs soft-launch A/B or beta willingness-to-pay survey.
2. **Demo boundary:** time-based, dimension-based, or tier-based unlock gate? (Dimension/tier gate recommended; validate conversion.)
3. **Art style lock:** voxel vs low-poly vs chibi — which reads best in store thumbnails at phone size, and which can a solo dev produce at content scale with free assets only? (Thumbnail test with concept art recommended.)
4. **PC port timing:** simultaneous, fast-follow, or mobile-only? Affects UI/control architecture decisions now.
5. **Co-op/multiplayer:** Satisfactory/Mindustry/Albion all benefit from it, but it's a huge solo-dev cost. Async features (shared blueprints, leaderboards, visiting cubes) as a cheaper substitute?
6. **Endgame shape:** finite finale + endless mode vs prestige/"deep warp" resets (idle-genre borrowing) vs seasonal dimension drops?
7. **Localisation priority:** factory audiences are strong in DE/CN/RU/JP; which languages at launch given solo scope?
8. **Cube Warper community approach:** how to engage that audience respectfully as inspiration without implying affiliation?

---

## Sources

- Cube Warper: https://www.curseforge.com/minecraft/modpacks/cube-warper · https://modscraper.app/minecraft/mods/78164 · https://www.curseforge.com/community-picks/minecraft/moty2026-finalists-spotlight · https://moddex.gg/modpack/cube-warper · https://moddex.gg/modpack/cube-warper/reviews/5024 · https://moddex.gg/modpack/cube-warper/reviews/5115 · https://freaksmc.com/modpacks/cube-warper
- Warptorio2: https://mods.factorio.com/mod/warptorio2/dependencies?direction=in&sort=type&filter=all
- Factorio: https://gamacharts.com/blog/factorio-success-story · https://gamacharts.com/games/factorio · https://levvvel.com/statistics/factorio/ · https://iga.outright.io/games/factorio/
- Satisfactory / Dyson Sphere Program / shapez: https://plarium.com/en/blog/best-games-like-factorio/ · https://www.cosmicstarships.com/game-reviews/dyson-sphere-program-review/ · https://gamacharts.com/games/shapez-2 · https://www.gamingonlinux.com/2024/09/shapez-2-is-a-huge-success-selling-over-270000-in-the-first-month-future-plans-detailed/comment_id=269881 · https://www.gamesradar.com/games/simulation/steam-blocked-this-factorio-homages-early-access-release-5-times-so-its-developer-threw-caution-to-the-wind-with-a-full-release-instead-and-now-hes-sold-2-million-copies/
- Mindustry: https://play.google.com/store/apps/details?id=io.anuke.mindustry · https://www.appbrain.com/app/mindustry/io.anuke.mindustry · https://storetally.com/android/io.anuke.mindustry · https://playdb.com/games/mindustry/
- Sandship: https://www.appbrain.com/app/sandship:-crafting-factory/com.rockbite.sandship · https://gameloi.com/en/sandship-crafting-factory/ · https://apppricer.com/app/1440385758 · https://appshunter.io/ios/app/sandship-crafting-factory/id1440385758/reviews?sort=2
- Builderment: https://play.google.com/store/apps/details?id=com.builderment.builderment&hl=en · https://gamebrain.co/game/builderment · https://appshunter.io/ios/compare-apps/1558592038-6450830779/builderment-vs-shapez-factory-game · https://steam.reviews/games/2414110 · https://steamradar.net/web/games/2414110/builderment
- shapez mobile: https://play.google.com/store/apps/details?id=com.playdigious.shapez · https://www.appbrain.com/app/shapez/com.playdigious.shapez · https://appsupports.co/6450830779/shapez-factory-game/negative-reviews
- Idle factory: https://www.pocketgamer.biz/idle-miner-tycoon-hits-150-million-downloads/ · https://app2top.com/industry/kolibri-games-mobile-projects-have-reached-100-million-downloads-144061.html
- Albion Online: https://scoredapps.com/games/albion-online/ · https://dataview-solutions.co.uk/albion-online-mobile-explained-controls-cross-play-and-performance/ · https://albiononline.com/changelog/QUEEN%20PATCH%2011 · https://minireview.io/mmorpg/vendetta-online-3d-space-mmo/games-like
- Mobile market / premium: https://ataygames.com/mobile-gaming-statistics-2026 · https://gamedevreports.substack.com/p/adjust-gaming-app-insights-report · https://moonetix.com/academy/monetization/mobile-game-monetization-statistics · https://blog.playio.co/global-mobile-gamer-behavior · https://mobilegamer.biz/the-indie-games-quietly-making-millions-on-mobile/ · https://gamacharts.com/blog/how-many-indie-hits-reach-consoles-and-mobile · https://getappniche.com/top-paid-apps

*Note on figures: install counts, ratings and revenue figures are third-party estimates (AppBrain, AppMagic via press, GamaCharts, Sensor Tower/Newzoo via press) checked December 2026; treat as directional, not audited.*
