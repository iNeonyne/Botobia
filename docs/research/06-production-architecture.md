# NeoCube — Production & Software Architecture (Track 6 of 6)

*Unity 6000.3, Android first, solo dev with AI assistance. Researched 25 Dec 2026. No GitHub push (user said wait), no purchases.*

## Executive summary

1. **One architectural decision carries the whole game:** a plain-C# simulation core (`NeoCube.Core`, no Unity references) driven by a fixed tick, with ScriptableObject definitions converted into plain data at startup, and MonoBehaviours only for presentation/input/UI. This single separation buys fast Edit-Mode tests, reliable saves, offline production, deterministic debugging, and freedom to redo the 3D presentation without touching factory rules.
2. **Save = one versioned JSON envelope per slot** in `Application.persistentDataPath`, written atomically (`.tmp` + fsync + `File.Replace` with `.bak` fallback), SHA-256 checksum, chained schema migrators, golden-fixture tests per version. PlayerPrefs for settings only.
3. **Offline production = coarse-step replay of the same pure sim**, aggregated (not per-bot pathing), capped (start 2h, upgradeable via research), hazards frozen — offline can only help or idle, never hurt. Cheap clock-cheat defence: clamp negative elapsed, cap positive, high-water mark.
4. **Free CI reality check:** do **not** plan on GitHub-hosted Unity builds with a new Unity Personal licence — Personal is named-user online sign-in only; manual/offline activation is Enterprise/Industry only, so GameCI containers generally cannot activate. Free stack instead: **local headless batchmode builds (primary) + Unity Build Automation free tier for clean-checkout verification (manual/tag only) + optional self-hosted GitHub runner later.** GitHub-hosted Actions still fine for non-Unity checks.
5. **Version control:** Visible Meta Files + Force Text, GitHub's Unity `.gitignore` before first `git add`, selective Git LFS (large binaries only, never YAML), UnityYAMLMerge registered locally. Commit `Assets/` + `.meta`, `Packages/`, `ProjectSettings/`; never `Library/`, builds, or keystores.
6. **MVP discipline:** 1 cube, 2 dimensions, 3 resources, 1 production chain, manual harvest → simple bots, one power constraint, save + capped offline, playable on the POCO X6 Pro at target FPS. Everything else (multiplayer, fluids, trains, combat/tower defence, modding, iOS, big tech tree) explicitly deferred. Biggest schedule risks are not code: Play closed-test calendar gate (12 testers × 14 days for new personal accounts), package-name/keystore permanence, save migration, and factory content scope.

---

## 1. Architecture proposal

### 1.1 Project structure and assemblies

Keep it small, but enforce the one boundary that matters: **simulation rules must not depend on Unity scene objects.**

```text
Assets/
  _NeoCube/
    Art/  Audio/
    Data/            Items/ Machines/ Recipes/ Dimensions/ Upgrades/
    Prefabs/         Machines/ Bots/ UI/ VFX/
    Scenes/          Boot.unity  Game.unity
    Settings/
    Scripts/
      Core/          NeoCube.Core.asmdef      (plain C# sim, state, save models, RNG)
      Game/          NeoCube.Game.asmdef      (MonoBehaviours, SO definitions, UI, input)
      Editor/        NeoCube.Editor.asmdef    (validators, debug windows; Editor only)
    Tests/
      EditMode/      NeoCube.Tests.EditMode.asmdef
      PlayMode/      NeoCube.Tests.PlayMode.asmdef
  ThirdParty/        (free Asset Store systems: joystick, inventory, etc.)
Packages/  ProjectSettings/
```

| Assembly | Contents | References |
|---|---|---|
| `NeoCube.Core` | Simulation, runtime state, plain-data definitions, save DTOs, seeded RNG | None; ideally `noEngineReferences: true` |
| `NeoCube.Game` | MonoBehaviours, ScriptableObjects, rendering, input, UI | Core |
| `NeoCube.Editor` | Data validators, import tools, debug windows | Core, Game (Editor platform only) |
| Tests (Edit/Play) | See §1.5 | Core (+ Game where needed) |

Assembly definitions compile modules separately and enforce explicit dependencies; the **No Engine References** option prevents an assembly referencing `UnityEngine`/`UnityEditor`, which is exactly what a pure sim core wants ([Unity asmdef docs](https://docs.unity.cn/2021.2/Documentation/Manual/ScriptCompilationAssemblyDefinitionFiles.html), [AssemblyDefinitionImporter](https://docs.unity.cn/2019.3/Documentation/Manual/class-AssemblyDefinitionImporter.html)). Do not create an assembly per machine type; split further only if compile times demand it.

**ScriptableObject boundary:** SOs live in `NeoCube.Game` (they depend on Unity). At bootstrap they are converted into plain Core definitions:

```text
ItemDefinitionAsset : ScriptableObject  →  ItemDef : plain C# in NeoCube.Core
```

Designer-friendly assets, uncontaminated simulation and tests.

### 1.2 Simulation tick decoupled from rendering

- One `SimulationDriver : MonoBehaviour` bridges Unity frames and the Core sim.
- **Sim rate: 10 ticks/second** (100 ms tick). Production, bot decisions, logistics, power, dimension effects advance only on ticks. Rendering/camera/UI run every frame; bot and item visuals interpolate between previous/current sim positions.
- Classic accumulator: bank frame time, run 0..N fixed steps, leftover fraction = interpolation alpha; cap frame time / steps per frame to avoid the spiral of death ([game-loop pattern](https://engineering-atlas.hogivano.dev/l/lld/game-loop/)).

```csharp
accumulator += Mathf.Min(Time.unscaledDeltaTime, maxFrameTime) * speedMultiplier;
int steps = 0;
while (accumulator >= TickDuration && steps < maxStepsPerFrame) {
    simulation.Tick();               // one call == exactly one tick, no deltaTime
    accumulator -= TickDuration;
    steps++;
}
float alpha = accumulator / TickDuration;
presentation.Render(simulation, alpha);   // presentation reads state, never mutates it
```

Rules:

- Durations stored as **integer ticks** (`CraftTicks = 35`), item counts as `long`.
- Player commands (place/remove machine, change recipe, warp, assign bot) are queued and applied at tick boundaries — this also gives a command log for bug reproduction.
- Speed controls change ticks-per-real-second, never the meaning of a tick.
- **Do not use `FixedUpdate`/physics as the factory clock.** Physics is for the avatar/interactive objects only — never belts, items, or machines.
- Presentation never writes production state directly.

### 1.3 Data-driven definitions vs runtime state

Definitions (immutable authored data, ScriptableObjects): `ItemDefinitionAsset`, `MachineDefinitionAsset`, `RecipeDefinitionAsset`, `DimensionDefinitionAsset`, `UpgradeDefinitionAsset`, `BotDefinitionAsset`. Each carries a **stable string ID** (`item.iron_plate`, `machine.assembler_mk1`, `recipe.iron_plate`, `dimension.ashfall`). Never save asset names, scene object names, enum ordinals, or asset references as identity — renaming an asset must not break saves; content IDs are forever (deprecate, don't recycle).

Runtime state (mutable plain C#): `WorldState` (tick, dimension, machines, bots, inventories, unlocks, RNG state), `MachineState` (entity id, def id, recipe id, grid pos/rotation, progress ticks, status, input/output buffers), `BotState` (job, cell, target, cargo, progress), `Inventory` (item id → `long`, or dense array by internal index).

ScriptableObjects are shared assets; writing runtime values back into them persists in the Editor after Play Mode and is not a save system in builds — copy values into runtime objects and serialize those ([ScriptableObjects guide](https://devforgeunity.com/unity-scriptableobjects-guide/), [data-driven design](https://gamineai.com/blog/scriptableobjects-and-data-driven-design-in-unity)).

**Registry + validation at bootstrap:** load all definition assets → convert to Core defs → dictionary by stable ID → validate (duplicate/empty IDs, recipes referencing missing items/machines, non-positive durations/amounts, machines with no valid recipes, unreachable unlocks, missing icons/localisation keys). Fail loudly in dev builds; safe error, never save corruption, in release. Resolve string IDs to integer indices once for tick-time performance; saves keep stable IDs.

### 1.4 Performance patterns (mobile)

- **No per-item GameObjects/physics.** Belt contents = (item id, segment, progress); machine contents = counts + progress; bots = sim state separate from visual; resource nodes = state + pooled/instanced visuals. Interactive GameObjects only where the player selects/animates.
- **GPU instancing** for repeated meshes (belt items by type, floor tiles, crystals/rocks, pipes, props): many copies, few draw calls ([Unity GPU instancing](https://docs.unity.cn/560/Documentation/Manual/GPUInstancing.html)). Shared materials; per-instance colour/state instead of unique material instances for status lamps.
- **Pooling** (`UnityEngine.Pool.ObjectPool<T>`, built in since 2021) for frequently spawned presentation objects: VFX, floating text, selection highlights, UI rows, harvest effects ([pooling guide](https://devforgeunity.com/unity-object-pooling-objectpool/)). Don't pool long-lived placed machines.
- **Sim inner loop:** iterate arrays/lists of active machines; no LINQ/allocations in `Tick()`; sleep blocked/unpowered/starved machines and wake on relevant inventory/power change; deterministic entity-ID processing order; no string lookups per tick.
- **Stress-test early on device:** 500–2,000 machines + several hundred bots on the POCO X6 Pro, not just in Editor. Thermal throttling is a design constraint, not a launch surprise.

### 1.5 Determinism (practical, single-player)

NeoCube does **not** need lockstep determinism (no multiplayer/replays planned). Adopt the cheap subset that helps debugging, saves, and offline production:

- Integer tick count, integer item counts, progress in integer ticks/milli-units; rates as amount-per-tick or rationals, not accumulated floats.
- One seeded sim RNG, state saved; separate cosmetic RNG stream so visual randomness never changes gameplay.
- Stable entity-ID iteration order; never depend on dictionary/hash-set order for gameplay decisions.
- No `Time.time`, `UnityEngine.Random`, frame count, or physics results inside Core.
- Debug builds record seed + command log to reproduce bugs.
- Floats fine for camera/animation/particles/UI rates. Fixed-point only if bit-identical cross-device sim ever becomes a requirement (floats can differ across CPUs/compilers — why lockstep games use fixed-point + seeded RNG: [determinism notes](https://marianogappa.github.io/inside-brood-war/determinism.html)).

### 1.6 Testing strategy

Unity Test Framework (NUnit-based): Edit Mode tests run without Play Mode and suit pure logic; Play Mode tests run the player loop for MonoBehaviour lifecycle/physics/scenes. Test assemblies need their own `.asmdef` referencing NUnit, and **cannot reference `Assembly-CSharp`** — game code under test must live in a custom assembly, which the Core/Game split already guarantees ([Edit vs Play Mode tests](https://docs.unity.cn/Packages/com.unity.test-framework@2.0/manual/edit-mode-vs-play-mode-tests.html)).

**Edit Mode = bulk of the suite** (Core directly, no scenes/prefabs): recipe input gating and exactly-once consumption; output-full blocking without item loss; power shortage behaviour; machine removal buffer rules; bot job assignment/pickup/delivery/cancellation; warp requirements/unlocks; inventory edge cases/overflow; offline ≈ online for representative chains; save→load→save equivalence; old-version migration; same seed + commands → same world hash after N ticks; all shipped definitions pass registry validation; localisation keys exist. Helper builders (`TestWorld.CreateAssemblerWithIron()`) keep tests asset-free.

**Play Mode = small integration suite:** boot loads definitions and creates world; tap-to-place works; save/load through real bootstrap; UI reflects sim changes; bot visual follows sim position; Android pause/resume/back handling. Wait on conditions with bounded frames/ticks, not real-time sleeps.

**Performance benchmark:** fixed stress factory, e.g. 10,000 ticks, record avg tick time + allocations; investigate regressions rather than asserting tight ms thresholds on shared CI.

**Rule:** every new sim rule arrives with an Edit Mode test. If a rule can only be tested in Play Mode, too much logic has leaked into a MonoBehaviour.

### 1.7 Localisation readiness

Install Unity Localization early even if shipping one language first: no hard-coded player-facing strings; definitions store keys (`item.iron_plate.name`); String Tables split by area (`UI`, `Items`, `Machines`, `Recipes`, `Tutorial`, `Dimensions`); `LocalizedString` auto-updates on locale change; Smart Strings for counts/plurals instead of concatenation; locale-aware number/duration formatting; layout headroom for text expansion + pseudo-locale test; font fallback coverage for planned languages incl. Arabic/RTL if targeted. String Tables are key→entry per Locale with Smart String tokenisation ([String Tables](https://docs.unity.cn/Packages/com.unity.localization@1.5/manual/StringTables.html), [Localization overview](https://docs.unity.cn/7000.0/Documentation/Manual/best-practice-guides/ui-toolkit-for-advanced-unity-developers/localization.html)). Preload small core tables if synchronous text is needed at boot.

### 1.8 Accessibility basics

- Touch targets ≥ **48×48 dp**, ~8 dp spacing ([Google design best practices](https://developers.google.com/youtube/gaming/playables/certification/best_practices_design)).
- Contrast ≥ **4.5:1** normal text, **3:1** large text/icons.
- **Never colour alone:** resources and machine states get distinct icons/shapes/patterns/labels too (red/green status and similar ores are the classic trap). Simulate deuteranopia/protanopia/tritanopia for resource, belt-direction, power, warning colours.
- In-game UI/text scale (100/125/150%) with flexible layouts that don't clip.
- Touch forgiveness: generous tap tolerance, camera-drag threshold, undo for placement/removal, confirmation for destructive bulk actions.
- Reduce-motion option (camera shake, flashing warp effects, non-essential animation); machine status as icon + short text, not only a lamp; accessible pause/speed controls; readable, dismissible offline summary.

---

## 2. Save system design

**Recommendation:** one versioned JSON envelope per slot in `Application.persistentDataPath`, atomic writes with `.bak` fallback + SHA-256 checksum; offline via coarse-step aggregated sim replay, capped, hazards frozen; PlayerPrefs for settings only; Google Play Games Saved Games later as a mirror of the same bytes.

### 2.1 Format choices

- **PlayerPrefs: settings only** (volume, quality, joystick sensitivity). Only `int`/`float`/`string`, unencrypted SharedPreferences XML on Android, 1 MB cap on Web; Unity warns against large/sensitive data there ([PlayerPrefs docs](https://docs.unity3d.com/kr/6000.0/ScriptReference/PlayerPrefs.html)).
- **JSON file in `Application.persistentDataPath`: the save game.** Persists across runs and app updates; on Android resolves under `Android/data/<package>/files` — user-accessible, so assume players can edit saves (fine for single-player; checksum = integrity, not anti-cheat) ([persistentDataPath](https://docs.unity3d.com/2020.2/Documentation/ScriptReference/Application-persistentDataPath.html), [save best practices](https://bugnet.io/blog/game-save-best-practices-unity)).
- **Serializer: Newtonsoft JSON** (`com.unity.nuget.newtonsoft-json`) over `JsonUtility` — dictionaries, properties, and a `JObject` document tree are what make migrations practical ([save versioning](https://ignarts.dev/blog/save-system-versioning)).
- **Binary (MessagePack/custom): skip for v1.** JSON readability (diffing, hand-edited test saves, bug-report attachments) beats size for a solo dev.
- **Compression: design for it now, enable when needed** (~100 KB+ saves or cloud sync; JSON typically gzips 60–90%). A `compression` envelope field from day one avoids a format break later.

Envelope (header outside payload, validate before parsing):

```json
{
  "magic": "NEOCUBE_SAVE",
  "schemaVersion": 1,
  "appVersion": "0.1.0",
  "slotId": "slot1",
  "savedAtUtcMs": 1798000000000,
  "playtimeSec": 12345,
  "compression": "none",
  "payloadSha256": "…",
  "payload": { "…game state…" }
}
```

### 2.2 Atomic writes, backups, corruption safety

Classic failure: OS kills the app mid-write, leaving half a JSON. **Never overwrite the good file directly** — write `save.tmp`, flush to disk (`Flush(flushToDisk: true)`), then swap; `File.Replace(tmp, main, bak)` gives atomicity *and* a one-generation backup in one call ([versioning/migration](https://ignarts.dev/blog/save-system-versioning), [uhiyama-lab](https://uhiyama-lab.com/en/notes/unity/unity-save-data-versioning-migration/)).

Protocol:

1. Serialize snapshot (plain data, main thread OK); write + fsync `.tmp` (background thread OK with a single coalescing queue — keep only newest pending).
2. `File.Replace(tmp, save.json, save.json.bak)` (fallback: copy main→bak, move tmp→main).
3. **Load order:** `save.json` → checksum → parse → sanitize. On failure try `.bak`; quarantine corrupt file as `save.corrupt.<timestamp>.json` (don't delete — it's your bug report). Both fail → explicit "start new" prompt, never silent wipe.
4. **Sanitize on load:** clamp negatives/NaN, drop/quarantine unknown def IDs, cap counts. Parseable-but-wrong data must not crash the sim.
5. **Extra copies:** rotate a daily backup; snapshot before migration and before applying offline gains. A save = weeks of factory; copies are cheap.
6. **When to save:** debounced autosave (dirty flag, ≤ every 10–15 s) + immediately on build/demolish, warp, quest complete + critically in `OnApplicationPause(true)` — on mobile `OnApplicationQuit` often never runs before the OS kills the process.

### 2.3 Versioning and migration

- `schemaVersion` (int from 1) separate from `appVersion`. Every incompatible change bumps it and adds a **chained migrator** `vN → vN+1` operating on the `JObject` before typed deserialization; old saves run the chain in sequence.
- **Migration prevention rules:** additive fields with defaults are free; never rename/repurpose a field or content ID; stable string IDs, never enum ordinals or asset references.
- **Forward compatibility:** `schemaVersion > current` (downgraded app / sideloaded old APK) → refuse to load *and refuse to overwrite*; show "update the game", leave file untouched.
- **Golden fixtures:** one fixture save per schema version in the repo; tests load + migrate + assert invariants. Highest-value test suite in the project.

### 2.4 Serialize vs recompute

Principle: **serialize authoritative state as plain data with stable IDs; recompute everything derived.** Never serialize MonoBehaviours/GameObjects.

| Serialize | Recompute on load |
|---|---|
| Header: schema, savedAtUtc, playtime, slot, RNG seed+counter | Production/power rates, bottleneck analysis |
| Inventories `itemId → count` (`long`; avoid float currency) | Pathfinding, spatial index, belt visuals |
| Machines: instanceId, defId, grid pos/rotation/floor, tier/modules, recipeId, progress, buffers, enabled, priority | Derived unlock availability, quest UI state |
| Belts/pipes topology + in-transit items as aggregate counts/progress buckets | Bot paths, animations, particles |
| Bots: count by type, assignment, cargo, task phase + timer (position only if gameplay-meaningful) | Throughput caps from modules/research |
| Unlocks/research, quests, tutorial flags | Anything a definition already knows (stats, costs, icons) |
| Dimension: current id, seed, instability, warp cooldown, visited/unlocked | Dimension visuals/hazard tables |
| Lifetime stats, `lastCreditedUtcMs` high-water mark | Settings live separately (PlayerPrefs) |

Watch-outs: changing company/product name or **package ID after release moves the save folder** — players "lose" saves; lock these before first public build. Managed code stripping can remove reflection-only save DTOs — explicit references/`link.xml`, and test saves on device, not just Editor.

### 2.5 Offline progress

All implementations share the skeleton: save a timestamp; on return compute elapsed and award what would have happened. The decisions are cap, rate, fidelity ([offline progress survey](http://incrementalgames.org/guides/how-to-implement-offline-progress)).

```
elapsed = clamp(nowUtc - savedAtUtc, 0, capSeconds)   // clock set back = 0
```

- **Cap:** start **2h** (config value), upgradeable via research (→4h→8h) — cap becomes progression + return hook, and bounds load-time sim cost (genre refs: Melvor Idle simulates up to 24h; many idlers 8h; removing caps makes loads slower and slower).
- **Rate:** 100% up to cap simplest/most generous; storage caps naturally limit gains. Optional 50–75% if active play should dominate (Cookie Clicker: full rate to cap, tenth beyond). Config knob, tune by economy.
- **Method: coarse-step aggregated replay (recommended).** Closed-form `rate × time` is exact only if nothing changes during absence — false for a factory (buffers fill, inputs starve, research completes). Full tick replay at 10 Hz for 8h = 288,000 steps, cost grows with time away. Instead run the **same pure sim headless, aggregated by machine-group/recipe (bots = throughput contribution, not movement), adaptive dt** = min(time-to-next-buffer-full/empty/research-complete, 60 s). Even fixed 5 s steps over a 2h cap = 1,440 iterations — trivial. Requirements: dt-invariant production (`rate × dt` with buffer clamping), probabilistic drops as expected value offline, stop conditions (storage full → chain idles; input exhausted → starves; fuel out → stops, never negative).
- **Welcome-back summary** (elapsed credited, items produced, research completed, "storage full after 47 min") — core retention surface. Snapshot pre-offline save before applying.
- **Test:** `Simulate(2h)` ≈ 120 × `Simulate(1min)` within tolerance.
- **Safe offline:** offline can only help or idle, never hurt. Freeze instability at saved value (or decay to safe floor — "cube stabilized while you were away"); no damage, bot loss, warp-expiry penalties, enemy progress. Logged out mid-dangerous-dimension → pause hazard clock or hold cube in safe orbit for offline purposes, and say so in the summary. Players who fear logging out churn; players who trust offline return.
- **Clock-cheat (proportionate, single-player):** cap already bounds gain per cheat. Layer cheaply: (1) clamp negative elapsed to 0, cap positive; (2) **high-water mark** `lastCreditedUtcMs` — never credit time ≤ it, so forward→claim→back→forward yields nothing until real time passes the mark; never punish or claw back; (3) optional Android `SystemClock.elapsedRealtime()` monotonic anchor (can't be user-set; resets on reboot → fall back to capped wall clock); (4) opportunistic HTTPS `Date` header sanity check when online, never require connectivity. Accept save editing; skip encryption (hurts support, stops nobody determined).

### 2.6 Cloud save later (Google Play Games Saved Games)

Available and the standard route: server-side progression, cross-device sync, survives device loss; Unity via Play Games plugin `SavedGame`, automatic (`UseLongestPlaytime`) or manual conflict resolution ([Unity saved games](https://developer.android.com/games/pgs/unity/saved-games)). Limits: **3 MB per file**, 800 KB cover image, unlimited files, offline cache + sync on reconnect ([cloud save](https://developer.android.com/games/pgs/savedgames?hl=en&authuser=002)) — another reason to design gzip in now. Plan: mirror exact local envelope bytes per slot; conflict → compare `savedAtUtcMs` + playtime + progress score, ask player if genuinely divergent, keep loser as local backup. Local stays authoritative in v1; cloud is backup/sync, needs Play Console + sign-in, so post-launch/closed-beta feature, not a prototype blocker.

---

## 3. Build / CI plan (free)

### 3.1 The GameCI licence trap (verified)

`game-ci/unity-builder` runs Unity in Docker, builds `targetPlatform: Android` to `build/` for `actions/upload-artifact`; AAB via `androidExportType: androidAppBundle`, keystore as base64 + password/alias secrets; Library caching via `actions/cache` keyed by platform + hash of `Assets/**`, `Packages/**`, `ProjectSettings/**` with `restore-keys` fallback ([GameCI builder](https://game.ci/docs/github/builder/)).

GameCI docs describe Personal activation via `UNITY_LICENSE` (`.ulf` contents) + email/password, Pro/Plus via `UNITY_SERIAL` ([GameCI activation](https://github.com/game-ci/documentation/blob/HEAD/docs/03-github/02-activation.mdx)). **But Unity's current position overrides old tutorials:** Personal is named-user licensing, online sign-in only, no serial, no manual/offline activation; offline activation is Enterprise/Industry only and Personal seats get "not eligible to activate offline" ([Unity support: licence types](https://support.unity.com/hc/en-us/articles/211438683), [manual activation](https://support.unity.com/hc/en-us/articles/4401914348436-How-do-I-manually-activate-my-Unity-license)). Hub/CLI entitlement licences are machine-bound and won't activate in a CI container.

**Implication:** a fresh Personal account should be assumed **unable to activate in a GitHub-hosted container**. If a legacy `.ulf` exists and GameCI accepts it, test once — but don't architect around it, and no licensing workarounds. Each concurrent matrix job activates separately (Pro seat limits cap parallelism anyway). Personal eligibility: total finances ≤ $200,000 prior 12 months; seat = one computer at a time ([Editor terms](https://unity.com/legal/editor-terms-of-service/software)) — verify before commercial release.

GitHub free limits (private repo) are dollar-denominated: **$12/month compute ≈ 2,000 Linux minutes**, **500 MB** Actions artifact storage, **10 GB** cache/repo; public-repo standard runners and self-hosted runners free from GitHub's side ([included usage](https://docs.github.com/en/billing/reference/product-usage-included), [Actions billing](https://docs.github.com/en/billing/concepts/product-billing/github-actions)). Maths: a 25-min Android build ≈ 80 builds/month on compute — not the bottleneck. **Artifacts are:** a 150–300 MB AAB/APK per run exhausts 500 MB in 2–3 runs. If Actions is ever used for builds: `retention-days: 3–7`, manual/tag only.

### 3.2 Recommended free stack

1. **Primary: local headless/batchmode builds** on the signed-in machine. Official pattern: `-executeMethod BuildScripts.BuildAndroidAAB -buildTarget Android -quit -batchmode` (+ `-projectPath`, `-nographics`, `-logFile`); static method sets version/versionCode, keystore from env vars (never hard-coded), AAB, scenes, `BuildPipeline.BuildPlayer`, non-zero exit on failure ([Unity build script docs](https://docs.unity.com/en-us/engine/6000.0/manual/building-and-publishing/build-customize-build-pipeline/build-script-build)). Personal licence already signed in, warm Library/IL2CPP cache, minutes to device. Discipline: release builds from clean committed state + tag (`git status` clean).
2. **Cloud verification: Unity Build Automation free tier**, manual/tag only. Since 1 Mar 2026: **200 Windows (Micro) + 100 Linux (Micro) + 100 Mac (Standard) min/month, 25 GB storage, 100 GB egress, 2 concurrent builds**; overage Windows Micro $0.02/min, Standard $0.07/min, storage $0.14/GB-month, egress $0.10/GB, extra concurrency $10/machine/month ([Unity DevOps pricing](https://support.unity.com/hc/en-us/articles/34748492914964-Understanding-of-New-Unity-DevOps-Pricing-starting-from-Mar-1-2026)). Unity activates on its own machines, so **Personal works** — the legitimate free cloud path. But at 20–40 min/build, free tier ≈ 5–15 builds/month: weekly/tag clean-checkout verification, not every push. Confirm machine type consumed by Android target and no-payment-method overage behaviour before relying on it.
3. **Optional later: self-hosted GitHub runner** on own PC (free minutes, warm cache, signed-in Personal) once the batchmode script works — workflow just calls the same script. Costs: PC on, workflow code executes on your machine, possible Editor-session/licence contention, maintenance. **Private repo only, never public/fork PRs.**
4. **GitHub-hosted Actions:** non-Unity checks only (lint, docs, save-fixture JSON validation) unless Pro/legacy `.ulf` changes the picture.

### 3.3 Version control for Unity

Non-negotiables (verify even though new projects default correctly): **Version Control Mode = Visible Meta Files**, **Asset Serialization = Force Text**. `.meta` GUIDs hold references together; Force Text makes scenes/prefabs diffable YAML ([Git for Unity](https://devforgeunity.com/how-to-set-up-git-version-control-for-unity-projects/)).

- **`.gitignore` before first `git add`** — GitHub's maintained Unity template at project root ([Unity.gitignore](https://github.com/github/gitignore/blob/main/Unity.gitignore)): ignores `/Library/ /Temp/ /Obj/ /Build/ /Builds/ /Logs/ /UserSettings/`, IDE files, `*.apk *.aab *.obb *.unitypackage`, generated Addressables data.
- **Commit:** `Assets/` + every `.meta`, `Packages/` (`manifest.json`, `packages-lock.json`), `ProjectSettings/`, `.gitignore`, `.gitattributes`, docs/scripts. Pin Unity version via committed `ProjectSettings/ProjectVersion.txt` (6000.3.x); don't upgrade mid-milestone.
- **Add own ignores:** `*.keystore`, `*.jks`, passwords, local outputs, unmodified Asset Store downloads that shouldn't be redistributed.
- **Git LFS selective:** GitHub Free/Pro **10 GiB storage + 10 GiB bandwidth/month** (Team/Enterprise 250 GiB); every pushed LFS version adds storage, every clone/CI download counts against repo owner's bandwidth; over quota at $0 budget = LFS blocked ([LFS billing](https://docs.github.com/en/billing/concepts/product-billing/git-lfs)). Track large binaries only (`*.fbx *.blend *.wav *.mp3 *.ogg *.psd *.tga *.exr *.hdr`, large textures if art-heavy). **Never LFS** `.unity/.prefab/.asset/.meta`/scripts — they need text diff/merge. Don't dump unmodified Asset Store packs into the repo (burns storage + every fresh clone's bandwidth). Budget `lfs: true` checkout bandwidth if CI ever pulls.
- **UnityYAMLMerge (Smart Merge)** ships in `Editor/Data/Tools/`; register as Git mergetool locally (machine-specific path, don't commit) + `.gitattributes`:
  ```
  *.unity  merge=unityyamlmerge
  *.prefab merge=unityyamlmerge
  *.asset  merge=unityyamlmerge
  *.meta   merge=unityyamlmerge
  ```
- **Prevention beats merging** (solo + AI agents): one branch/agent owns a scene at a time; parallel work in separate prefabs/scripts; scenes built from prefabs + data, not hand-placed state as database; small additive scenes over one mega-scene; never rename/move assets outside Unity (breaks `.meta` pairing); never hand-edit conflict markers in YAML — mergetool or take one side whole, then repair in Editor.

### 3.4 Android release pipeline basics (design now, not at launch)

- **AAB for Play**, APK only for direct device testing. **IL2CPP + ARM64**, custom upload keystore (debug key rejected), **Play App Signing** (Google holds app signing key; yours is upload key). Target API 36 for new apps/updates since 31 Aug 2026; 16 KB page-size support for API 35+ targets, enforcement tightening 1 Feb 2027 — stay on current 6000.3 patch, audit native plugins ([Play upload guide](https://12apptesting.com/blog/how-to-upload-unity-game-to-google-play/), [2027 checklist](https://tarikyazici.dev/articles/unity-google-play-2027-checklist)).
- **Package name permanent; `versionCode` increases every upload.** Lock package/company/product names before first public build (also protects save path, §2.4).
- **Keystore:** create early, back up keystore + passwords in two secure/offline locations, never commit; CI via base64 secrets. Lost upload key is recoverable via Play reset but still costs days.
- **Play Console:** one-time developer registration, listing, privacy policy URL, Data Safety/content-rating/target-audience forms. **Personal accounts created after 13 Nov 2023: closed test ≥12 testers opted in continuously ≥14 days**, then apply for production (review usually ≤7 days) ([Play closed testing](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en)). Recruit 15+ testers early — calendar gate, not build gate.
- **Flow:** tag → local/UBA clean AAB → Play internal → closed → staged production. Automate Play upload only after manual flow works twice.

---

## 4. MVP roadmap (solo dev + AI, rough effort)

Effort = focused build time with AI assistance, assuming art style locked and free system assets (joystick/inventory) used as planned. Ranges are honest-uncertain; gates matter more than dates. MVP = smallest playable core loop proving the central promise, with feedback, failure/restart, minimal UI, save, onboarding — not a collection of systems; one-page scope baseline with explicit exclusions, every new idea displaces something ([scope creep](https://eztoolset.com/how-to-prevent-scope-creep-in-an-indie-game-project/)).

**MVP slice:** 1 cube interior, 2 dimensions, 3 resources, 1 chain (mine → smelt → assemble), manual harvest → simple bots, power as single constraint, save/load + capped offline, Android device build at target FPS.
**Explicitly deferred:** multiplayer, procedural/infinite dimensions, fluids, trains, combat/tower defence, modding, large tech tree, iOS, cloud save, localisation beyond readiness.

| Phase | Build (in order) | Gate to exit | Rough effort |
|---|---|---|---|
| **0. Foundations** | Project structure + asmdefs (Core/Game/Editor/Tests), definition SOs + registry validation, tick driver + accumulator, batchmode build script, `.gitignore`/LFS/YAMLMerge setup (local only until user says push), stress-scene perf baseline on POCO | Empty sim ticks; Edit Mode test runs; APK installs on device | 3–5 days |
| **1. Greybox core loop** | Grid + cube interior, Albion-style controls (joystick/tap-to-move/tap node), manual mining, place/remove/inspect machines (touch UX first), 1 chain end-to-end, power constraint, warp between 2 dimensions, instability timer + safe emergency warp | Loop playable start→warp→harvest→build on device, fun-or-fix verdict | 1–2 weeks |
| **2. Automation** | Miner/hauler bots (grid movement, capped counts), machine buffers + status UI, quest/objective line (one at a time), upgrades (first Vector unlock), welcome-back offline summary | Bots visibly replace manual labour; 15-min session holds together | 1–2 weeks |
| **3. Persistence & polish** | Save envelope + atomic writes + migrators + golden fixtures, offline coarse-step replay + cap + high-water mark, settings, accessibility pass (targets/contrast/text scale), localisation-ready strings, audio/VFX placeholders→real, tutorial | Kill app mid-write → save survives; 2h offline ≈ online; old fixture migrates | 1 week |
| **4. Closed test** | Keystore + Play App Signing, AAB via local/UBA, Play internal → closed track (12+ testers, 14 days), crash/perf triage, balance pass on the one chain | Closed-test requirement satisfied; no save-loss bugs | 1 week + 14-day calendar |
| **5. Content expansion** | More dimensions/resources/recipes *only now*, bot types, tiers (Scrap→Mechanical→Electric→Quantum), art finalisation, cloud save mirror, second language | Each addition ships behind playable-build gate | Ongoing, per-content |

**Milestone rule:** greybox loop on device → save/offline + bots → closed-test AAB → only then expand dimensions/content. AI code velocity must not outpace design validation: no phase starts until previous gate is playable on the phone.

---

## 5. Risks

| Risk | Impact | Mitigation |
|---|---|---|
| **Content multiplication** (dimension × resource × recipe × building multiplies balance/art/UI/tutorial; warping is a multiplier) | Scope explosion, nothing finished | MVP caps: 2 dimensions, 3 resources, 1 chain; exclusions list; idea-displaces-something rule |
| **GitHub-hosted CI licence assumption** | Weeks lost to GameCI activation failures | Local batchmode primary; UBA free tier for cloud verification; self-hosted runner later (§3) |
| **Save loss / migration breakage** | Player trust destroyed; weeks of factory gone | Atomic writes + `.bak` + daily rotation, schema migrators, golden fixtures, sanitize-on-load, lock package name early |
| **Offline sim divergence** (offline ≠ online economy) | Exploits or stingy-feeling returns | Same pure sim coarse-stepped; equivalence tests; cap + storage limits; summary transparency |
| **Mobile performance/thermal** (bot pathfinding, per-item objects) | FPS collapse on mid-range Android | Data-not-GameObjects, instancing, capped bots, grid movement, device stress test in Phase 0 |
| **Touch factory UX** (placement/rotation/delete/inspect on a phone) | The product itself fails | Prototype placement UX before adding buildings; Albion-style controls; undo; 48dp targets |
| **Scene/prefab merge corruption** (parallel AI agents) | Unloadable scenes, lost work | One owner per scene, prefab+data-driven scenes, Force Text, UnityYAMLMerge, small commits |
| **Play calendar gate** (12 testers × 14 days) | Launch delayed weeks after game is ready | Recruit 15+ testers during Phase 2–3; internal track early |
| **Keystore/package-name mistakes** | Can't update app; save folder moves | Create + double-backup keystore early; lock names before public build; secrets never committed |
| **LFS/artifact quota burn** | Repo/CI blocked at $0 budget | Selective LFS, no Asset Store dumps, artifact retention 3–7 days, manual/tag builds |
| **Balancing volume** (tech trees cheap in spreadsheet, expensive in playtest) | Shallow or broken progression | One chain done well; config-driven numbers; playtest gates per phase |
| **AI velocity trap** (code outpaces validation) | Impressive systems, unfun game | Playable-build gate per milestone; Edit Mode test per sim rule; device-first checks |
| **Unity version churn** (6000.3 patches, API/target changes) | Broken builds mid-milestone | Pin version in repo; upgrade only between milestones; stay current enough for Play target API |

---

## Sources

Architecture/testing: [asmdef docs](https://docs.unity.cn/2021.2/Documentation/Manual/ScriptCompilationAssemblyDefinitionFiles.html) · [game loop/accumulator](https://engineering-atlas.hogivano.dev/l/lld/game-loop/) · [ScriptableObjects guide](https://devforgeunity.com/unity-scriptableobjects-guide/) · [data-driven design](https://gamineai.com/blog/scriptableobjects-and-data-driven-design-in-unity) · [GPU instancing](https://docs.unity.cn/560/Documentation/Manual/GPUInstancing.html) · [object pooling](https://devforgeunity.com/unity-object-pooling-objectpool/) · [determinism](https://marianogappa.github.io/inside-brood-war/determinism.html) · [Edit vs Play Mode tests](https://docs.unity.cn/Packages/com.unity.test-framework@2.0/manual/edit-mode-vs-play-mode-tests.html) · [String Tables](https://docs.unity.cn/Packages/com.unity.localization@1.5/manual/StringTables.html) · [touch targets](https://developers.google.com/youtube/gaming/playables/certification/best_practices_design)

Save/offline: [PlayerPrefs](https://docs.unity3d.com/kr/6000.0/ScriptReference/PlayerPrefs.html) · [persistentDataPath](https://docs.unity3d.com/2020.2/Documentation/ScriptReference/Application-persistentDataPath.html) · [save best practices](https://bugnet.io/blog/game-save-best-practices-unity) · [save versioning](https://ignarts.dev/blog/save-system-versioning) · [migration notes](https://uhiyama-lab.com/en/notes/unity/unity-save-data-versioning-migration/) · [offline progress survey](http://incrementalgames.org/guides/how-to-implement-offline-progress) · [GPGS saved games (Unity)](https://developer.android.com/games/pgs/unity/saved-games) · [cloud save limits](https://developer.android.com/games/pgs/savedgames?hl=en&authuser=002)

CI/VCS/release: [GameCI builder](https://game.ci/docs/github/builder/) · [GameCI activation](https://github.com/game-ci/documentation/blob/HEAD/docs/03-github/02-activation.mdx) · [Unity licence types](https://support.unity.com/hc/en-us/articles/211438683) · [manual activation](https://support.unity.com/hc/en-us/articles/4401914348436-How-do-I-manually-activate-my-Unity-license) · [Editor terms](https://unity.com/legal/editor-terms-of-service/software) · [GitHub included usage](https://docs.github.com/en/billing/reference/product-usage-included) · [Actions billing](https://docs.github.com/en/billing/concepts/product-billing/github-actions) · [LFS billing](https://docs.github.com/en/billing/concepts/product-billing/git-lfs) · [Unity batchmode build script](https://docs.unity.com/en-us/engine/6000.0/manual/building-and-publishing/build-customize-build-pipeline/build-script-build) · [Unity DevOps pricing (Mar 2026)](https://support.unity.com/hc/en-us/articles/34748492914964-Understanding-of-New-Unity-DevOps-Pricing-starting-from-Mar-1-2026) · [Git for Unity](https://devforgeunity.com/how-to-set-up-git-version-control-for-unity-projects/) · [Unity.gitignore](https://github.com/github/gitignore/blob/main/Unity.gitignore) · [Play closed testing](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en) · [scope creep](https://eztoolset.com/how-to-prevent-scope-creep-in-an-indie-game-project/)
