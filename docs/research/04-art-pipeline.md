# NeoCube Research 04 — Art Pipeline & Free Assets

Date: 2026-12-25. Scope: voxel vs low-poly vs chibi-bot, free tools, free Unity Asset Store + CC0 assets with licence verification, style coherence, optimisation, icon/store art. **Free assets only. Nothing downloaded/imported yet.** Prices/licences checked 2026-12-25 via listings and licence pages; re-verify at acquisition, as store prices change.

---

## Executive summary

1. **Recommended style: chunky low-poly geometry with chibi-bot proportions and a voxel-like grid/palette language — not true voxel meshes, not sculpted chibi.** Neo gets the big blank visor, short limbs, glowing cube backpack and readable silhouette, without sculpt → retopo → bake cost or voxel animation friction.
2. **Tools (all free):** Blockbench (Neo, bots, boxy machines; rigging + keyframe animation built in), Blender (alien nature, cleanup, decimation), MagicaVoxel only for fast concepts/static props. Mixamo for animations *only if* Neo's proportions pass its humanoid auto-rig test — test early, don't design around it.
3. **Best free asset base is CC0, not the Asset Store:** Kenney Factory Kit (140 assets: conveyors, pipes, robot arms, machines) + Nature/Space/UI kits are CC0, one cohesive style, zero redistribution worries. Quaternius Animated Robot (CC0 per pack page — check licence line, see risks) for worker bots.
4. **Asset Store free assets are commercially usable** under the Standard EULA (royalty-free, no attribution required), but raw files must never be redistributed — **keep them out of any public GitHub repo**. Extension Assets (joystick/inventory scripts) are per-seat, max 2 computers/seat.
5. **Coherence system:** strip every imported asset to geometry, re-colour from **one teal/orange palette atlas + one shared flat/stepped Shader Graph material**, unify with teal fog + split-tone grading, bloom only for emissives. This solves style *and* draw calls at once.
6. **Budgets:** ≤8 scene materials, 60–100 draw calls, 100k–250k visible tris, machines ≤800 tris typical, ASTC textures, GPU instancing for belts/items/repeated machines.

---

## 1. Style recommendation

### Production cost (solo dev, after first template asset; planning estimates)

| Asset | Voxel | Low-poly | Sculpted chibi |
|---|---|---|---|
| Simple machine | 20–60 min | 45–120 min | 2–6 hrs if sculpted |
| Tree/rock | 15–45 min | 30–90 min | 3–8 hrs |
| Worker bot (incl. rig/anim) | 3–9 hrs total | 2–5 hrs | 1–4 days |
| Neo v1 (incl. rig/basic clips) | 6–14 hrs total | 4–10 hrs | Days–weeks |
| Recolour variant | Minutes | 15–60 min | Hours–days |
| Learning curve | Hours | Blockbench days; Blender weeks | Months |

Voxel authoring is fastest for static props (additive cells, no UV/edge decisions: https://neta.art/blog/voxel-vs-low-poly-which-to-choose), but characters/machines must be split into rigid parts and rigged elsewhere, and diagonals become staircases — bad for alien nature. Sculpted chibi is the expensive route (professional stylised character + rig + basic animations is quoted at 3–4 weeks: https://www.creatuneagency.com/en/blog/commission-3d-game-character/). **"Chibi" is proportions, not a pipeline** — chunky low-poly primitives keep the appeal.

### Fit by element

| Element | Verdict |
|---|---|
| Machines/conveyors | Low-poly best (boxy + chamfers/pipes/diagonals, readable direction) |
| Worker bots | Low-poly chunky + rigid part hierarchy, procedural animation |
| Alien nature | Low-poly best (twisted trees/crystals contrast orthogonal factory) |
| Neo + backpack + pickaxe | Low-poly, chibi proportions, separate pivots |
| Small-screen / isometric readability | Chunky low-poly best; fine voxel detail turns to noise |

### Tools & licences

- **Blockbench** — free, GPL open source; models/animations belong to creator. Cuboid/mesh modelling + texture painting + bone rigging + keyframe animation in one app. Export FBX/DAE for Unity (ASCII FBX won't import into Blender — use DAE for that hop). https://blockbench.net/wiki/guides/export-formats/
- **Blender** — GPL, artwork is creator's sole property incl. commercial games. https://www.blender.org/about/license/ Rigify bundled but overkill here; simple custom armature / rigid hierarchy exports cleaner.
- **MagicaVoxel** — free to use for any project, credit appreciated, don't redistribute the software. https://ephtracy.github.io/mv_main.html OBJ export = static geometry; no rigging. Concepts/props only.
- **Mixamo** — free with Adobe ID, royalty-free commercial use incl. games; raw files must not be sold/shared standalone. Bipedal humanoids only; extreme chibi proportions, backpacks/props can break auto-rig. Upload Neo without accessories, attach in Unity. https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html

### Rigging/animation

- **Neo:** Humanoid rig only if Mixamo succeeds cleanly (retargeting benefit); otherwise Generic + hand-keyed idle/walk/mine/carry. Extra bones (backpack, antenna) aren't retargeted by Humanoid Avatar. https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/models/importing/fbximporter-rig
- **Bots/machines:** no skeletal rig needed — named transforms + procedural code animation (bob, arm swing, wheel spin, piston/drill cycles, conveyor UV scroll, backpack pulse). Cheapest and most "factory".
- **BlendShapes:** only for visor squash / backpack transform if wanted. Blank visor expressions = emissive texture swap, cheaper.
- **Sprite flipbooks:** FX only (warp particles, holograms, impact flashes), never characters under a rotatable isometric camera.

---

## 2. Free asset shortlist

Licence key: **Std EULA** = Standard Unity Asset Store EULA shown in listing. **Std EULA\*** = $0 verified, licence field not visible in crawled text — verify on live page before use (watch for Non-standard/Restricted). **CC0** = public domain, commercial use + redistribution OK, no attribution.

### 2.1 CC0 base (recommended foundation)

| Name | URL | Licence | Use | Caveats |
|---|---|---|---|---|
| Kenney Factory Kit (140 assets) | https://kenney.nl/assets/factory-kit | CC0 | **Core factory**: conveyors, pipes, robot arms, cranes, machines; animated pieces | FBX/GLB/OBJ; shared colormap — recolour teal/orange |
| Kenney Nature Kit | https://kenney.nl/assets/nature-kit | CC0 | Alien nature matching Factory style | Check scale vs other kits |
| Kenney Space / Modular Space / City Kit Industrial | https://kenney.nl/assets/space-kit · https://kenney.nl/assets/modular-space-kit · https://kenney.nl/assets/city-kit-industrial | CC0 | Cube interior, warp machinery, industrial buildings | — |
| Kenney UI Pack (+ Sci-Fi) | https://kenney.nl/assets/ui-pack | CC0 | Mobile UI chrome, 9-slice frames | Needs NeoCube skinning |
| Quaternius Animated Robot (14 anims) | https://quaternius.com/packs/animatedrobot.html | CC0 per pack page* | Worker bot idle/run/wave | *Some Quaternius packs moved to "QAL" licence in 2026 (commercial OK, no standalone redistribution, no attribution) — check + save licence line at download |
| Quaternius Sci-Fi Essentials / Modular Sci-Fi | https://quaternius.com/packs/scifiessentialskit.html | CC0 per pack page* | Robot enemies, crates, consoles | Free tier partial; skip paid Pro |
| Quaternius Stylized Nature MegaKit | https://quaternius.itch.io/stylized-nature-megakit | CC0 (standard) | 68 free nature models | Full 116 paid — skip |

Kenney licence: all assets CC0, attribution not required, commercial use free (https://godotlearning.com/blog/free-godot-assets-cc0 summarising Kenney support page). Poly Pizza / OpenGameArt are per-item licences (CC0/CC-BY/CC-BY-SA/GPL) — usable case-by-case with a credits file; avoid GPL/CC-BY-SA for a closed commercial game.

### 2.2 Unity Asset Store — systems (already decided)

| Name | URL | Price | Licence | Use | Caveats |
|---|---|---|---|---|---|
| Virtual Joystick Pack | https://assetstore.unity.com/packages/package/261317 | $0 | Std EULA* (Extension) | Albion-style joystick, 11 prefabs | No UI Toolkit; paid design packs are upsells |
| Smart Inventory System | https://assetstore.unity.com/packages/tools/game-toolkits/smart-inventory-system-394732 | $0 | Std EULA* (Extension) | Modular inventory/crafting/saves, full C# | Very new, no ratings; verify Unity version + third-party notices; may be over-engineered |

### 2.3 Unity Asset Store — characters & bots

| Name | URL | Price | Licence | Use | Caveats |
|---|---|---|---|---|---|
| Voxel Character Collection! | https://assetstore.unity.com/packages/3d/characters/voxel-character-collection-73842 | $0 | Std EULA* | 30 rigged voxel characters — prototype Neo/NPCs | Voxel look may clash with low-poly factory; URP only per listing |
| Robot Sphere | https://assetstore.unity.com/packages/slug/136226 | $0 | Std EULA* | Rolling companion/worker bot, on-brand | Animation/texture packs paid ($5/$4.99) — skip; 2020 vintage |
| Robot Hero: PBR HP Polyart | https://assetstore.unity.com/packages/3d/characters/robots/robot-hero-pbr-hp-polyart-106154 | $0 | Std EULA* | Humanoid worker bot, ~4.5k tris, 16 Mecanim anims | Re-tint PBR textures; modular pack paid |
| Animated Low Poly Robot Free | https://www.gameassetdeals.com/asset/318201/animated-low-poly-robot-free-stylized-sci-fi-character | $0 | Std EULA (summary) | Stylised robot, 11 anims, atlas variants, mobile-optimised | Sample of paid pack; verify licence on store page |
| Low poly combat drone | https://assetstore.unity.com/packages/package/82234 | $0 | Std EULA* | Flying harvester/scout, 1,362 tris | Downscale 2K textures to 512; recolour |
| Enemy Robots | https://assetstore.unity.com/packages/3d/characters/enemy-robots-134968 | $0 | Std EULA | Hostile dimension bots | 2018; check URP materials |
| FREE Low Poly Human – RPG Character | https://assetstore.unity.com/packages/package/219979 | $0 | Std EULA* | Base human for Neo re-skin | Fantasy armour; full pack $44.99 — skip |
| 3D Character Sci-Fi Robots Bundle | https://assetstore.unity.com/packages/package/227142 | $0 | Std EULA* | 4 rigged robots, variants | **High-poly** — decimate or avoid on mobile |

### 2.4 Unity Asset Store — nature, industrial, sky/UI/shader

| Name | URL | Price | Licence | Use | Caveats |
|---|---|---|---|---|---|
| Stylized Nature Environment Pack | https://assetstore.unity.com/packages/3d/environments/stylized-nature-environment-pack-low-poly-3d-assets-428248 | $0 | Std EULA* | 18 trees/rocks/foliage, single 512 atlas, instancing-friendly, 402 KB | No LODs/ratings; recolour palette to teal/orange |
| Low Poly Trees & Nature Pack (70) | https://assetstore.unity.com/packages/3d/vegetation/trees/low-poly-trees-nature-pack-70-props-325300 | $0 | Std EULA* | Bigger nature set, all seasons | Check tri/material counts |
| Free Low Poly Nature Forest | https://assetstore.unity.com/packages/slug/205742 | $0 | Std EULA (summary) | 34 assets, shared 256 texture, all pipelines | Teaser (34/2625); trees 1.5–1.9k tris — instance |
| Ultimate Nature – Starter | https://assetstore.unity.com/packages/package/176906 | $0 | Std EULA (summary) | 27 assets, rocks/cliffs/water | Unity 6+/URP only; full version $9.99 — skip |
| Industrial Props Kit | https://assetstore.unity.com/packages/3d/props/industrial/industrial-props-kit-84745 | $0 | Std EULA | Tanks, lights, scaffolding, cones | Some meshes huge (tank 25k tris) — decimate |
| Free Barrel Model Pack | https://assetstore.unity.com/packages/3d/props/industrial/free-barrel-model-pack-591 | $0 | Std EULA | 9 barrels, storage props | 2016; check URP scale/materials |
| Forklift (Nova Shade) | https://assetstore.unity.com/packages/3d/props/industrial/forklift-60960 | $0 | Std EULA | Hauler vehicle prop | Check tri count; different $4.99 Forklift exists — don't grab wrong one |
| Abandoned Factory (Lite) | https://assetstore.unity.com/packages/3d/props/industrial/abandoned-factory-lite-62597 | $0 | Std EULA* | Crane, barrels, vents, skyboxes | **508.9 MB realistic PBR** — cherry-pick only; full $35 skip |
| RPG Poly Pack – Lite | https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410 | $0 | Std EULA* | 90 flat-shaded props, cohesive filler | Fantasy flavour |
| Skybox Sampler: 9 Free Stylized Skies | https://www.gameassetdeals.com/asset/421274/skybox-sampler-9-free-stylized-skies | $0 | Std EULA (stated) | Teal nebula/alien skies, 512 faces | Sampler for paid collection |
| Stylized Skyboxes \| FREE | https://assetstore.unity.com/packages/package/302248 | $0 | Std EULA (summary) | 9 HDRI skies incl. galaxy/aurora | 63.6 MB 4K — downscale |
| Pixel UI Sci-Fi Free | https://assetstore.unity.com/packages/package/412096 | $0 | Std EULA* | Cyan sci-fi HUD, palette match | Pixel style may clash; verify Unity version |
| Toon Shader URP (free) | https://assetstore.unity.com/packages/package/318895 | $0 | Std EULA* | Toon/outline unification | Prefer own Shader Graph (see §3); check Unity 6 support |

**Excluded / not verified free:** GUI Mobile Hyper-Casual (only third-party re-upload sites — avoid), all paid upsells named above.

### 2.5 Licence rules that matter

Sources: https://unity.com/legal/as-terms (4 Dec 2024), https://support.unity.com/hc/en-us/articles/205623589-Can-I-use-assets-from-the-Asset-Store-in-my-commercial-game

- **Commercial use: yes**, royalty-free incl. IAP, modified + embedded in your game. **Attribution not required** (bundled third-party parts like fonts may still need notices).
- **No raw redistribution:** can't resell/share/sublicense asset files standalone, include them in an asset product, or ship a product users can extract them from. Must be incorporated with substantial original content, not a substantial portion of the product. → **Keep Asset Store files out of public GitHub** (private repo, licensees only). CC0 files are safe to commit.
- **Seats:** art/model assets = per-licensee, unlimited own computers, reuse across games OK. **Extension Assets (scripts/tools) = per seat, ≤2 computers/seat**, build servers exempt. Contractors need own licences.
- **Watch:** "Restricted Assets" = personal/non-commercial only; "Non-standard EULA" = provider terms instead. Read the licence line on every listing. No AI/ML training on store assets.

---

## 3. Style coherence system

1. **Lock palette first:** ≤32 colours — teal/cyan ramps, orange ramps, blue-grey neutrals, per-dimension accents. Hue-shifted ramps (shadows→blue, highlights→yellow), not black/white mixes. https://learn.sharebox.app/3d-modelling/2-2/
2. **One palette atlas** (256×256 plenty): every face UV snapped to a swatch/gradient strip ("Synty trick"). Whole game = one texture/material, batches everywhere; re-theme a dimension by swapping one PNG. Point/Nearest filtering + padding to avoid bleeding. https://polylusion.com/blog/low-poly-textures
3. **Asset intake rule:** strip materials/textures → flat normals (split edges; smooth only for characters/bots, consistently per category) → palette UVs in Blender → decimate to budget → LODGroup. Reject assets whose proportions don't match the chunky language — palette can't fix proportion clash.
4. **Shader:** own URP Shader Graph — 2-band stepped lighting (Smoothstep on NdotL), palette sample, vertex-colour AO multiply, emissive mask. SRP-Batcher compatible, near-free. Unity Toon Shader (Companion License, URP) exists but is anime-oriented/preview/heavier: https://docs.unity3d.com/Packages/com.unity.toonshader@0.13/manual/index.html — don't ship its sample assets.
5. **Outlines:** inverted hull doubles draw calls — only player/interactables. Fullscreen depth outline ~0.5 ms class, high tier only. Cheapest: palette value contrast + rim term + blob shadows.
6. **Unify with light/atmosphere:** one warm directional + teal hemisphere ambient + deep-teal distance fog matched to skybox (hides LOD pop). Split-tone grading (teal shadows/orange highlights) + vignette ≈ free. Bloom threshold >1.0, quarter downscale, few iterations — emissives only (warp core): https://docs.unity.cn/Packages/com.unity.render-pipelines.universal@15.0/manual/post-processing-bloom.html Avoid SSAO/DoF/motion blur/SSR on mobile.
7. **Material discipline: ≤8 scene materials** (palette opaque, emissive, transparent energy, character, terrain, particles, UI). New material needs justification; new colour needs a palette slot.
8. Vertex colours: use only as baked AO/tint multiply; palette atlas wins for re-theming dimensions.

---

## 4. Optimisation

Reference: POCO X6 Pro (Dimensity 8300 Ultra, Mali-G615) is upper-midrange — design for a weaker floor (Helio G99/Adreno 610 class), POCO runs High tier; render ~1080p scale, not native 2712×1220. https://www.gsmarena.com/xiaomi_poco_x6_pro-12717.php

| Metric | Budget (60 fps mid-range) |
|---|---|
| Draw calls | 60–100 target, ~150 ceiling; SetPass ≤30–50 |
| Visible tris/frame | 100k–250k |
| Machines | ≤800 tris typical (200 × 1,500 = 300k = over) |
| Belt/pipe tile | 12–200 tris, instanced |
| Bot / Neo / warp core | 500–2,000 / 2,000–8,000 / 2,000–5,000 |
| Realtime lights | 1 directional; emissive fakes the rest |

- **Batching order:** SRP Batcher on (cuts SetPass, not draw calls; MaterialPropertyBlock breaks it) → GPU instancing / `Graphics.RenderMeshInstanced` for belts, items, nodes, identical machines (no GameObject per item) → test Unity 6 GPU Resident Drawer (Forward+/Deferred+, MeshRenderer only, conflicts with static batching) → merge static platform chunks. One Sprite Atlas for all UI/icons.
- **LODs:** LODGroup per machine/bot type (100% / ~40% / ~15% / cull <1% screen). Free auto-LOD: UnityMeshSimplifier (MIT) https://github.com/Whinarn/UnityMeshSimplifier or Blender Decimate at intake. Check Unity 6 built-in Mesh LOD in exact editor version first.
- **Textures:** ASTC everywhere (6×6 default, 4×4 hero/UI, 8×8 props); palette atlas uncompressed/4×4; caps: props 512, terrain/skybox 1024. TexturePacker is paid (~$49.99; free tier non-commercial) — Unity Sprite Atlas is enough.
- **Mesh import:** compression Low/Medium, Read/Write off, Optimize Mesh Everything, 16-bit indices <65k verts. Shadows: one directional, tight distance, machines cast, items/belts don't. Minimise transparent overdraw (tile GPUs are bandwidth-bound).
- **Quality tiers:** Low = no bloom/post, blob shadows, render scale 0.75. High = bloom + grading + shadow light.

---

## 5. Icon & store art

- **Play store icon:** 512×512 PNG with alpha, ≤1024 KB, full square (Play adds mask/shadow). **Feature graphic:** 1024×500, no alpha, centred focal point. **Screenshots:** 2–8, export 1920×1080 / 1080×1920 (raw POCO 2712×1220 may fail aspect limits — verify in Play Console). https://lunchboxhands.com/blog/google-play-store-listing-graphics-sizes/
- **Adaptive icon:** 108×108 dp foreground + background layers; only centre 66 dp circle guaranteed visible — design cube within 61% of canvas; optional monochrome layer (Android 13+).
- **Icon design:** one silhouette — chunky isometric warp cube, dark teal hull, glowing orange core. No text, no scene. Test at 48/32 px, greyscale, circle mask. Render from the real 3D cube asset (2048² Unity shot, downscale, glow paint-over in Krita/GIMP — free) so store matches game.
- **Screenshots:** #1 sells the loop in one frame (cube + belts + bots, minimal UI); then warp moment, machine close-up, tech UI, alien dimension palette swap.
- **Fonts (OFL, commercial OK, include licence file):** Rajdhani (HUD/labels), Orbitron (logo/titles only), Exo 2/Oxanium (body), mono for counters. TMP SDF, subset glyphs.
- **UI icons:** Kenney UI/Sci-Fi (CC0) for chrome; game-icons.net (CC BY 3.0 — attribution per author required, keep a credits list) for resource/machine glyphs, recoloured to one style. One Sprite Atlas.

---

## 6. Pipeline steps

1. Lock palette (≤32) + palette atlas PNG + shared Shader Graph material **before** importing packs.
2. Prototype Neo in Blockbench (chibi proportions, separate pivots, backpack/pickaxe detached); Mixamo test immediately; fall back to Generic hand-keyed if it fails.
3. Acquire CC0 base (Kenney Factory/Nature/Space/UI, Quaternius robot) — save licence files with downloads. Add Asset Store freebies to account; verify licence line + $0 at acquisition; record in an asset register (name, URL, licence, date).
4. Intake every asset: strip materials → flat normals → palette UVs → decimate to budget → LODs → prefab with instancing flags. Reject proportion clashes.
5. Build machine kit from reusable parts (base, frame, pipe, tank, screen, drill, arm, conveyor straight/corner) in Blockbench; alien nature in Blender.
6. Procedural animation layer for bots/machines; conveyor UV scroll; emissive pulse for warp core.
7. Scene setup: fog/grading/bloom tiers, SRP Batcher, instanced item rendering, profiler budgets (≤100 batches, ≤250k tris) checked on POCO + weaker floor device.
8. Icon from real cube render + adaptive layers; store set (512 icon, 1024×500 feature, 4–8 screenshots); credits screen (CC BY attributions + OFL fonts + courtesy credits).

---

## 7. Risks

- **Licence drift:** store prices/licences change; several listings verified $0 but licence field not visible (Std EULA\*) — re-check live page before import. Quaternius CC0→QAL shift shows even "free forever" sources change terms; save licence text at download.
- **GitHub exposure:** committing raw Asset Store assets to a public repo breaches the EULA. Keep them gitignored/private; CC0 only in public source. (Aligns with current "don't push until told" rule.)
- **Style clash:** free packs span voxel/realistic PBR/fantasy/casual. Palette + flat shading fixes colour, not proportions — intake rejection discipline is essential, and realistic packs (Abandoned Factory 508 MB) are cherry-pick-only.
- **Old assets:** many free packs are 2016–2020, Built-in-pipeline era — expect URP material fixes, scale fixes, heavy meshes/textures needing decimation/downscale. Budget intake time per asset; "free" ≠ zero cost.
- **Mixamo dependency:** extreme chibi proportions may fail auto-rig; plan Generic fallback from day one.
- **Blockbench "Minecraft look":** mitigate with chamfers, diagonals, varied proportions, strong palette.
- **Performance creep:** factory counts grow with player builds — instancing architecture must make draw calls ~independent of machine count from the start; retrofitting is painful.
- **Upsell traps:** most free packs are teasers for paid full versions — free-only rule means accepting partial sets (e.g. 34/2625 nature assets) and filling gaps with CC0/own models.
- **Seat limits:** joystick/inventory Extension Assets are per-seat (≤2 computers) — fine solo, relevant if collaborators join.
