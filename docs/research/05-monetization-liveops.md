# NeoCube Research 05 — Monetisation, LiveOps & Release

> **⚠️ SUPERSEDED (25 Dec 2026):** Neonyne decided NeoCube is **completely free — no ads, no IAP, no paid unlock/Warp Permit, no cosmetics sales.** All paid-model recommendations in this report (hybrid F2P, Pro Permit, rewarded ads, expansion packs, payout-eligibility work) are therefore superseded; see `00-master-plan.md` §2.1. The Google Play process research (developer fee, closed-test gate, API target, data safety), ASO, analytics/crash, community and cadence sections remain applicable. Payout eligibility is moot for revenue since there is none.

**Date:** 25 December 2026 (sources checked this date; several cite vendor pages read Nov–Dec 2026)
**Scope:** 3D mobile factory game, Unity, Android first, solo/small team, free assets only. Dimension-warping cube factory, bots, offline production.

---

## Executive summary

1. **Recommended model: free-to-play hybrid, "premium-feeling"** — free download, no forced ads, no energy timers, no pay-to-win. Revenue from (a) one flagship one-time "Pro Permit"-style unlock (~$7.99–9.99), (b) optional rewarded ads only, (c) cosmetic packs, (d) paid dimension/expansion packs later. This matches what factory/idle players demonstrably accept (Egg, Inc., Melvor Idle, Shapez) and avoids the review-bombing that aggressive idle monetisation earns.
2. **Pure premium is viable but risky on Android** for an unknown solo dev: the genre's mobile price anchors are low (Mindustry free on Android / $1.99 iOS; Shapez $6.99 full unlock; Melvor $9.99). A paid-upfront listing suppresses installs and therefore the word-of-mouth a niche game depends on. Free entry + one honest unlock gets both reach and revenue.
3. **The hard gate is not money, it's Google Play process:** one-time $25 developer fee, then — for personal accounts created after 13 Nov 2023 — a closed test with **≥12 testers opted in continuously for 14 days** before production access. Plan the tester recruitment *before* the game is finished; it is on the critical path.
4. **Everything else can be $0:** GameAnalytics (free, no MAU cap) + Firebase Crashlytics (free) covers analytics/crashes; AdMob/LevelPlay mediation is free (revenue share); Unity IAP is a free package; Discord/Reddit/itch.io community is free. Total unavoidable cash to launch: **$25**.
5. **Verify payout eligibility early.** Store merchant/payout support depends on the developer's country of residence and bank. As of Nov 2026 reporting, Syria (user's timezone is Asia/Damascus — residence unconfirmed) is **not** on Google Play's developer/merchant registration list, so if Neonyne is Syria-based this must be resolved before building monetisation around Play Billing. See Risks.

---

## 1. Model comparison for niche factory/idle

| Model | Pros | Cons | Genre evidence |
|---|---|---|---|
| **Premium (pay upfront)** | Simple, no ad SDKs, no economy balancing for monetisation, players love it | Tiny install funnel on Android; no viral loop; refunds/reviews punish bugs hard; ASO conversion low without brand | Melvor Idle $9.99 one-time, no MTX, expansions $4.99 each — works, but it had a web audience first. Mindustry: free Android, $1.99 iOS, $9.99 Steam. Factorio $35 is PC-only, not a mobile anchor. |
| **F2P aggressive (forced ads, timers, currency packs)** | Highest ARPDAU ceiling | Factory players are the *most* hostile audience to this; kills ratings, community goodwill, Reddit reception | Builderment (gems $2.99–79.99, ads), Idle Miner Tycoon (pop-ups) — profitable but reviewed as ad-heavy; not the reputation NeoCube wants. |
| **Hybrid "fair F2P" (recommended)** | Free entry = reach; one-time unlock = premium-feeling revenue; rewarded ads optional; cosmetics/expansions scale later | More systems to build (IAP, ads, restore purchases); must resist creep | Egg, Inc.: optional reward videos + $9.99 Pro Permit (doubles offline earnings, raises silo cap) + later subscription. Shapez mobile: free to level 7, $6.99 full unlock, no ads. Antimatter Dimensions/Realm Grinder: free, mostly-optional ads, beloved. |

Prices checked Nov–Dec 2026 snapshots; they vary by region and change. Sources: incremental idle monetisation survey (Nov 2026 store data) http://incrementalgames.org/guides/idle-game-monetization-examples ; factory-on-mobile comparison (checked 22 Dec 2026) https://director.games/games-like-factorio-iphone/ ; Mindustry pricing (Dec 2026) https://shortlisted.tools/products/mindustry

### What comparable games charge (snapshot, Dec 2026)

- **Mindustry** — Free (Android/itch/F-Droid), $1.99 iOS, $9.99 Steam; no ads/IAP anywhere.
- **Shapez (mobile)** — Free demo levels, **$6.99** one-time full unlock.
- **Melvor Idle** — Free demo, **$9.99** full unlock, expansions **$4.99** each, no ads/MTX.
- **Egg, Inc.** — Free; optional rewarded ads; **$9.99 Pro Permit**; golden-egg packs $4.99–19.99; ULTRA subscription $3.99/$7.99/mo (added 2023).
- **Builderment / Sandship** — Free; gem/pack IAP $1.99–79.99; ads (Builderment).
- **Cookie Clicker mobile** — Free with banner, ~$5.49 ad-less; Steam $4.99.
- **Realm Grinder / Antimatter Dimensions** — Free, optional ads, IAP present but not required.

**Takeaway:** the accepted price band for "the one purchase" in this genre is **$5–10**. Above $10 needs a proven brand; below $5 leaves money on the table with the core fans who *want* to pay.

---

## 2. Recommended model in detail

### Core principle: sell convenience, cosmetics and content — never power, never time-gates

Factory players optimise systems for fun. Selling them "skip the game" (currency packs, instant-complete) or blocking them (energy, forced ads) attacks the core pleasure. Selling them *more game* and *less friction* works.

### Revenue stack (in launch order)

1. **"Warp Permit" one-time unlock — $7.99 launch (test $9.99 later)**
   - Removes all ads permanently (rewarded ads become free boosts, Egg, Inc.-style: the doubler gives the boost without a video).
   - Doubles offline production cap (e.g. 4h → 12h) — convenience, not power, since offline is capped anyway.
   - Extra save/blueprint slots, extra bot command queue slots.
   - Supporter badge / golden cube skin.
   - This is the flagship SKU. One purchase, forever, clearly described. It converts the genre's "I'd rather just pay" crowd.
2. **Optional rewarded ads only** (free players)
   - Placements: ×2 offline earnings on return; ×2 production for 15 min ("Overclock"); instant warp-cooldown skip; bonus crate after a dimension run.
   - Rules: always player-initiated, clearly labelled with reward, capped frequency, never during active building, **no interstitials, no banners, no app-open ads**. Ever. Put "no forced ads" in the store listing — it's a selling point in this genre.
   - Mediation: AdMob (free, 68% publisher share, $100 payout minimum) or Unity LevelPlay (free, revenue share, net-60, $100 minimum; note AdMob demand can't bid inside LevelPlay). For a Unity game either works; AdMob is the simpler default with Google demand. Sources checked Dec 2026: https://www.cysoro.com/blog/inmobi-alternatives/ , https://goodlisticle.com/blog/ad-mediation-platform
3. **Cosmetics** (post-launch, cheap to make, zero balance risk)
   - Cube skins / dimension visual themes (neon, clay, voxel variants already explored in concept art), bot skins, Neo outfits, warp-trail effects, factory floor decals.
   - $1.99–4.99 each or themed bundles $6.99. Cosmetics fit a game where players stare at their factory for hours and screenshot it.
4. **Expansion packs** (the long-term money, Melvor model)
   - New dimension sets with new resources/machines/bots: $4.99 each. This is how a niche game earns for years without live-service pressure.
   - Free base game must remain complete and satisfying; expansions add *breadth*, not the "real ending".
5. **Optional supporter subscription — only if the game proves retention** ($2.99–3.99/mo: cosmetics drip, cloud save, beta access). Do **not** launch with a subscription; Egg, Inc. added ULTRA years in. Subscriptions before trust = backlash.

### Explicitly avoid

- Premium currency with confusing exchange rates; gacha/loot boxes (also regulatory risk); energy/stamina; pay-to-skip research timers that were made long on purpose; "starter packs" with fake discounts; limited-time FOMO offers; ads in the first session before the player has warped once.
- Selling resources directly. The moment plates/circuits have a dollar price, every balance decision looks rigged.

### Pricing mechanics

- Use Google Play price tiers with localised pricing; enable regional pricing adjustments for lower-income markets (genre audience is global, incl. Brazil/Indonesia/Philippines).
- Launch the Permit at $7.99 with a "launch supporter" framing; A/B test $9.99 after D30 data. (Play allows price changes; existing owners keep it.)
- Google's cut: enrol in the 15% service-fee tier (first $1M/year; 30% above). Note the 2026 fee-model change: US/UK/EEA/Australia/Japan moved to 10% + 5% billing fee on first $1M (from 30 Jun / 30 Sep 2026), other markets remain 15%/30% until extended. Either way, model revenue at **~85% net** of sticker. Sources (Dec 2026): https://appsorcerer.com/blog/cost-to-publish-app-on-google-play , https://www.prolaps.co/insights/cost-to-publish-game-google-play

---

## 3. Google Play requirements (verified Dec 2026)

- **Developer account:** one-time **$25** registration, no annual fee, unlimited apps. Identity verification required; new personal accounts must also verify access to a real Android device via the Play Console mobile app (non-rooted, Android 10+).
- **Closed testing gate:** personal accounts created **after 13 Nov 2023** must run a closed test with **≥12 testers opted in continuously for ≥14 days** before applying for production access (lowered from 20 testers on 11 Dec 2024). Production and pre-registration stay disabled until then. Testers who opt out break their streak; recruit 18–25 to be safe. Production-access review typically ≤7 days after applying. Official: https://support.google.com/googleplay/android-developer/answer/14151465?hl=en (accessed 25 Dec 2026)
- **Target API:** since **31 Aug 2026**, new apps and updates must target **Android 16 (API 36)**. Build the Unity project targeting API 36 from the start; expect the floor to rise every August. Official: https://support.google.com/googleplay/android-developer/answer/11926878?hl=en-GB
- **App bundle:** ship an **.aab** (Android App Bundle), 64-bit (ARM64) — Unity default. Note the 16 KB page-size requirement for native code (updates without it blocked from 1 Feb 2027 per Dec 2026 reporting) — keep Unity version current.
- **Data safety form + privacy policy:** required for every app on closed/open/production tracks, even if it collects nothing; must declare data collected by SDKs (analytics, ads, crash reporting). Privacy policy URL required. If accounts exist, an account-deletion flow (in-app + web) is required — another reason to launch account-free with local saves.
- **Content rating** questionnaire, target-audience declaration (declare not directed at children to avoid Families policy constraints, unless designed for kids), ads declaration, IAP declaration.
- **Testing tracks:** internal (instant, up to 100 testers, no review) → closed (the 12×14 gate; also usable for ongoing beta) → open (after production access) → production with staged rollout (e.g. 10% → 50% → 100%).
- **Developer verification** for sideloaded installs is rolling out (began 30 Sep 2026 in Brazil/Indonesia/Singapore/Thailand; worldwide planned 2027) — relevant if distributing APKs directly long-term; Play distribution is unaffected.

### Release checklist

**Before closed test**
- [ ] Play Console account created ($25), identity + device verification done
- [ ] Confirm merchant/payout eligibility for developer's country + bank (see Risks) — do this *first*
- [ ] Enrol in 15% service-fee tier / account group
- [ ] Package name locked (e.g. com.neocube.game) — cannot change later
- [ ] Target API 36, ARM64, .aab, Play App Signing enabled
- [ ] Privacy policy hosted (free: GitHub Pages / itch.io page), data-safety form drafted to match actual SDKs
- [ ] Store listing draft: title ≤30 chars, short description ≤80, full ≤4,000, icon 512×512, feature graphic 1024×500, ≥4 screenshots ≥1080px
- [ ] Content rating + target audience + ads/IAP declarations

**Closed test (≥14 days, ≥12 testers — recruit 20+)**
- [ ] Recruit from Discord/Reddit/friends *before* build is ready; brief testers to stay opted in the full 14 days
- [ ] Ship weekly builds to the closed track; fix crashes; collect FTUE feedback
- [ ] Analytics + crash reporting live from the first closed build (you need the data habit early)
- [ ] Apply for production access with honest answers on what testing changed

**Launch**
- [ ] Staged rollout 10% → monitor crash-free rate (target ≥99%), ANRs, ratings → 50% → 100%
- [ ] Reply to every review in week one; hotfix budget reserved
- [ ] Launch posts ready (r/incremental_games, Discord, itch.io devlog) — see Community
- [ ] IAP products created, priced, tested with licence testers; restore-purchases flow works
- [ ] Rewarded ads tested in production mode; frequency caps verified; Permit removes them

**Post-launch**
- [ ] Update cadence running (below); ASO experiments monthly; rating prompt only after a positive moment (first successful warp / bot unlock), never on first launch

---

## 4. ASO basics (free, high leverage for niche)

Google Play has **no hidden keyword field** — title (30 chars), short description (80) and full description (4,000) carry search. Icon/screenshots/video drive conversion. Limits checked Nov 2026: https://www.muhammadhuzaifa.com/blog/aso-basics-google-play-android-app

- **Title:** Brand + genre keyword, e.g. `NeoCube: Idle Factory` (21 chars) or `NeoCube – Factory Warp Idle`. One main keyword ("idle factory" / "factory builder"), no stuffing.
- **Short description (80):** the hook + keyword: "Warp your cube factory between dimensions. Build, automate, go idle." Include "offline" — idle players search it.
- **Full description:** first 3 lines sell the fantasy; then feature bullets with natural keywords (automation, bots, offline production, dimension, conveyor, incremental); explicitly state "No forced ads. No energy timers. Play offline." — genre players read for exactly this.
- **Icon:** one bold object (glowing cyan warp cube), readable at thumbnail size, no text. The cube-backpack/cube logo direction from concept art is ideal.
- **Screenshots:** 6–8 portrait, first two must show the cube factory mid-warp and bots working, each with a ≤6-word caption ("Warp. Harvest. Automate."). Show real gameplay; misleading shots = bad reviews + policy risk.
- **Preview video:** 20–30s, gameplay in first 3 seconds, muted-friendly captions. Free to make from screen capture.
- **Localise the listing** (not necessarily the game) into Spanish, Portuguese, German, Russian, Japanese, Korean over time — cheap reach. Machine-translate then sanity-check.
- **Store listing experiments** (built into Play Console, free): A/B test icon and first screenshot monthly, one change at a time.
- Ratings matter for ranking: crash-free ≥99%, fast replies to reviews, in-app prompt after delight moments only.

---

## 5. Analytics & crash reporting (free tiers, Dec 2026)

| Tool | Free tier | Fit for NeoCube |
|---|---|---|
| **GameAnalytics** | Free, **no MAU cap**; funnels, retention, progression/economy events, A/B tests, remote config. Pro $49/mo optional. | **Primary recommendation.** Built for games; resource-flow events map perfectly to factory economy tuning. |
| **Firebase Crashlytics + Analytics** | Analytics/Crashlytics/Remote Config/A-B testing free for mobile; other Firebase services usage-billed. | **Crash reporting + backup analytics.** Mature native crash symbolication for Unity IL2CPP. |
| **Unity Analytics (UGS)** | Free to **50,000 MAU**, then ~$0.0036/MAU. | Fine if already in Unity Gaming Services; cap makes it second choice vs GameAnalytics. |
| Play Console vitals | Free, built in. | ANR/crash vitals, device breakdown — check weekly regardless. |

Sources checked 20–23 Dec 2026: https://www.glitchless.gg/best-game-analytics-tools-indie-developers.html , https://manalens.dev/blog/best-game-analytics-tools-indie-developers

**Events to instrument from day one** (keep it lean, ~20 events): session start/end, FTUE step completion, first warp, dimension entered, machine placed (type), bot unlocked, offline earnings claimed (amount, hours), rewarded ad shown/completed (placement), Permit purchase funnel (view → buy), prestige/reset, crash-free rate. Retention D1/D7/D30 and tutorial completion are the launch gates. **Privacy:** declare all of it in data safety; offer an analytics opt-out in settings (genre goodwill + GDPR hygiene); no advertising ID collection unless ads need it, and declare it if so.

---

## 6. Soft launch strategy (solo-dev version)

Classic soft launch (Philippines for cheap retention data → Canada/Australia for US-like monetisation, 6–12 weeks, $5k–40k paid installs) is built for funded F2P. NeoCube's version is **community soft launch, $0**:

1. **Closed test = soft launch phase 1.** The mandatory 12×14 test doubles as retention/crash validation with friendly users. Extend to 4–6 weeks with 30–100 community testers if possible.
2. **Open beta / early access listing** after production access: release to a limited country set first (e.g. Philippines, Canada, Australia, NZ) for 2–4 weeks *if* metrics look shaky; otherwise go global but staged-rollout. For a niche game with no paid UA, burning "Tier-1 launch" matters far less than for F2P — word of mouth is the channel, and it doesn't respect geo-fences anyway.
3. **Gates before global push** (adapted genre benchmarks; sources: https://www.gametactics.io/blog/how-to-soft-launch-a-mobile-game , https://spark.mwm.ai/glossary/soft-launch):
   - Crash-free sessions ≥99%
   - Tutorial/first-warp completion ≥75–80%
   - D1 retention ≥30% (35%+ good for mid-core/idle), D7 ≥10–12%
   - First-session length and "placed ≥5 machines" rate healthy
   - Permit conversion among D7-retained players ≥3–5% (niche fans convert higher than casual)
   - If D1 <25%, fix onboarding before spending any launch attention.
4. **No paid UA at launch.** CPI for mid-core in Canada/Australia runs $3–10; at a $7.99 one-time unlock, paid acquisition cannot pay back. All growth is organic: ASO, Reddit, Discord, itch.io, YouTube/TikTok devlogs, incremental-game directories (galaxy.click is browser-focused; IncrementalDB/directories list mobile too).
5. Keep a **web/itch.io demo** in mind as a funnel: incremental players discover games by playing them in-browser; a stripped WebGL demo linking to Play could be the single best free channel. (Check Unity WebGL performance separately — optional, post-launch.)

---

## 7. Community building (free)

- **r/incremental_games** (~194k members, Nov 2026) is the genre's centre; a good launch post is the biggest free burst available. Rules limit self-promotion (playable content required; ~30-day gaps between promo posts; Feedback Friday for WIP). Participate before launching; stay in comments; ship fixes same-day. Also r/incremental_gamedev (~6k) for design feedback, r/AndroidGaming, r/playmygame. Source: http://incrementalgames.org/guides/incremental-game-communities ; https://top100idle.com/news/where-to-promote-your-idle-game-free
- **Discord:** own server from closed-test stage (testers live there; channels: announcements, feedback, bugs, factory-showcase, suggestions). Join the r/incremental_games Discord (~11.4k) as a participant first. Free moderation bots suffice.
- **itch.io page** as permanent home: devlogs, demo/APK builds, changelog that Reddit/Discord posts link to. Free, choose-your-revenue-share if ever selling there.
- **Devlog cadence:** short GIF/video posts (warp effect, bot swarm, new dimension) on Reddit/X/TikTok/YouTube Shorts — factory games are inherently satisfying to watch. 1–2 posts/week during development, batched.
- **Closed-test recruitment is community building:** the 12+ testers become founding members, reviewers, and the first Permit buyers. Treat them that way (credits screen, founder cosmetic).
- **Update notes as content:** every update gets a readable changelog in-game, on itch, and in Discord. Idle players return for updates; clear notes are retention.

### Update cadence (sustainable for solo/small team)

- **Hotfixes:** as needed, within 24–72h for crashes/save bugs. Save-corruption fixes outrank everything.
- **Balance/QoL patches:** every 2–4 weeks (small, safe, changelogged). Use remote config (GameAnalytics/Firebase, free) for economy tuning without store review delays.
- **Content updates:** every 6–10 weeks (new dimension, machine tier, bot type, cosmetic set). Alternate free content with expansion packs once monetisation is proven.
- **Seasonal/event:** light-touch only (dimension variant, cosmetic) — no FOMO battle passes; this audience punishes them.
- **Roadmap transparency:** public roadmap in Discord/itch; "we can improve later" works when players see the list move.

---

## 8. Costs (free-tier focus)

| Item | Cost | Notes |
|---|---|---|
| Google Play developer account | **$25 once** | Only unavoidable cash cost |
| Unity Personal | $0 | Under revenue threshold; re-verify terms as revenue grows |
| Assets | $0 | Free-only rule already set |
| Analytics (GameAnalytics) | $0 | No MAU cap on free plan |
| Crash reporting (Firebase Crashlytics) | $0 | Free for mobile |
| Remote config / A/B tests | $0 | GameAnalytics or Firebase free tiers |
| Ad mediation (AdMob / LevelPlay) | $0 | Revenue share; $100 payout minimum |
| IAP (Unity IAP package + Play Billing) | $0 | Google service fee ~15% of sales (10%+5% in new-model regions) |
| Privacy policy hosting | $0 | GitHub Pages / itch.io |
| Community (Discord, Reddit, itch.io) | $0 | Time, not money |
| ASO experiments | $0 | Built into Play Console |
| Optional later: Apple Developer Program | $99/year | Only if/when iOS port happens |
| Optional later: GameAnalytics Pro | $49/mo | Only if hourly data/perf monitoring needed — skip |
| **Total to launch** | **$25** | Plus time: closed test adds ≥14 days + review |

Revenue sanity check: 10,000 installs × 4% Permit conversion × $7.99 × ~85% net ≈ **$2,700**, plus rewarded-ad revenue from free players. 100,000 installs at same rates ≈ $27k. Niche games live or die on install volume from community/ASO, not on squeezing ARPU — another argument for fair monetisation that maximises ratings and sharing.

---

## 9. Risks

1. **Payout/merchant eligibility by country (check first).** As of 15–27 Nov 2026 reporting, Syria is not on Google Play's developer/merchant registration list nor its paid-app list, despite 2025–26 sanctions changes; platforms run their own eligibility lists. If Neonyne is resident in Syria, Play Billing revenue may be impossible until this changes, and workarounds (foreign entity, third-party publisher) carry legal/tax complexity that needs proper advice. If resident elsewhere, verify that country + bank before paying the $25. Sources: https://www.innoveev.com/guides/publish-app-store-google-play-syria , https://getpaidatlas.com/country/syria (checked Nov–Dec 2026)
2. **Closed-test bottleneck.** Recruiting 12 testers who stay opted in 14 continuous days is the most common launch delay for new personal accounts. Mitigate: recruit 20–25 early, from community, with clear briefing.
3. **Monetisation backlash.** One forced interstitial or a paywalled core system can permanently cap the rating in this genre. Mitigate: the fair-F2P rules above, stated publicly in the listing.
4. **Discovery.** No paid UA budget + niche genre = slow organic growth. Mitigate: ASO, Reddit launch, devlogs, directories, possible WebGL demo funnel, expansion-driven re-engagement.
5. **Platform policy drift.** Target API rises yearly (API 36 since Aug 2026); data-safety, ads, and developer-verification rules keep tightening. Mitigate: current Unity version, minimal SDKs, declare everything, calendar the August API deadline.
6. **SDK/data-safety mismatch.** Ads + analytics SDKs collect data; an inaccurate form can block updates or remove the app. Mitigate: inventory every SDK's data, match form + privacy policy, re-check on every SDK change.
7. **Save integrity & offline exploits.** Offline production invites clock manipulation; over-policing angers honest players. Mitigate: cap offline gains (already planned), sanity-check timestamps, never punish — just cap.
8. **Scope/liveops burnout.** Solo dev + live game = endless treadmill risk. Mitigate: expansion model over live-service events; sustainable cadence above; remote-config tuning instead of constant builds.
9. **Refund/chargeback & support load.** One-time unlocks get refund requests; answer reviews/support quickly and politely — it's also ASO.
10. **Price anchoring.** Mindustry is free on Android; some players will compare. Mitigate: free entry matches the anchor; the Permit must feel like Melvor/Egg, Inc. value, clearly itemised.

---

## Bottom line

Launch NeoCube **free, fair, and honest**: no forced ads, one $7.99 "Warp Permit", optional rewarded ads, cosmetics and $4.99 dimension expansions later. Spend the only required $25 on the Play account, start recruiting closed-test testers now, instrument with GameAnalytics + Crashlytics for free, and let r/incremental_games + Discord + ASO do the marketing. Verify payout eligibility for the developer's country before anything else.
