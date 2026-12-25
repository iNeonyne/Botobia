# NeoCube

A mobile factory game inside a cube that warps between dimensions to harvest resources. Voxel art, Albion-style controls, questbook with the overarching goal of building a spaceship. Dimensions are unlocked by crafting Vector Keys. **Completely free — no ads, no IAP.**

This private repo is a source mirror (not CI). Design/research docs live in [`docs/research/`](docs/research/). Placeholder art direction: CC0 Kenney kits, recoloured toward voxel style (not yet imported in this slice; current art is code-generated voxel primitives).

## New-design prototype v0.2

Small Unity 6 prototype to test **controls and performance** on a phone
(target: POCO X6 Pro 5G), reflecting the locked design: voxel art,
Albion-style controls, questbook → build a spaceship, dimensions unlocked
by crafting Vector Keys. No tower defence, no greed/instability, no idle.

- Package `com.neocube.unity`, version 0.2 (code 2), landscape, ARM64 IL2CPP,
  minSdk 25, targetSdk 36, debug-signed, no internet permission.
- Editor: Unity 6000.3.31f1 (Unity 6.3 LTS) + Android Build Support.
- All art is code-generated voxel-cube primitives (teal/cyan + orange).
  CC0 Kenney kits are staged locally for later; not imported in this slice.

## Controls (test these)

- **Left joystick** (floating, deadzone, smooth accel): move Neo.
- **Tap ground**: walk there (cyan marker). **Tap a rock**: walk + auto-mine.
- **⛏ Mine** button: mine nearest node. **Pinch**: zoom. Camera follows smoothly.
- Right buttons: Craft / Build / Quests / Warp (big touch targets).

## Playable loop (~5–10 min)

Mine Iron/Copper → build Extractor (auto-ore) + Smelter (plates) →
craft **Ember Key** → Warp (1 Warp Charge) to **Ember Hollow** →
harvest Ember Crystals → return free → install ship parts
(Keel & Hull → Cargo Hold → Life Support) from the Questbook.
Ship scaffold with ghost parts is docked north of the cube.
10 quests, pinned objective in HUD. Session only, no save.

## Performance test

HUD shows FPS, frame ms, worst ms (2 s window), item/machine counts.
Stress row spawns **500 / 1k / 2.5k / 5k** GPU-instanced items orbiting
the cube — walk, mine and pinch at each level and note where FPS drops.

## Project layout

- `Assets/Scripts/NeoCubeGame.cs` — the whole prototype.
- `Assets/Editor/NeoCubeBuild.cs` — scene creation + Android build.

## Build (headless)

```bash
<Unity>/Editor/Unity -batchmode -quit -nographics \
  -projectPath <path-to-this-repo> \
  -executeMethod NeoCubeBuild.BuildAndroidCommandLine \
  -buildOutput <output>/NeoCubeUnity.apk \
  -logFile <output>/build.log
```

Licence: Unity Personal via signed-in Unity ID (Hub/CLI). Never share
your Unity password in chat.

## Changelog

### v0.2 — prototype APK built (2026-12-25)
- Landscape controls + performance slice for POCO X6 Pro: floating joystick,
  tap-to-move/mine, pinch zoom, right-side action buttons.
- Playable loop: mine → Extractor/Smelter → craft Ember Key → warp to
  Ember Hollow → harvest → return free → install ship parts via questbook.
- Stress test 500/1k/2.5k/5k GPU-instanced items with FPS/frame-ms HUD.
- APK: `com.neocube.unity` v0.2 (code 2), ARM64 IL2CPP, minSdk 25,
  targetSdk 36, debug-signed, no internet permission. APK not in repo.
