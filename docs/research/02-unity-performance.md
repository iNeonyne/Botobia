# NeoCube Research 02 — Unity Mobile Performance & Tech

**Context:** NeoCube, 3D mobile factory game. Unity 6000.3 (Unity 6), Android first, ARM64, target device POCO X6 Pro 5G (Dimensity 8300 Ultra, Mali-G615 MC6, 2712×1220 120 Hz AMOLED). Factory inside a cube warping between dimensions; many animated resource items, machines and (mid-game) bots; Albion-style controls; voxel vs low-poly art undecided; small team; free Asset Store assets only.

**Date:** 2026-12-25. Sources cited inline; community-guide numbers are planning budgets to validate on device, Unity/Google/Arm numbers are load-bearing.

---

## Executive summary

1. **Don't use full DOTS/ECS for v1.** Use a hybrid: MonoBehaviour shell (player, camera, UI, placement, VFX) + a data-oriented simulation core (struct-of-arrays in `NativeArray`s, Burst Jobs, 10–20 Hz tick) + GPU-instanced rendering for items/machines/bots + SRP Batcher for everything heterogeneous. This captures most of ECS's benefit at a fraction of the learning/tooling cost, keeps free Asset Store systems (joystick, inventory — both MonoBehaviour) usable, and leaves a clean migration path.
2. **Items are numbers, not objects.** Inventories are `(itemType, count)`; belts store gap-compressed runs; only visible items get render instances. Sleeping (blocked/starved/unpowered) machines do zero work. Simulation should cost <2 ms/tick even for a large factory — rendering and thermals are the ceiling, not sim.
3. **Instancing is the rendering backbone, but in URP you must call it from code.** For regular MeshRenderers the SRP Batcher takes priority and the "Enable GPU Instancing" checkbox effectively does nothing; real instancing means `Graphics.RenderMeshInstanced` (chunked, ≤1,023 instances/call) or the Unity 6 GPU Resident Drawer (Forward+ + Vulkan — A/B test, don't assume).
4. **Target stable 60 fps, not 120.** Render scale 0.80 (dynamic 0.65–0.85), MSAA 2×, HDR/depth/opaque textures off, one realtime directional light, 1024 hard shadows, 1 cascade, additional lights off/per-vertex, minimal post. Budget ≈ ≤150 draw calls, ≤50 SetPass, 250k–400k visible triangles, sustained p95 CPU/GPU ≈ 11–12 ms.
5. **Design for sustained, not peak.** The POCO X6 Pro retains only ~67–71% of peak GPU performance in prolonged stress tests and throttles CPU to ~73%. Judge every performance claim at minutes 15–20 of a worst-case scene, not minute 1. Assume 30–35% thermal loss in budgets.
6. **Voxel only pays if destructible/buildable voxel terrain is core gameplay.** For machines/bots on a grid inside a bounded cube, low-poly prefabs + instancing are cheaper, prettier and far less code. If voxel is chosen: face-culled chunk meshes (32³ or 16×32×16), greedy meshing only where it helps, meshing in Burst Jobs, texture array instead of atlas, grid DDA picking instead of MeshColliders.
7. **Build:** IL2CPP + ARM64 only for release (Mono for fast dev iteration), Vulkan first with GLES3 fallback, multithreaded rendering on, incremental GC on, Optimized Frame Pacing on, ASTC textures (6×6 default), palette texture for low-poly art, no Addressables on day one, initial download target <150–200 MB.

---

## 1. Recommended architecture

```
MonoBehaviour shell: player, camera, UI, placement/interaction, VFX
        │  commands / queries
Sim core: SoA NativeArrays + Burst Jobs, 10–20 Hz fixed tick,
          items-as-counts, gap-compressed belts, sleeping machines
        │  packed instance buffers, chunked by floor/region
Render: Graphics.RenderMeshInstanced per item / machine-part / bot-part type
        (shader-side motion + machine animation; items/bots cast no shadows)
        + SRP Batcher for heterogeneous objects (player, unique props)
        + A/B test GPU Resident Drawer (Forward+/Vulkan) for machine GameObjects
Later, only if profiling demands: RenderMeshIndirect + compute culling,
        VAT (vertex animation textures) for skinned bots, ECS for bot subsystem
```

### 1.1 GPU instancing vs SRP Batcher vs GPU Resident Drawer

These are complementary, but they silently disable each other if combined wrongly:

- **SRP Batcher** (URP default): does not reduce draw calls; keeps material data resident in a GPU CBUFFER so each draw is cheap, batching by shader variant. Best for heterogeneous scenes needing per-object culling/LOD/light probes. Gotcha: `MaterialPropertyBlock` on a renderer breaks SRP Batcher compatibility for it. https://generalistprogrammer.com/tutorials/unity-mobile-game-optimization-complete-guide
- **GPU instancing** wins with >~50–100 copies of the same mesh+material: one draw for all copies. One mobile test: 5,000 individual trees at 12 FPS → 5,000 instanced at 58 FPS on a Snapdragon 7-series device. https://oceanviewgames.co.uk/blog/posts/gpu-instancing-dense-game-worlds-unity
- **Critical URP trap:** for regular MeshRenderers, the SRP Batcher takes priority over GPU instancing, so ticking "Enable GPU Instancing" on a material does nothing by itself. To actually instance you must draw from code (`Graphics.RenderMeshInstanced` / `RenderMeshIndirect`, no GameObjects), deliberately break SRP compatibility, or use the GPU Resident Drawer. https://docs.Unity3d.com/2023.2/Documentation/Manual/GPUInstancing.html · https://devforgeunity.com/unity-draw-calls-batching-srp-batcher/
- **GPU Resident Drawer** (Unity 6): auto-instances compatible MeshRenderers via BatchRendererGroup. Requires Forward+ renderer, compute-shader API (Vulkan/Metal, **not** OpenGL ES), SRP Batcher on, BatchRendererGroup Variants = Keep All (longer builds, bigger shader payload); renderers with MaterialPropertyBlocks, skinned meshes, particles/VFX are excluded; conflicts with static batching. GPU occlusion culling uses last frame's depth, so fast camera moves can pop for one frame. Unity publishes no mobile numbers — treat as a one-toggle A/B experiment on the POCO once batches exceed ~250–300 and CPU submission is proven to be the bottleneck. https://www.unityassethub.com/blog/unity-6-rendering-features-worth-turning-on · https://devforgeunity.com/unity-lod-occlusion-culling/

**`Graphics.RenderMeshInstanced` specifics:**
- Max **1,023 instances per call, only 511 by default** because Unity stores both `objectToWorld` and `worldToObject` matrices; `#pragma instancing_options assumeuniformscaling` removes the second matrix and restores 1,023. Chunk calls at 512–1,023. https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/graphics/rendermeshinstanced
- **No per-instance culling** — the whole batch is culled/sorted as one entity. Chunk instances spatially (per floor, per 16×16-tile region) and set `RenderParams.worldBounds` tight per chunk, or off-screen items still cost vertex processing.
- Per-instance data: custom unmanaged struct with mandatory `objectToWorld` plus optional fields, or `MaterialPropertyBlock` arrays for colour/phase/type. Prefer a compact packed struct (position + yaw + scale + colour/type index ≈ 32 B) over a full Matrix4x4 (64 B) with a custom shader — halves CPU→GPU upload.
- Shadows are per-batch (`RenderParams.shadowCastingMode`); every cascade redraws all casters. **Items and bots: cast OFF** (blob/fake AO), machines maybe ON with 1 cascade @ 1024. Soft shadows are specifically expensive on tile-based GPUs like Mali. https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization
- Unity warns instancing is inefficient for meshes under ~256 vertices (GPU can't distribute work); for 12-tri cubes a merged dynamic mesh per chunk can theoretically win. In practice instanced cubes run well on modern Mali — worth a half-day comparison only if items are extremely low-poly.

**`Graphics.RenderMeshIndirect`** is the graduation path: draw args from a `GraphicsBuffer`, compute-shader culling, persistent GPU buffers with zero per-frame CPU upload. Costs: custom HLSL (Shader Graph support for indirect/per-instance data is poor), harder debugging, driver variance. Adopt only above ~5–10k visible instances or when profiling shows matrix upload/culling as the bottleneck. https://docs.unity3d.com/kr/6000.0/ScriptReference/Graphics.RenderMeshIndirect.html

### 1.2 DOTS/ECS vs MonoBehaviour + Jobs/Burst

- Entities 1.3+ in Unity 6 is production-ready and API-stable since 1.0 (2023), but the ecosystem is incomplete: **no ECS UI, thin animation support, most Asset Store assets assume MonoBehaviour** — directly relevant since NeoCube's free under-the-hood systems (virtual joystick, inventory) are MonoBehaviour. Estimates: 4–8 weeks for an experienced team to ship ECS comfortably; 3–6 months to full productivity for a small team without ECS experience. https://game-ace.com/blog/unity-dots-system/ · https://github.com/ramonbedin/mcp-game-deck/blob/HEAD/Plugin~/knowledge/04-ecs-dots-performance.md
- ECS is worth it for thousands of similar entities updated every frame with simple math, deterministic lockstep, or a profiler-proven main-thread bottleneck. It's overkill for a few hundred complex objects, UI-heavy flow, tight deadlines. https://tarikyazici.dev/articles/unity-ecs-migration-performance · https://dev.to/linou518/unity-ecs-and-dots-a-practical-performance-architecture-guide-for-indie-developers-in-2026-4jm8
- NeoCube's sim is mostly numbers until bots arrive mid-game, and then likely hundreds, not tens of thousands. The hybrid Unity itself recommends fits: MonoBehaviour gameplay + data-oriented subsystems. Object pooling (`UnityEngine.Pool.ObjectPool<T>`) for pooled visuals only — never for items.
- Revisit full ECS only if actively-simulated bots exceed ~2–5k or deterministic multiplayer appears. SoA data layout transfers directly if that day comes.

### 1.3 Burst + Jobs simulation design

Burst+Jobs typically gives 5–20× on hot loops; full DOTS 10–100× on data-parallel work. Job scheduling overhead means loops under ~100 items/frame lose money — batch into few big jobs, never a job per machine. https://game-ace.com/blog/unity-performance-optimization/ · https://gtstu.com/unity-6-performance-tips/

Design rules that matter more than raw speed:

1. **Decouple sim tick from render.** Fixed **10–20 Hz** factory logic (50–100 ms ticks), visuals interpolated between ticks. Factorio runs 60 UPS; on mobile 15 Hz + interpolation is indistinguishable for machines/belts and quarters sim cost.
2. **Items are counts.** Belt contents as lane arrays or gap-compressed runs (Factorio's 0.15 rework: store gaps between items so a compressed belt advances in O(1)). https://teemo.dev/game-design/factorio/systems/rebuild-blueprint/ Only visible items near camera become render instances, generated from belt state.
3. **Sleep idle machines.** Active-list + next-wake-time: full output / no input / no power = zero work until an event wakes it. In a mature factory 50–90% of machines may be blocked or starved — the single biggest sim saving.
4. **SoA + Burst:** parallel arrays (`progress[]`, `recipeId[]`, `state[]`…), `IJobParallelFor` over machines/belts/bots. Schedule early, `Complete()` late. Double-buffer if render reads while sim writes.
5. **Shader-driven item motion:** pass per-instance `(beltPathId, offsetAlongPath, itemType)` once; vertex shader computes position from `_Time` + belt speed. CPU cost per frame ≈ zero for moving items; CPU updates only on enter/leave. Same trick for pistons/rotors (per-instance phase).
6. Burst constraints: blittable structs only — no managed types, strings, `List<T>` or Unity Objects in jobs. Design data that way from day one.

### 1.4 Cheap animation for bots and machines

- **Avoid Animator per bot.** Animator + SkinnedMeshRenderer is the classic crowd killer, and GPU instancing doesn't support SkinnedMeshRenderers. Reserve Animator for the player/hero NPCs (<~20); if used, Culling Mode = Cull Completely. https://www.gameoptim.com/blog/post/GPUSkinning · https://docs.unity.com/en-us/engine/6000.7/manual/animation-section/animation-mecanim/mecanim-peformanceand-optimization
- **Machines: pure shader animation** — rotating drills/fans, sliding pistons, emissive pulsing, belt texture scroll, bobbing — from `_Time` + per-instance phase. Zero CPU, zero extra draws.
- **Bots: rigid-part instancing (recommended).** Bots are robots: body, head, arm L/R, rotor, wheels as separate instanced part types; a Burst job computes part matrices from bot state (arm swing = sin(time), rotor spin). 300 bots × 5 parts = 5 draw calls. Mechanical look fits the factory aesthetic; no skinning anywhere.
- **Skinned bots at scale: Vertex/Bone Animation Textures (VAT)** — bake clips to textures, play in vertex shader, instance freely (Zugalu's *Thrive*: character draws 1,000 → 20). Vertex baking memory scales verts×frames (5,000 verts × 100 frames ≈ 6 MB/clip); bone-matrix baking is far cheaper. Only if bots must be organic and exceed ~200. https://unity.com/resources/zugalu-entertainment-thrive-heavy-lies-the-crown
- **Animation LOD:** distant bots update matrices at 15/10/5 Hz or freeze to shader bobbing; off-camera bots simulate as numbers with no render instances.


---

## 2. URP settings for mobile (Unity 6)

Start from Unity 6's Mobile URP template, then:

| Setting | Starting point | Notes |
|---|---|---|
| Rendering path | **Forward** | Forward+ only if GPU Resident Drawer / many lights prove out in A/B test |
| Render Scale | **0.80**, dynamic 0.65–0.85 | Native 2712×1220 = 3.31 MP; 0.80 ≈ 2170×976 = 2.12 MP (−36% pixels). UI stays native |
| Upscaling | Bilinear; test FSR/STP | STP forces TAA, needs compute, no GLES; check ghosting on moving items |
| Anti-aliasing | **MSAA 2×** (4× High) or FXAA — A/B on device | MSAA is relatively cheap on tile-based Mali; Unity generally recommends FXAA for mobile. Avoid SMAA default |
| HDR | **Off** (32-bit precision if ever needed) | Doubles colour-buffer bandwidth |
| Depth Texture / Opaque Texture | **Off** unless an effect needs them | Opaque Texture = extra scene copy; on some GPUs it also disables MSAA |
| Main light | 1 per-pixel directional | Bake static lighting where practical |
| Additional lights | Disabled or per-vertex, per-object limit 0–2 | Emissive + baked + probes/APV instead of realtime points |
| Additional-light shadows | **Off** | Rarely worth it in isometric factory view |
| Shadows | Hard, **1024**, **1 cascade**, distance ~35–50 m tuned to camera footprint | Shorten distance before raising resolution; soft/2048 only on High |
| Shadow casters | Machines/bots/buildings only | Not tiny items, particles, distant props. Shadow pass can nearly double caster geometry |
| Post-processing | Minimal | LUT/vignette cheap; bloom low-iteration half/quarter res; no SSAO/DoF/motion blur on default tier |
| SRP Batcher | **On**, SRP-compatible shaders, shared materials | Verify in Frame Debugger |

Sources: https://devforgeunity.com/unity-mobile-game-optimization/ · https://www.eshannaithani.com/blogs/unity-mobile-game-optimization-guide · https://docs.unity3d.com/6000.4/Documentation/Manual/urp/universalrp-asset.html · https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@12.1/manual/anti-aliasing.html

**Quality tiers:** Medium (default, above) / High (render scale 0.90–1.00, MSAA 4×, 2048 *or* soft shadows, still 60 fps cap) / Low (0.65–0.75, MSAA off+FXAA or 2×, 512 or blob shadows, post mostly off). Pick tier at startup from device memory/GPU class; allow user override.

**Frame rate policy:** stable **60 fps** with dynamic resolution before frame-rate drops. Not 120 (8.33 ms/frame, ~2× work, big thermal/battery cost, little benefit in an isometric factory game; possible later as High/menu option). Locked 30 as battery-saver / thermal-emergency / low-end tier, with hysteresis (sustained misses 10–30 s before dropping, longer stable period before returning) to avoid oscillation.

```csharp
Application.targetFrameRate = 60;   // mobile default is 30; vSyncCount ignored on mobile
QualitySettings.vSyncCount = 0;
```
https://docs.unity3d.com/kr/current/ScriptReference/Application-targetFrameRate.html

Enable **Optimized Frame Pacing** (Android Swappy) in Player Settings — Google reports a case cutting Slow Sessions 40% → 10%. Caveat: can conflict with Adaptive Performance/VRR; A/B if adopting Adaptive Performance. https://developer.android.com/stories/games/swappy · https://docs.unity3d.com/Packages/com.unity.adaptiveperformance@7.1/manual/samples-guide.html

**Dynamic resolution** on Android requires Vulkan (`ScalableBufferManager` + `FrameTimingManager`, Allow Dynamic Resolution on camera; targets allocated full-size, scaled portion used). Policy: start 0.80 → step to 0.70/0.65 if GPU p95 > ~13 ms for several seconds → back to 0.85 if GPU p95 < ~9 ms with thermal headroom → change gradually/infrequently → 30 fps only after resolution/quality reductions fail. GLES fallback devices: infrequent Render Scale changes instead. https://docs.unity.cn/6000.0/Documentation/Manual/DynamicResolution.html

---

## 3. Budgets and realistic counts

Generic mid-range Android guidance for 60 fps: **60–100 draw calls, 30–50 SetPass, 100k–250k visible triangles**. The POCO X6 Pro is well above generic mid-range, but keep headroom for factory growth + thermals. https://docs.mint.gg/guides/unity-lod-groups-mesh-combining-and-mobile-3d-glb-optimization-guide · https://readygamecode.com/blog/unity-mobile-performance-engineering-60-fps-optimization · https://unity.hepha.dev/export-mobile/mobile-performance

### NeoCube planning budget (validate on device)

| Metric | Design target | Stretch ceiling on POCO |
|---|---:|---:|
| Batches / draw calls | ≤150 | 250 if mostly SRP-batched/instanced |
| SetPass calls | ≤50 | 80 |
| Visible triangles (main camera) | 250k–400k | ~500k |
| Visible vertices | ≤450k | ~600k |
| Triangles incl. shadow pass | ≤600k | ~800k |
| Texture memory | ≤250 MB (palette art should land far below) | 350 MB |
| Realtime shadow-casting lights | 1 | 1 |
| Fullscreen post passes | 1–2 | 3, profiled |
| Visible item instances | 2,000–3,000 | 5,000–8,000 (24–100 tris each, no shadow cast, chunk-culled) |
| Machine instances incl. animated parts | 500–1,000 | 1,500 |
| Bots (rigid-part instanced) | 100–300 | 500 (skinned+Animator bots: <20) |

These are planning budgets, not hard limits: 500k simple well-batched triangles can beat 200k with many materials, transparent overdraw and fullscreen passes. Overdraw/fill at native resolution usually bites before vertex count on Mali — hence render scale 0.80 and no transparent stacking.

### Frame-time budget (60 fps = 16.67 ms; aim sustained p95 ≈ 11–12 ms per stage)

- **CPU:** sim/gameplay 3–4 ms · animation/physics 1–2 ms · culling + render submission 2–3 ms · UI 0.5–1 ms · steady-state GC ≈ 0 · total ≤10–11 ms p95.
- **GPU:** shadow pass 1–2 ms · opaque scene 5–7 ms · transparency/particles ≤1.5 ms · post ≤1.5 ms · UI/composition ≤1 ms · total ≤11–12 ms p95.
- CPU and GPU overlap; each stage must fit the interval with headroom. With instancing, CPU draw submission stops being the limit; the limits become instance-data upload (5,000 Matrix4x4 = 320 KB/frame ≈ 19 MB/s — fine, but building matrices on main thread isn't free, hence packed structs + Burst fill + shader motion), GPU fill/overdraw, shadow-pass vertex cost, and thermals.

---

## 4. POCO X6 Pro / Dimensity 8300 Ultra reality check

- Mali-G615 MC6: 6 cores, up to ~1.4 GHz, ~2.15 TFLOPS theoretical FP32 peak, Vulkan 1.3 / GLES 3.2. Upper-midrange, roughly Snapdragon 7+ Gen 3 class. https://compare.techcenturion.com/mali-g615-mc6-vs-mali-g715-mp7-tensor-g3/ · https://nanoreview.net/en/phone/xiaomi-poco-x6-pro
- **Sustained ≠ peak:** after 20 runs of 3DMark Wild Life the POCO X6 Pro retained ~two-thirds of initial performance, surface up to 43.7 °C (Notebookcheck); Wild Life Extreme stress stability ~66.8–71.3%; CPU throttling retention ~73–82% depending on mode/method. Planning numbers: sustained GPU ≈ 1.4–1.5 TFLOPS equivalent; assume **30–35% loss** in long sessions. https://www.notebookcheck.net/Xiaomi-Poco-X6-Pro-review-One-of-the-best-smartphones-for-less-than-400-Euros.809839.0.html · https://cputronic.com/soc/mediatek-dimensity-8300-ultra · https://beebom.com/snapdragon-7-gen-3-vs-dimensity-8300-benchmark/
- Real games capped at 60 fps fare better than synthetic stress: Genshin Impact at max settings reports ~56–60 fps average with drops in intense scenes — i.e. even a flagship-grade title doesn't perfectly lock 60 here. NeoCube's stylised scene at 0.80 render scale should, if budgets above hold.
- Do not render 3D at full 2712×1220 by default; 0.80 is hard to distinguish in a stylised isometric view with MSAA 2× and materially cuts fill, bandwidth and heat. UI/text/HUD stay native.

### Thermal testing methodology

Repeatable worst-case factory scene (max machines/items/bots/particles/UI/camera view), scripted/recorded camera path, same every run.

- Room 23–26 °C recorded, case off, battery 50–80%, **not charging**, fixed brightness 50–70%, same refresh/performance mode, defined start state (cooled 15 min idle, plus a separate warm-start run), **20–30 min** runs. Avoid USB profiling during the final soak (charging alters heat) — in-game logging or Wi-Fi profiling, reconnect for detailed captures.
- Log per second / 5 s aggregates: FPS mean + p50/p95/p99 frame time, CPU main/render ms, GPU ms, render scale/tier, batches/SetPass/tris, Android thermal status, thermal headroom (sample ≤ every 10 s; 0.0 = no throttling, 1.0 = severe), battery/temperature if available. https://developer.android.com/games/optimize/adpf/thermal
- **Acceptance:** during minutes 15–20, p95 frame ≤16.7 ms (brief excursions only), no repeated p99 hitches, GPU p95 ≤12–13 ms, CPU p95 ≤11–12 ms, dynamic resolution not pinned at minimum, thermal status below severe. Report minutes 15–20 separately from minutes 1–2. Warm-start run approximates a returning player / hot environment.

---

## 5. Profiling tools

| Tool | Use |
|---|---|
| Unity Profiler | First stop; dev build on the POCO. CPU main/render, GPU time, GC alloc, batches/SetPass/tris, memory |
| Frame Debugger | One frame draw-by-draw: broken batching, unexpected passes, shadow casters, overdraw, fullscreen effects |
| Memory Profiler | Snapshot diffs menu → empty factory → worst-case factory; texture/mesh/native growth, leaks |
| Profile Analyzer | Compare captures before/after optimisation, cold vs thermally soaked |
| Android GPU Inspector (AGI) | System traces (CPU/GPU/memory/battery), Mali counters, Vulkan/GLES frame profiling |
| Arm Performance Studio | Mali-deep: Streamline counters, Performance/Frame Advisor, RenderDoc for Arm, Mali Offline Compiler for shader cost |
| Snapdragon Profiler | Qualcomm only — not applicable to the POCO; keep for other test devices |
| Android Studio Profiler / Perfetto | Native scheduling, system traces, Android-level stalls |

Unity recommends AGI + Arm tools for Mali: https://docs.unity3d.com/2022.2/Documentation/Manual/performance-profiling-tools.html · https://developer.android.com/agi · https://developer.arm.com/tools-and-software/arm-performance-studio

Rules: profile a Development Build on the actual phone (editor numbers are meaningless for mobile); hunt per-frame GC allocations to zero in steady gameplay; check SRP Batcher compatibility in Frame Debugger, not by assumption.


---

## 6. Voxel meshing (only if voxel art/gameplay is chosen)

**Voxel only pays if destructible/buildable voxel terrain is core gameplay.** If the factory is machines/bots on a grid inside a bounded cube, low-poly prefabs + instancing/SRP Batcher are almost certainly cheaper, prettier and far less code: no remeshing, no chunk colliders, no atlas-tiling shader problems, free Asset Store models drop straight in. Voxel gets expensive when voxels are small/high-detail (exposed-face count explodes), edits are frequent (remesh + collider cooking per edit), transparent/emissive submeshes multiply passes, or per-vertex AO/lighting blocks greedy merges.

If voxel is chosen:

- **Chunk size:** 16³ rebuilds fast but many draw calls; 32³ fewer chunks, heavier remesh per edit. Worked example: 128×64×128 cube = 1,048,576 voxels ≈ 2 MB raw at 2 B/voxel. As 16³ chunks = 256 chunks = up to 256 opaque draws (+transparent/emissive) — too many. As 32³ = 32 chunks, each edit rescans 32,768 voxels. For a bounded cube start at **32³ or 16×32×16 columns**. https://www.gameunity.dev/2026/10/voxel-terrain-unity-vs-godot-4-generation.html
- **Face culling first, greedy second.** Emit only faces adjacent to air/transparent. Greedy merging is dramatic on flat surfaces (32×32 floor: 1,024 quads → 1) but much less on a cluttered factory floor, and breaks naive atlas UVs. Start culled; add greedy for opaque terrain/floors only if Profiler says vertex-bound. On the POCO, CPU remesh/collider cost likely bottlenecks before vertices in a bounded world. Greedy meshing cuts flat-surface triangles 80–99% vs per-voxel cubes; never instance individual terrain cubes. https://docs.mint.gg/guides/magicavoxel-and-voxel-art-to-game-ready-3d-guide
- **Meshing in Jobs/Burst:** two-pass (count faces → allocate exact → fill), `IJobParallelFor` over dirty chunks, snapshot chunk + 1-voxel border so jobs never touch neighbour data, version-stamp chunks and discard stale results, budget uploads (≤1–2 chunks or ~2 ms/frame). Use `Mesh.AllocateWritableMeshData` + `ApplyAndDisposeWritableMeshData`, reuse `Mesh` objects, `MeshUpdateFlags.DontRecalculateBounds` with manual bounds, UInt16 indices while verts <65,536. https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/mesh/applyanddisposewritablemeshdata
- **Vertex format:** pos(12)+normal(12)+uv(8)+colour/AO(4) = 36 B/vert → 100k verts = 3.6 MB. Drop tangents unless normal-mapped. Starting budget: <300–500k visible opaque verts, <100 chunk draws.
- **Colliders/picking:** never cook a `MeshCollider` per chunk rebuild. Grid DDA raycast for picking/placement; merged box runs or boxes only near player/bots for physics.
- **Texture array, not atlas:** greedy quads need UVs >1.0 (tiling); in an atlas that wraps into wrong tiles and mips bleed between tiles. A `Texture2DArray` (one layer per block face, layer index via UV.z or vertex attribute) wraps and mips correctly per-layer with zero bleeding. https://github.com/lostbeard/aubscraft/blob/HEAD/Research/voxel-performance-techniques-reference.md
- Either way, the item/machine/bot instancing pipeline (§1) is identical; voxel only changes how static terrain/structures render.

---

## 7. Textures, atlasing, compression

ASTC: every block is 128 bits. 1024×1024, no mips: 4×4 = 8 bpp ≈ 1.00 MiB · 5×5 = 5.12 bpp ≈ 657 KiB · 6×6 = 3.56 bpp ≈ 457 KiB · 8×8 = 2 bpp = 256 KiB · 12×12 = 0.89 bpp ≈ 116 KiB. Starting point: **6×6 general albedo, 4×4–5×5 UI/text/normals/hero, 8×8 low-frequency backgrounds.** https://dev.to/gamedevtoollab/astc-isnt-automatically-the-right-answer-mobile-texture-formats-for-unity-on-ios-and-android-4m5g

- **Mipmaps ON** for all 3D textures (+~33% memory, but aliasing + bandwidth win); OFF for UI and palette textures. 2048² ASTC 6×6 with mips ≈ 2.37 MB vs 21.3 MB RGBA32 — never ship uncompressed 2048s. https://toanlb.dev/en/posts/why-choose-astc-6x6-texture-block-compression-mobile/
- **Read/Write OFF** unless script samples the texture (CPU copy ~doubles memory). https://mobilegametools.com/texture-memory-calculator
- **Format strategy:** POCO (Mali, Vulkan/ES 3.1+) handles ASTC fine. For broad Play distribution, AAB + Texture Compression Targeting (ETC2 default + ASTC variant) is robust; ASTC-only is fine if min-spec is Vulkan/ES3.1 devices. Unsupported ASTC falls back to RGBA32 — memory blow-up, don't assume support.
- **Low-poly palette texture (recommended for NeoCube):** one 128²–256² palette/gradient atlas shared by every model, UVs parked on flat colour blocks → one material for the whole game, maximal batching/instancing, trivial memory. Point sampling, no mips (mips blend adjacent swatches), uncompressed fine at that size (256² RGBA32 = 256 KB). Vertex colours are the zero-texture alternative but need a shader that reads them (URP Lit ignores vertex colour by default). https://savedpixel.com/blog/texture-low-poly-game-assets-fast/
- **Voxel atlas sizing** (if atlasing despite §6): 16×16 tiles of 32 px = 512², ASTC 6×6 + mips ≈ 0.15 MB — trivial; but ASTC softens pixel art and bleeds at tile edges, so pixel-crisp voxel art wants a texture array or uncompressed 1024² (5.3 MB with mips, affordable). Non-voxel atlases: pad islands 8–16 px at 2048 with extruded edge colours. https://www.messypoly.com/learn/texture-atlas-3d-assets
- **Budget:** palette/low-poly art should keep resident textures <32 MB easily; cap individual textures at 2048, avoid 4096 (ASTC 6×6 + mips ≈ 9.5 MB each); anisotropic 2–4 for floors at grazing angles; override Max Size per platform (1024/512 for most props).

---

## 8. Addressables, app size, build settings

### Addressables vs direct references vs Resources

- **Don't adopt Addressables on day one** if the game is <200 MB with no DLC/live content. Direct Inspector/ScriptableObject references + additive scenes per dimension are simpler and iterate instantly. Adopt when you need per-dimension load/unload for memory, downloadable dimension packs, skins, or post-launch content updates. https://calculator-toolbox.com/apps/learn/unity/addressables/
- **Resources:** only a handful of tiny always-loaded bootstrap assets. Everything in `Resources/` ships in the binary and its index deserialises at startup; startup cost grows at least linearly with file count. https://docs.unity3d.com/2018.1/Documentation/Manual/BestPracticeUnderstandingPerformanceInUnity1.html
- **Misconception:** local Addressables do not shrink the build — bundles in StreamingAssets still ship, possibly slightly larger. Size drops only via remote/CDN or Play Asset Delivery. Group by dimension/lifecycle, not per-prefab; release every handle. https://toanlb.dev/en/posts/why-addressables-reduces-initial-build-size-mobile/
- **Play Asset Delivery (verify in Play Console at submission):** base module cap now 500 MB compressed download, but >200 MB triggers a mobile-data warning that costs installs — aim <150–200 MB initial regardless. Asset packs ≤1.5 GB each, install-time total ≤4 GB, fast-follow + on-demand ≤30 GB, max 100 packs. https://kapps.store/insights/google-play-app-bundle-aab-size-limits/ Unity PAD integration (`com.unity.addressables.android`) packs Addressables groups into asset packs; needs AAB + Split Application Binary or Texture Compression Targeting. https://docs.unity3d.com/Packages/com.unity.addressables.android@1.0/manual/build-for-pad.html
- With palette textures + low-poly, 50–120 MB initial download is realistic; PAD likely unnecessary for v1.

### IL2CPP vs Mono

- **Release: IL2CPP + ARM64 only.** ARM64 requires IL2CPP; Play requires 64-bit; dropping ARMv7 shrinks build and test matrix. Mono only for fast dev iteration (not Play-shippable for 64-bit). https://github.com/ramonbedin/mcp-game-deck/blob/HEAD/Plugin~/knowledge/06-mobile-optimization.md
- IL2CPP commonly cited 1.5–3× over Mono for managed code (workload-dependent; Burst jobs are native either way, so a Jobs-heavy sim gains less). Costs: much slower builds, larger binary. Use incremental C++ compilation cache; test IL2CPP builds regularly, not just at release.
- **Stripping:** Managed Stripping Medium default, High only after testing; Strip Engine Code ON. Stripping + reflection is the classic "works in Editor, null on device" bug — JSON/save and reflection-created types need `link.xml` / `[Preserve]`. https://docs.unity3d.com/2021.3/Documentation/Manual/ScriptingRestrictions.html
- **AOT limits:** no `System.Reflection.Emit`/JIT; some generic virtual/value-type combinations can throw `ExecutionEngineException` if no AOT code was generated — force instantiation where needed.
- API Compatibility: **.NET Standard 2.1** unless a free asset needs .NET Framework APIs.

### Android player settings (Unity 6)

- **Graphics API:** Auto tries Vulkan first, falls back GLES3.2/3.1/3.0; or set manually Vulkan → OpenGLES3, remove GLES2. Keep GLES fallback for driver-bug devices. https://docs.unity3d.com/6000.4/Documentation/Manual/class-PlayerSettingsAndroid.html
- **Multithreaded Rendering ON** (A/B test). Graphics Jobs is Vulkan-only/experimental — test, don't enable blindly.
- **Incremental GC ON**; default slice 3 ms, consider 1–2 ms at 60 fps if GC spikes show; can still fall back to full collection under memory pressure. https://docs.unity3d.com/kr/current/ScriptReference/Scripting.GarbageCollector-incrementalTimeSliceNanoseconds.html
- **Optimized Frame Pacing ON; Sustained Performance Mode OFF** initially (caps peak to avoid throttling — revisit if long-session throttling appears).
- **Startup:** tiny bootstrap scene 0, `LoadSceneAsync` the real scene, no `Resources.Load`/`WaitForCompletion`/heavy `Awake` on the startup path, warm up only needed shader variants, `DiagnosticsReporting.CallReportFullyDrawn` when actually interactive. https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/developing/optimization/optimize-application-startup
- **Min API:** Unity 6.3 supports Android 7.1 (API 25)+; min API 26–28 is a reasonable Vulkan/ASTC-era floor — confirm against target market. https://www.irurueta.com/graphics-games/unity/build-profiles-and-platforms.html

---

## 9. Pitfalls checklist

1. **"Enable GPU Instancing" checkbox doing nothing in URP** because SRP Batcher takes priority on MeshRenderers — instance from code or via GPU Resident Drawer (§1.1).
2. **MaterialPropertyBlock silently breaking SRP Batcher** (and excluding renderers from GPU Resident Drawer).
3. **511-instance surprise:** default `RenderMeshInstanced` cap is 511, not 1,023, without `assumeuniformscaling`.
4. **Unculled instanced batches:** one bounds for the whole batch; unchunked = off-screen items still vertex-processed. Chunk spatially, tight `worldBounds`.
5. **Shadow-pass multiplication:** every cascade redraws all casters; items/bots casting shadows can double-triple vertex cost. Hard shadows, 1 cascade, casters curated.
6. **Animator/SkinnedMeshRenderer per bot** — no instancing support, skinning dominates. Rigid-part instancing or VAT.
7. **Items as GameObjects / physics objects** — the classic factory-game death. Items are counts + render instances; no physics per belt item.
8. **Sim on render thread at 60 Hz** instead of 10–20 Hz tick + interpolation; jobs per machine instead of batched jobs; idle machines still ticking.
9. **Per-frame allocations** (LINQ, string concat, new arrays/lists in Update) → GC hitches. Zero steady-state GC; pool visuals; reuse buffers.
10. **Native-resolution rendering** on a 2712×1220 panel; HDR + depth/opaque textures + SMAA + soft shadows stacked "because it looked fine in Editor". Editor numbers mean nothing — profile on device.
11. **Cold-device benchmarking:** minute-1 FPS overstates sustained by ~30% on the POCO. Always soak 15–20 min.
12. **Transparent overdraw** (particles, glass, glow sprites stacked) — usually the real GPU killer on Mali, ahead of triangle count. Check Rendering Debugger overdraw view; keep average <~2.5×.
13. **Texture sins:** uncompressed/4096 textures, Read/Write on, mips off on 3D textures, ASTC assumed on unsupported devices (RGBA32 fallback).
14. **Voxel traps:** instanced terrain cubes instead of meshed chunks; MeshCollider per remesh; atlas UV tiling/bleed instead of texture array; greedy meshing before face culling.
15. **Build traps:** Mono/ARMv7 in release, stripping breaking reflection/save code, Addressables adopted for "size" (doesn't shrink local builds), Resources bloat slowing startup, IL2CPP only tested at release.
16. **120 fps targeting** on a 120 Hz panel without thermal budget; frame-rate oscillation without hysteresis; Optimized Frame Pacing + Adaptive Performance combined untested.

---

## 10. Concrete next steps for the prototype stress test

The current prototype (orbit/pinch/tap-place, stress buttons 100 / 500 / 1,000 / 2,500 / 5,000 items, FPS HUD) is the right instrument. Make it answer the load-bearing questions:

1. **Set the baseline correctly before measuring:** `Application.targetFrameRate = 60`, render scale 0.80, MSAA 2×, HDR/depth/opaque off, 1 directional light, 1024 hard shadows 1 cascade, items/bots not casting shadows, Optimized Frame Pacing on, Vulkan, IL2CPP ARM64 for the measured build (Mono numbers flatter CPU sim less than expected but build config must match release intent; note backend in results).
2. **HUD/logging upgrades:** smoothed FPS + frame ms (have it) plus p95/p99 frame time over rolling 5 s, CPU main/render ms and GPU ms if available (`FrameTimingManager`), batches/SetPass/tris (`UnityStats` or Profiler counters), render scale, and a **session timer** so minute-1 vs minute-15 numbers are distinguishable. Log one line per 5 s to a file for post-run comparison.
3. **Stress matrix on the POCO** (each step: 2 min settle, record p95; top step: full 15–20 min soak, case off, not charging, fixed brightness):
   - Items: 100 → 500 → 1,000 → 2,500 → 5,000 → (add) 8,000 visible instances, shader-animated.
   - Machines: fill the grid (e.g. 8×8 → larger test grid 16×16 = 256, then instanced machine-parts to ~1,000 instances) with shader animation on.
   - Bots (when available): 100 → 300 rigid-part bots.
   - Camera: worst-case zoomed-out view of the full cube + dimension backdrop; also zoomed-in Albion-style view. Record both.
4. **A/B toggles worth building into the prototype now** (cheap, decisive): render scale 1.0 / 0.85 / 0.80 / 0.70; shadows on/off and 1024 vs 2048; MSAA off/2×/4× vs FXAA; instanced items vs pooled GameObject items (quantifies the instancing win); Forward vs Forward+GPU Resident Drawer once machine count is realistic; packed-struct instances vs Matrix4x4 upload at 5,000.
5. **Pass criteria:** at 2,500–5,000 items + full machine grid, minutes 15–20: p95 frame ≤16.7 ms, GPU p95 ≤12–13 ms, CPU p95 ≤11–12 ms, batches ≤150, SetPass ≤50, no GC spikes in steady state, thermal status below severe. If 5,000 items fails but 2,500 passes comfortably, that's still a healthy design envelope — cap visible items by design (chunk culling, item LOD/merging at distance) rather than re-architecting.
6. **Decisions this test should lock:** (a) item instance ceiling for design; (b) render scale + AA default; (c) shadow config; (d) whether GPU Resident Drawer earns Forward+; (e) voxel vs low-poly cost evidence if a voxel-chunk test scene is added (one 32³ culled+greedy chunk field vs equivalent low-poly prefabs, same camera).
7. **Then:** build the sim core SoA + Burst tick behind the prototype visuals (machines sleeping, items-as-counts, shader belt motion) before adding gameplay breadth; add quality tiers + dynamic resolution; only then Albion controls + free joystick/inventory assets on top.

**Caveat:** several secondary sources are community guides (some very recent); Unity/Google/Arm-derived numbers (1,023/511 instance caps, ASTC bpp, PAD limits, Vulkan-first default, GC slice, thermal API) are the load-bearing ones — re-verify PAD limits in Play Console at submission, and validate every budget on the POCO itself.
