# Botobia

**Botobia** (bot + utopia) is a voxel-clay factory quest game for Android.
Build a factory inside a warp cube, craft gear for your bot squad, then
start quests into other dimensions to gather materials and fight for rare
parts — all to build a spaceship, part by part.

![Botobia furnace, Blender voxel-clay model](docs/images/furnace.jpg)

> Completely free. No ads, no in-app purchases, no Google Play.
> Distributed through GitHub Releases only, with an in-game updater.

## Download / update

Latest release: **v0.3.1 — Robust updater**

- Release page: https://github.com/iNeonyne/Botobia/releases/tag/v0.3.1
- APK: https://github.com/iNeonyne/Botobia/releases/download/v0.3.1/BotobiaPrototype.apk

1. Download the APK and install it (allow install from your browser/files
   app if Android asks). Installing over an older Botobia keeps your save.
2. After that, update in game: tap **Check Updates**. The updater reads
   [`releases/update-manifest.json`](releases/update-manifest.json),
   shows exact download sizes and changelog first, downloads only changed
   content packs when possible (small updates, often under a few KB),
   verifies SHA-256, and can pause/resume/retry or roll back a bad pack.
   Code updates download the full APK in game and open the installer.

## The game

- **Start screen** → Continue / New Game / Check Updates / Settings.
- **Factory hub:** a fixed cube factory. Furnace → plates, Ammo Press →
  ammo, Workshop/Bot Bay, Warp Core, conveyors, turrets. Upgrade machines
  in place; layout and production chains matter, ammo starvation is shown
  with the bottleneck named. No overclock magic button.
- **Factory crafts for the bots:** gear (pickaxes, cargo, armour, guns,
  welder tools, batteries, speed/shield modules), runes, potions, battle
  items, Vector Keys, warp charges, new bots — and spaceship parts.
- **Quests:** Start Quest → dimension select (locked dimensions need a
  crafted Vector Key) → warp out, gather, fight, extract back to the
  factory with your loot.
- **Squad:** 1 Gatherer + 3 escort bots. The Gatherer mines and hauls,
  weak and valuable; escorts protect it. Escort classes are fantasy:
  Knight, Mage, Cleric, Ranger, Alchemist — magic comes from dimension
  crystals (Ember fire, Storm lightning, Glass light, Fungal poison/heal,
  Void shadow), so the factory is part forge, part alchemy lab.
- **Combat direction:** turn-based fantasy battles in the open-world
  dimension; enemies target the Gatherer, factory-crafted gear/runes/
  potions decide fights. (Current prototype builds still use the earlier
  player-called wave slice while the turn-based squad is built.)
- **Campaign:** questbook chapters = spaceship parts. Different parts need
  resources from different dimensions, forcing dimension-hopping.
  Ages: Scrap → Mechanical → Steam/Brass → Electric → Digital → Quantum.
  No idle/offline timers, no greed/instability clock — active play only.
- **Art:** merged voxel-clay — voxel geometry, clay material, rounded
  edges, fingerprints, teal/orange/cream palette. Models in Blender,
  assembled in Unity. CC0 assets only where they fit the style, recoloured
  and reworked.

## Controls (landscape)

- **FACTORY / OUTSIDE** toggle: two screens, alerts tap-jump between them.
- Tap a bot, then tap a node / ruin / enemy / cube to give orders.
- Drag to pan, pinch to zoom (remembered per screen).
- Big buttons: Start Quest, Extract, Workshop, Recall All, Check Updates.

Target device: POCO X6 Pro 5G. HUD shows FPS / frame ms for testing.

## Roadmap

- **Phase 0 — Prototype (now):** factory hub, quest flow, bot expeditions,
  workshop upgrades, GitHub updater with small content packs.
- **Next:** turn-based fantasy squad combat (1 Gatherer + 3 escorts),
  Blender model set (factory first, then bots), UI polish.
- **Vertical slice:** Rust Flats polished, questbook + first ship part,
  escort classes, dimension hazards.
- **MVP:** ages to early Electric, six dimensions, ship parts 1–5.
- **Later:** Digital/Quantum ages, boss rival cubes, launch finale,
  Deep Vectors endgame, free content packs via the updater.

## Tech

- Unity 6 (6000.3.31f1), C#, Android ARM64 IL2CPP, landscape,
  minSdk 25 / targetSdk 36. Package `com.botobia.prototype`.
- Blender for models (GLB export), procedural voxel-clay textures in code.
- Updater: GitHub Releases + `releases/update-manifest.json` (schema v2,
  dev/stable channels), SHA-256 verified, staging + rollback, content
  packs hot-apply balance/quest/text without reinstalling.

## Repo structure

- `Assets/`, `Packages/`, `ProjectSettings/` — Unity project source.
- `docs/research/` — design, market, performance and questbook research.
- `docs/images/` — small preview renders.
- `releases/` — update manifest + release instructions
  ([`releases/README.md`](releases/README.md)).

Source and docs only in git: no APKs, no `Library/`/build output, no build
logs, no licence files, no tokens, no Unity Asset Store files. APKs and
content packs live in GitHub Releases.

## Licence

All rights reserved until a licence file is added. Third-party CC0/OFL
assets keep their own licences where used.
