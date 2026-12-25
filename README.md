# NeoCube — new-design prototype v0.3

Small Unity 6 prototype to test **controls and performance** on a phone
(target: POCO X6 Pro 5G), reflecting the locked design: voxel art,
Albion-style controls, questbook → build a spaceship, dimensions unlocked
by crafting Vector Keys. No tower defence, no greed/instability, no idle.

- Package `com.neocube.unity`, version 0.3 (code 3), landscape, ARM64 IL2CPP,
  minSdk 25, targetSdk 36, debug-signed, no internet permission.
- Editor: Unity 6000.3.31f1 (Unity 6.3 LTS) + Android Build Support.
- All art is code-generated voxel-cube primitives (teal/cyan + orange).
  CC0 Kenney kits are staged at `~/workspace/neocube-assets/cc0/` for later;
  not imported in this slice (zero-friction rule).

## Controls (test these)

- **Left joystick** (floating, deadzone, smooth accel): move Neo — the ONLY movement.
  Camera-relative: up = away/up-screen, right = right-screen (v0.3 mirror fix).
- **Tap-to-move removed** (v0.3, device feedback). Tap a rock in range or
  **Mine** button: mine it. Out of range: walk closer first.
- **Pinch**: zoom. Camera follows smoothly.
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
- `backup-old/NeoCubePrototype.cs.txt` — old performance prototype (retired).

## Build (headless)

```bash
~/workspace/unity-toolchain/editors/6000.3.31f1/Editor/Unity -batchmode -quit -nographics \
  -projectPath ~/workspace/neocube-unity \
  -executeMethod NeoCubeBuild.BuildAndroidCommandLine \
  -buildOutput ~/workspace/your_files/NeoCubeUnity.apk \
  -logFile ~/workspace/neocube-unity/build.log
```

Licence: Unity Personal via signed-in Unity ID (Hub/CLI). Never share
your Unity password in chat.

## Changelog

- **v0.3** — Removed tap-to-move (joystick-only movement); fixed mirrored
  joystick (camera-relative movement: up = away from camera). Tap/Mine
  only interact in range. Performance unchanged (good on POCO X6 Pro).
- **v0.2** — New-design slice: landscape voxel cube, joystick/tap controls,
  questbook + ship scaffold, Ember Key warp, stress test HUD.

## Botobia

This project is becoming **Botobia** (bot + utopia): clay-diorama top-down
factory, bots sent outside for materials/parts, factory itself fights.
Distribution is **GitHub only** (no Google Play) — see
[`releases/README.md`](releases/README.md) for update instructions.
Repo name stays `NeoCube` for now; rename later if needed (GitHub redirects).
Licence: not yet chosen — all rights reserved until a licence file is added.
