# NeoCube — Questbook UX + Ship Visual (Track C)

*Design track C, 25 Dec 2026. Context: 3D voxel mobile factory game (Unity, Android portrait, Albion controls), cube factory warping between dimensions, completely free (no ads/IAP), CC0 Kenney placeholder art, voxel style, teal/orange palette. New user decision: **questbook with the goal to build a spaceship; different ship parts need resources from different dimensions, forcing dimension-hopping.***

*Builds on Track 03 (one objective always legible, dimension-card "Feeds:" line, verb+number+why quest text, retention by anticipation) and the master plan (48dp targets, never colour alone, UI scale 100/125/150%, reduce-motion). Ship part names/costs come from sibling tracks; this doc is deliberately part-name-agnostic — "Engine" is used as the running example.*

## Executive summary

**The ship is the questbook.** The single most important UX decision: the spaceship under construction is a physical object in the world — a voxel scaffold hovering docked above the cube in the Void hub, ghost-silhouette first, solid parts appearing as they are delivered. Tapping the ship (or its HUD chip) opens the questbook. This turns an abstract tech tree into a thing the player watches grow every session, which is the retention hook Track 03 calls "visible mastery" made literal.

**Questbook form: chapter tabs + vertical quest spine, not a free-form node graph.** FTB-style dependency graphs are a PC-mouse UI; on a portrait phone they become pinch-zoom spaghetti with tiny tap targets. NeoCube's structure is mostly linear anyway (ages → ship chapters), so present it as a **vertical path**: chapter header, quest nodes on a spine you scroll with one thumb, occasional side-branch nodes (optional contracts/alternate recipes) offset left/right of the spine. Dependencies are shown by the spine itself plus small "requires" chips on the detail sheet — never by crossing lines. A compact **ship-silhouette progress header** pinned at the top of the questbook shows the whole ship with completed parts filled teal, current part pulsing orange, future parts ghosted — the graph's "where am I" job done in one glanceable image.

**Everything points at the ship.** Pinned objective HUD = current ship quest. Dimension cards get a **"Needed for: Engine"** tag with the part's icon. Quest completion = the part physically flies/docks onto the ship in a short celebration. Notifications are rare, factual, and ship-framed ("Engine plating ready to install"), never nagging.

---

## 1. Where the ship lives (ship construction visual)

### 1.1 Placement: docked above the cube, in the Void hub

```
        (Void hub — calm, no timer)
              ╱‾‾‾‾‾‾‾‾╲
             │  SHIP    │   ← scaffold + ghost silhouette,
              ╲___▲____╱      parts solid as delivered
                  ║  docking spine / crane beam (cyan)
             ┌────╨────┐
             │  CUBE   │   ← factory inside, Neo walks here
             │ factory │
             └─────────┘
```

- The ship sits on a **docking spine above the cube**, nose-up or angled 3/4 view, sized ~1.5–2× the cube's width so it reads as the goal towering over the factory. In the Void hub the camera's default framing includes cube + lower ship; a slow idle bob/rotation (±2°, or static with reduce-motion) keeps it alive.
- **Why above, not beside:** portrait screen is tall — vertical stacking uses the aspect ratio instead of fighting it. It also reads instantly in screenshots/store art: cube below, ship above, beam between = the whole game in one image.
- **Ghost-first rendering:** the full ship silhouette is always visible as a translucent cyan voxel ghost (wireframe-ish emissive edges, very low alpha fill). Delivered parts render solid in age materials (rust → brass → copper/blue → white ceramic/orange → black glass/violet, per Track 03 age materials). The player always sees *how much ship is left* — anticipation, not a progress bar.
- **Scaffold grows with chapters:** early game only a keel frame + ghost; each chapter adds scaffold arms/crane. The scaffold itself is progress feedback before any part lands.
- **During dimension runs** the ship stays in the Void (it can't warp — that's the fiction: the cube scouts, the ship waits). Presence is maintained by (a) a small ship-silhouette chip in the HUD with current-part highlight, and (b) the warp-out "bank" moment briefly showing the cube returning under the ship. Do **not** render the full ship in dimensions: performance budget (master plan §5) and fiction both say no.

### 1.2 Part delivery moment (the celebration, in-world)

When a ship-part quest's delivery is submitted in the Void:

1. Camera eases out/up (≤1.2s, skippable by tap; static cut with reduce-motion).
2. The part — a chunky voxel assembly, built by bots on a crane platform beside the cube — lifts on the cyan beam, bots riding/escorting it (rigid-part animation, no skeletal rigs needed).
3. Part docks with a soft thunk + ring of teal particles + brief emissive flash along its seams; ghost section turns solid.
4. Ship does a tiny celebratory systems test appropriate to the part (engine test-fire puff, lights sweep, antenna ping) — 1–2 seconds, never a cutscene the player must watch twice. First install of each chapter gets the full version; repeat sub-parts get the short version.
5. Questbook chapter node stamps complete; next quest pins automatically with its "why".

Total: ≤4s, tap-to-skip, never during a dimension run (deliveries only submit in the Void — consistent with Track 03's "submitting is the check-in's spend moment").

### 1.3 Tapping the ship

Tap ship (generous invisible tap volume, ≥48dp equivalent) → questbook opens to current chapter. Long-press/hover (build mode) → ship status sheet: parts complete x/y, current part, next three parts with their dimension sources. The ship is a button, but never the *only* way in — HUD chip and pause menu duplicate it (accessibility + discoverability).

---

## 2. Questbook screen (portrait phone)

### 2.1 Layout: header silhouette + chapter tabs + vertical spine + detail sheet

```
┌──────────────────────────────┐
│  ✕   QUESTBOOK — BUILD THE   │
│       STARSHIP        7/24 ▓ │
│ ┌──────────────────────────┐ │
│ │   [ship silhouette]      │ │  ← pinned header: solid=done (teal),
│ │  keel▓ hull▓ ENGINE◐ ░░  │ │    pulsing=current (orange), ghost=future
│ └──────────────────────────┘ │
│ [Keel][Hull][ENGINE][Nav][…] │  ← chapter tabs, horizontal scroll,
│                              │    current chapter centred, lock icons
│        ●─ Smelt 20 Iron ✓    │  ← spine: completed node (filled, check)
│        │                     │
│        ●─ Build Assembler ✓  │
│        │                     │
│      ◐─┼─ ENGINE PLATING     │  ← current node: larger, orange pulse,
│        │   14/20 plates      │    progress inline, tap = detail sheet
│        │                     │
│        ○─ Motor ×4           │  ← future node: ghost, costs visible
│        │  ╲                  │
│        ○   ◇ Optional: …     │  ← side branch: optional contract,
│        │                     │    diamond shape, off-spine
│        ○─ 🔒 Warp Coil       │  ← locked: silhouette + unlock condition
│ [ 📌 Pin ]   [ Warp to source ]│ ← sticky action bar for selected quest
└──────────────────────────────┘
```

### 2.2 Why spine, not graph — and what we keep from graphs

| FTB-style node graph | Vertical spine (chosen) |
|---|---|
| Pinch/pan to navigate; nodes <48dp at readable zoom | One-thumb scroll; every node ≥56dp tall row |
| Crossing dependency lines unreadable at phone width | Linear spine *is* the dependency; branches offset, no lines cross |
| Shows whole tree at once (PC strength) | Silhouette header shows whole-ship progress at once |
| Free-form exploration of tech | Guided path fits ages/chapters; choice lives in dimension cards + optional branches |

Kept from graphs: node states (done/current/available/locked/optional) with **shape + icon + colour** coding (● filled+check, ◐ half+pulse, ○ hollow, 🔒/silhouette, ◇ diamond), dependency info on the detail sheet ("Requires: Assembler · Unlocks: Motor quest, Storm Reef"), and the satisfaction of a path filling in behind you.

### 2.3 Chapter tabs

- One tab per ship chapter (keel, hull, engine, navigation, life support, warp drive… — final list from sibling tracks), roughly mapping to ages so chapter completion ≈ age/Vector moment. Tab shows chapter icon + mini progress (e.g. 3/5) + state colour.
- Horizontal scroll, current chapter auto-centred on open; completed chapters collapse to a check; future chapters show part silhouette + "Needs: Electric age" — visible, not hidden (Track 03: sequenced, not hidden).
- Chapters are **not** hard-locked in a row if design allows parallel parts; if two chapters are available, both tabs pulse and the player chooses which part to pin. The spine shows one chapter at a time to stay readable.

### 2.4 Quest detail sheet (tap a node → bottom sheet, thumb-reachable)

```
┌──────────────────────────────┐
│ ENGINE PLATING          ◐    │
│ "Armour the engine —        │
│  unlocks Motor quest"        │  ← verb + number + why (Track 03)
│                              │
│  ▓▓▓▓▓▓▓░░░  14/20           │
│  Iron Plate    14/20  2.1/min│  ← have/need + current rate + ETA
│  Brass Plate    6/6 ✓        │    bottleneck named in orange text+icon
│  ⚠ Bottleneck: Iron Plate    │
│                              │
│  Source: Copper Graveyard    │  ← where the missing resource lives
│  [📌 Pin objective]          │
│  [🚀 Warp: Copper Graveyard] │  ← one tap from quest to dimension card
│  Requires: Assembler         │
│  Unlocks: Motor ×4, Storm Reef│
└──────────────────────────────┘
```

- Bottom sheet (not full-screen page): questbook context stays visible above; swipe-down or ✕ to dismiss; all actions in lower half for one-thumb use.
- Every quest answers four questions without leaving the sheet: **what, how much (have/need/rate/ETA), where from, what it unlocks.** The Warp button deep-links to that dimension's card pre-selected — quest → dimension in two taps total.
- "Pin" sets the HUD objective; only one pinned at a time (Track 03 pillar 3). Pinning a future quest is allowed (planning), HUD then shows it greyed with its blocker named.

### 2.5 Quest types on the spine

Reuse Track 03's rotation (Gather / Build / Automate / Explore / Deploy / Deliver / Optimise / Choose) with ship framing: most nodes are sub-steps (gather/build/automate), the chapter-final node is always **Deliver + Install part** (the celebration in §1.2). Optional branches (◇) are contracts/alternate recipes — visually distinct, never blocking the spine, rewards never exclusive progression components.

---

## 3. Pinned objective HUD (in-world)

```
┌──────────────────────────────┐
│ ◐ ENGINE PLATING  14/20  🚀  │ ← top-left chip: part icon, quest,
│   Iron Plate ⚠ bottleneck    │   progress, ship chip (tap=questbook)
│                              │
│           [3D world]         │
│                              │
│  (joystick)      [Mine]      │ ← Albion controls unchanged;
│                  [Build]     │   quest chip never covers right-side
│                  [Warp]      │   action buttons or joystick zone
└──────────────────────────────┘
```

- **One objective, always** (Track 03): part icon + quest name + progress fraction; second line only if there's a bottleneck or next action ("Warp to Copper Graveyard" / "Iron Plate bottleneck"). Two lines max; tap chip → quest detail sheet (same sheet as §2.4).
- Progress ticks animate in place (counter rolls, tiny teal flash) — completion feedback without popups. On quest completion in-world: chip morphs to next quest with a check stamp; if it was a part delivery ready to install, chip becomes orange "🚀 Engine Plating ready — return to Void to install" (install only in Void, §1.2).
- Instability meter and quest chip must never compete: instability is a top-centre arc/bar during runs; quest chip stays top-left, smaller during runs. In the Void, quest chip can expand slightly (no instability UI).
- Chip respects UI scale settings and safe areas; text never below ~14sp at 100% scale; icon+text, never colour alone.

---

## 4. Dimension cards: "Needed for: Engine" tags

Extends Track 03's mandatory "Feeds:" line with ship-part tagging — the dimension-hopping engine of the whole design:

```
┌──────────────────────────────┐
│ COPPER GRAVEYARD    ☀ Heat   │
│ Copper ●●●  Scrap ●○○        │
│ Smelters +30% · 10 min       │
│ ┌──────────────────────────┐ │
│ │ 🚀 NEEDED FOR: ENGINE    │ │ ← orange tag, part icon + name,
│ │    Iron Plate 14/20      │ │    exact missing amount for pinned quest
│ └──────────────────────────┘ │
│ Warp cost: 1 charge   [WARP] │
└──────────────────────────────┘
```

Rules:
- **Tag priority:** if the dimension sources the pinned quest's missing resource → orange "NEEDED FOR: <PART>" tag with have/need. Else if it sources any available quest → teal "Feeds: <quest>" line (Track 03). Else "Stockpile value: High/Med" — never blank.
- At most **one** ship tag per card (the pinned quest wins) — multiple tags = no signal. Other uses listed in card detail on tap.
- Of the 3 cards offered, **at least one should source the pinned quest** whenever possible (planning over RNG, Track 03); if none can (locked tier), the card area says so honestly: "Engine plating needs Storm Reef — unlocks with Vector II" with progress toward it. Never silently offer three useless cards.
- Part icon is consistent everywhere: questbook tab, spine node, HUD chip, dimension tag, ship silhouette highlight — one icon per part, learned once.
- Locked dimensions show the part they will feed ("🔒 Storm Reef — feeds: Warp Coil") so future hopping is anticipated, not surprising.

---

## 5. Celebration & feedback (without nagging)

| Moment | Feedback | Duration / skip |
|---|---|---|
| Sub-quest complete | HUD chip check-stamp + soft chime + counter roll to next quest | <1s, non-modal |
| Part ready to install | Orange HUD chip + ship scaffold beacon light in Void; **no popup** | Persistent until installed, dismissible chip |
| Part installed | In-world docking sequence (§1.2) + chapter node stamp + silhouette fills | ≤4s, tap-skip |
| Chapter complete | Ship systems test + new dimension cards announced in questbook + scaffold upgrade | ≤5s, tap-skip |
| Ship complete (finale) | Launch sequence — the game's ending; then Deep Vectors/endless framing | Full moment, earned |

- **No modal reward popups** for routine quests; auto-claim sub-quests (Track 03), manual "Install" tap only where the tap *is* the satisfaction (part delivery).
- Sound: one soft chime family, pitch rising with quest tier; mute + reduce-motion respected; haptics optional, off by default on completion ticks, light thump on part dock (toggleable).
- Welcome-back card gains one ship line when relevant ("Engine plating materials ready to install") inside the existing one-card rule — never a second card.

## 6. Notifications (push + in-game)

Aligned with Track 03 retention ethics (anticipation, not loss; max 1 opt-in factual push/day):

- **In-game:** questbook tab badge = count of *installable parts* only (not every completable sub-quest — badge inflation trains ignoring). Ship chip pulses once on becoming installable, then rests.
- **Push (opt-in, ≤1/day, positive/factual):** only ship-framed milestones the player queued: "🚀 Engine plating ready to install" / "Stasis cap reached — 1,240 plates banked for the Hull". Never "your factory misses you", never streak/expiry framing, quiet hours respected, one toggle kills all.
- **No notifications for:** sub-quest completion, dimension rotation, optional contracts expiring (they don't expire punitively), anything while the app is foregrounded beyond the HUD chip.

## 7. Accessibility

- **Tap targets:** spine rows ≥56dp tall, tabs ≥48dp, HUD chip ≥48dp tall, detail-sheet buttons ≥52dp; ship tap volume generous with HUD-chip duplicate path.
- **Colour + icon + shape + text:** node states differ by shape/fill/check/lock, not hue alone; part identity by icon+name; bottleneck by ⚠+text, not orange alone; teal/orange palette checked for deuteranopia separation (teal vs orange is comparatively safe, but never rely on it solo). Contrast ≥4.5:1 for text (master plan §6).
- **Text & scale:** UI scale 100/125/150% reflows spine rows (progress moves below title at 150%, never truncates numbers); quest text verb+number+why, ≤12-word prompts; numbers always have units/icons.
- **Motion:** reduce-motion = static ship, cut instead of camera moves, no pulsing (steady highlight + icon instead), particle counts halved/off.
- **One-handed:** questbook scroll, detail sheet, pin/warp actions all in lower 2/3; chapter tabs reachable by swipe anywhere on header; back gesture = close sheet → close questbook, never exits game.
- **Cognitive:** one pinned objective; detail sheet answers what/how much/where/unlocks; "Warp to source" removes memory burden; locked content shows exact unlock condition.

## 8. Implementation notes (cheap, fits budgets)

- Questbook is data-driven from the same definition registry (stable IDs `quest.…`, `ship_part.…`); spine order = authored chapter lists, branches flagged optional — no graph layout algorithm needed.
- Ship = authored voxel part models (rigid parts, palette material, ≤8 scene materials) + ghost variant (same meshes, ghost material) + scaffold set. Parts toggle ghost→solid; delivery animation = transform lerp + particles. Ship renders only in Void hub scene state; HUD chip is a 2D icon. Negligible perf cost vs master plan §5 budgets.
- Placeholder art: Kenney CC0 space kits (staged) can greybox scaffold/crane/ship parts until voxel models land; part icons from game-icons.net (CC BY, credits) or simple voxel renders of the part itself — rendered part thumbnails are the most legible option and free.
- Save state: quest states + pinned quest ID + installed parts in the versioned envelope (master plan §6); quest definitions versioned so content updates can insert optional branches without breaking spines.

## 9. Open questions for sibling tracks / Neonyne

1. Chapter/part list and count (this doc assumes ~6 chapters, ~24 quests; silhouette header works 4–8 chapters).
2. Does the ship get a name the player chooses? (Cheap, high attachment — recommend yes, at keel install.)
3. Finale: launch = ending + Deep Vectors continue, or ship becomes a second warp platform? (UX supports either; silhouette header becomes "voyage log" post-launch.)
4. Parallel chapters (choose part order) vs strict sequence — tabs support both; design call.

---

*Sources: Track 03 quest/objective, dimension-card, session, retention and voxel sections; master plan §§2–3, 5–6 (budgets, accessibility, save). FTB Quests graph model via Track 03 citations. No new external research required for this UX track.*
