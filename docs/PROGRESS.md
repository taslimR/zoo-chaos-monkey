# Monkey Prank in the Zoo — Progress

**Engine:** Unity 6 LTS `6000.0.85f2` (URP 17.0.4)
**Target:** Android 8.0+ (API 26), ARM64, IL2CPP, landscape, offline-first
**Scope built:** Phases 0–4, P0 + P1 scope only

## Phase status

| Phase | Focus | Status |
| --- | --- | --- |
| 0 | Foundation: project, packages, services, save, input, scene/scene flow | ✅ Complete |
| 1 | Player and controls: monkey locomotion, third-person camera, touch controls | ✅ Complete |
| 2 | Pranks: 10 prank types, interaction, effects, combo + chaos meter, coins | ✅ Complete |
| 3 | AI and stealth: keeper/visitor AI, vision, hearing, suspicion, catch/respawn, hiding | ✅ Complete |
| 4 | Levels and progression: 12 data-driven levels, objectives, stars, unlocks, menus, HUD | ✅ Complete |

Phases 5+ (real ad/billing/analytics SDKs, live-ops, and content beyond level 12)
are intentionally **not** implemented in this milestone. Store submission itself
is a Play Console step: the signed AAB, listing art, screenshots, privacy policy,
and declaration answers are prepared in the project; the remaining work is
Console-side upload and review.

## Product decisions and brand transition (5 December 2026; audience updated 6 December 2026)

- Consumer brand replaced with **Monkey Prank in the Zoo**; the publisher name is
  **Monkey Prank Studio**. Internal identifiers — the C# namespace, resource
  paths, package ID `com.zoochaos.monkeyprank`, and save schema — are unchanged.
- Monetization decision: **rewarded ads + capped interstitials**, to be
  implemented later behind `IAdService`.
- Audience decision: **general (13+)**, not child-directed, so Google Play
  Families policy does not apply. The later ad release follows general-audience
  rules with the platform consent flow where required, plus updated
  privacy/Data safety/store copy.
- Updated: menu and HUD wordmark, 3D signage, quit copy, feature graphic,
  `01_main_menu.png`, `02_entrance_plaza.png`, privacy/support pages, Play
  Console notes, and the professionalization audit.
- Verification after the transition: **208/208 EditMode**, **32/32 PlayMode**.

## 1.2.0 release train (9 December 2026)

- Version `1.2.0`, Android version code `3`, package `com.zoochaos.monkeyprank`.
  `ReleaseInfo` and `ProjectSettings.asset` are in sync and
  `ReleaseReadinessTests` guards the pair.
- Neutral in-app review prompt: shown at most once per profile, only after a
  **3-star clear of level 3**, never during a Daily Challenge, with no reward and
  no 1–4 star gate. `ReviewPromptRules` is the single eligibility source; the
  card offers **RATE THE GAME** (store listing) and **NOT NOW**.
- Accessibility: **TEXT SIZE** (1.15×, floor `UITheme.MinReadableFont = 14`),
  **COLOR BLIND** cues (cross marks on spent hearts and an earned-star check),
  plus the existing REDUCE MOTION and left-handed controls. Every runtime label
  carries `TextScaleTag`; every button carries an `AccessibilityLabel` semantic
  name for a future screen-reader bridge.
- Save schema **7** adds `reviewPromptShown`, `largeText`, and `colorBlindSafe`
  with an additive migration from 6 and earlier; package ID, namespace, stars,
  objectives, and existing balances are untouched.
- Ads remain **disabled**: ad unit IDs are empty, the release path resolves
  `StubAdService`, and the 1.2.0 AAB was built with no production IDs in source
  control. Ads stay off until the release owner signs off signing, physical
  device validation, privacy, consent UX, Play Console declarations, and policy
  review.
- Verification: **288/288 EditMode** and **42/42 PlayMode**. Signed AAB and APK
  built from this tree; SHA-256 and size recorded in `RELEASE_BUILD.md`.

## What exists

- 79 runtime C# files under `Assets/_Project/Scripts` split across Core, Player,
  Camera, Pranks, AI, Levels, UI, Audio, SaveSystem, and Art namespaces.
- A cached procedural mesh kit (`Levels/ShapeKit.cs`) supplies rounded boxes,
  lathes, limbs, spheres, foliage blobs, cones, and discs to the whole art pass.
- 6 editor tools under `Assets/_Project/Editor` that generate every asset, input
  map, and scene from code (no hand-authored YAML), apply the store icons, and
  guard release builds.
- 16 scenes: `Boot`, `MainMenu`, 12 levels, and 2 sandbox scenes, all generated at
  `Assets/_Project/Scenes`.
- 10 prank ScriptableObjects, 12 level ScriptableObjects, plus config and database
  assets under `Assets/_Project/Resources/ZooChaos`.

## Art and presentation pass

A post-phase-4 presentation pass replaced the flat primitive look while keeping
every asset runtime-generated:

- `ShapeKit` builds and caches rounded boxes, lathes, tapered limbs, spheres,
  foliage blobs, cones, and discs. Mesh sampling is deterministic so EditMode
  tests can assert exact sizes, normals, and winding.
- `PropFactory` rebuilt the zoo kit around it: layered trees and palms, rounded
  benches, lathed barrels/fountains/topiary/planters/bins, a gabled booth, glass
  tanks with water and plants, animal silhouettes, a fruit cart, banners, flower
  patches, and path stones.
- `MonkeyVisual` rebuilt the hero with a fur/skin split, layered face, eyelids,
  bent limbs, a tapered tube tail, overlapping shape overlaps at neck/shoulder/knee
  joints, bridging geometry (neck cylinder, elbow/knee caps), and a full animation
  set. Key overlaps:
  * Head overlaps body (y=0.38..0.88) with a neck cylinder bridge that hides the
    seam where two separate meshes meet.
  * Shoulder sphere overlaps upper arm base (0.02 units) and has an elbow cap.
  * Thigh sphere overlaps knee joint base with a knee cap.
  * Finger spheres overlap the palm base; thumb overlaps similarly.
  All adjacent pieces use consistent material smoothness values from
  `MaterialLibrary`.
- `NpcVisual` rebuilt keepers and visitors with tapered shirts, belts, collars,
  shoes, faces, and deterministic headwear/backpack variants.
- `LevelBuilder` and `MenuDiorama` use a warm key sun plus cool fill, trilight
  ambient, and linear fog; the entrance gained path curbs, plaza stones, gate
  planters, a promo banner, litter bins, and a distant tree/hill backdrop.
- Scene geometry is built at runtime, so no scene YAML was regenerated for this
  pass; existing scene and gameplay APIs are unchanged.

- **Edge-polishing**: All shape transitions (head/neck, shoulder/arm, hip/leg,
  fingers/palm) now have small intentional overlaps (0.01–0.03 units) and/or
  bridging geometry (neck cylinder, elbow/knee caps) to eliminate visible seams
  between separate mesh primitives. Material smoothness is consistent across
  adjacent pieces so shading blends smoothly across joint boundaries.

## Release build fix (blank brown screen)

The first Android release opened to an empty brown frame because every material is
created at runtime and no serialized build asset referenced the URP shaders. Unity
stripped `Universal Render Pipeline/Lit` and `Universal Render Pipeline/Unlit`, so
`Shader.Find` returned `null` on device, `new Material(null)` failed, and the menu
aborted before creating its UI.

- `Resources/ZooChaos/ShaderReferences.asset` now stores the four shader handles.
- `Resources/ZooChaos/ShaderTemplates/*.mat` are serialized template materials.
  They keep the shaders and the exact variants the runtime materials use without
  adding the shaders to Always Included Shaders (which compiled ~24,000 particle
  variants and stalled the build).
- `MaterialLibrary` clones the templates, falls back to `Shader.Find`, then to
  `Hidden/InternalErrorShader`; it logs instead of throwing.
- `MenuController.Start` catches construction failures and displays a readable
  error screen rather than leaving a blank camera.
- `ReleaseBuildGuard` runs for every Android build (menu items and Build Profiles)
  and blocks builds with missing scenes, shaders, templates, signing, ARM64, or
  IL2CPP settings.
- `docs/RELEASE_BUILD.md` documents signing, versioning, build, device test, and
  Play Store preparation.

## Touch input fixes (Android)

Two touch-only bugs came back from the Android build. Both are now covered by
regression tests.

- **Stick only moved forward-right.** `ScreenPointToLocalPointInRectangle`
  returns coordinates relative to the rect's pivot, and the joystick area uses a
  bottom-left pivot. `VirtualJoystick` used those values as if they were centred,
  so every drag was positive. It now subtracts `rect.center` before clamping, and
  the maths lives in the public, testable `VirtualJoystick.ToStickValue` helper.
- **PRANK did nothing.** `EventSystem` dispatches pointer-down after
  `InputReader.Update` (the reader runs at execution order -200), but
  `InputReader.LateUpdate` cleared the queued virtual buttons in that same frame.
  The latch is now cleared at the end of `Update`, after the values have been
  folded into `JumpPressed`, `PrankPressed`, and the other public properties.
- Dragging the stick outside its visual circle no longer releases it; only lifting
  the finger stops movement, so wide turns do not stall the monkey.
- The menu QUIT button now opens a "QUIT GAME?" confirmation with QUIT and CANCEL
  before saving and closing the app.

## Prank reuse and banana peel fixes

- **PRANK seemed to work only once.** The button was fine: some props were flagged
  single-use, and after the first prank they were permanently spent while the
  remaining props were out of reach. Every prop now cools down and comes back, so
  the button keeps working for the whole level. The now-dead `SingleUse` tuning
  was removed from `PrankTarget` and `LevelBuilder`.
- Pressing PRANK next to a prop that is still cooling down now says "That prop is
  resting. Try another one!" instead of "Move closer to a prank prop."
- **Banana peels vanished instantly.** Peels, the whoopee cushion, and the fake
  snake were parented to the per-prank effect root, which destroys itself about
  0.1 s after the prank. They now spawn in world space and clean themselves up on
  their own timers (peels 10 s, cushion 4 s, snake 16 s).
- New `PrankButtonTests` PlayMode coverage drives the HUD button twice, waits out a
  prop cooldown, and checks the peel survives the effect root.

## Settings that actually do something

- **Camera sensitivity is live.** `ThirdPersonCamera` multiplies the level's
  `cameraSensitivity` by `Save.sensitivity` on every look input, so moving the
  slider applies immediately and survives restarts.
- **Vibration is real.** New `Haptics` helper gates `Handheld.Vibrate` on both the
  `vibrationEnabled` setting and `Application.isMobilePlatform`; desktop and
  Editor calls are silent no-ops. Pranks and coins use a light pulse, wins a
  medium one, catches and losses a heavy one.
- **Left-handed mode mirrors the HUD.** `HudController.GetTouchLayout` computes the
  joystick and action-cluster anchors, and the HUD re-applies them when the
  setting changes mid-level. The stick and hidden label close with one corner,
  the action buttons with the other.
- **Reduce motion** is a new persisted setting (`schemaVersion 3`, migrated to
  `false` for older profiles) that removes camera shake while leaving the HUD
  feedback readable.
- Cooling-down prank props now show a rotating dashed ring at their base; the
  shape, not the colour, is the cue. The pulse stops when reduce motion is on.
- New coverage: `SettingsTests` (anchor maths, haptics gating, sensitivity
  clamping), two `SaveServiceTests` migration/clamp cases, and a PlayMode test
  that flips handedness and asserts the live HUD anchors.

## Procedural game feel

Everything in this pass is generated at runtime; there are no imported art or
audio assets.

- **Camera trauma.** `ThirdPersonCamera.AddTrauma` accumulates up to 1, drains at
  1.6/s, and applies a quadratic-strength Perlin yaw/pitch/roll plus sway after
  the normal camera solve in `LateUpdate`. Pranks add a small hit, catches and
  losses a larger one, and wins a medium one. The entire effect is skipped (and
  any queued trauma cleared) when reduce motion is on.
- **Combo hit-stop.** Pranks at `Combo.Multiplier >= 2` freeze time for 60 ms
  using `WaitForSecondsRealtime`. The freeze only starts while the game state is
  `Playing` and never overrides a pause or level end; `CancelHitStop` restores the
  captured time scale on finish, disable, or destruction.
- **World-anchored chaos popup.** `HudController.ShowPrank` now receives the
  pranked world position and spawns `+24` / `+24 x2` text under the safe area. It
  is projected through the game camera each frame, rises, pops in, and fades over
  0.8 s using unscaled time. The combo badge scale-punches when the chain grows.
- **Adaptive music.** `AudioManager.SetChaosIntensity` drives a second looping
  source built from the same 8-bar/112 BPM grid: kick, fast hats, and a brighter
  octave-up arpeggio. The mix is smoothed with `Mathf.MoveTowards` on unscaled
  delta time, so it swells with the chaos meter and falls back to the calm loop
  when chaos decays. `LevelController` feeds `Chaos.Normalized` every frame and
  resets the layer on finish/disable.
- **Impact variation.** Each prank also plays one of the existing short clips
  (`pop`, `click`, `whoopee`) with a chain-scaled random pitch; no new audio files
  are involved.
- New `GameFeelTests` cover trauma accumulation/clamping, decay rate and
  non-negative floor, the quadratic shake curve, and chaos-intensity clamping.

## Prank chain reactions

- `PrankChainRunner` is added to the level root by `LevelController`. It listens
  for `PrankEvents.PrankExecuted`; while it is resolving, chained events are
  ignored so the reaction cannot recurse through the event bus.
- On an external prank it records the source, starts a 0.2 s unscaled delay, and
  selects up to two nearest `CanBePranked` props within 4.5 m. Each selected prop
  is pranked with `ExecutePrank(originalPosition)`, enters its normal cooldown,
  and contributes a +25% chaos bonus on top of its base award.
- A chained prank may trigger one more hop; depth 2 is the cap. A per-burst
  `HashSet<int>` of instance IDs prevents a prop firing twice, and the set plus
  the chain counter reset after 1 s.
- Each hop draws a short quadratic arc between source and target from
  procedural emissive box segments, then destroys the arc after 0.45 s. The HUD
  shows the cumulative `CHAIN xN` toast with the bonus percentage.
- `PrankChainRules` holds the pure range/depth/duplicate selection logic.
  `PrankChainTests` covers radius, depth cap, duplicate guard, and nearest-first
  ordering; `PrankChainPlayModeTests` isolates two adjacent props and verifies
  one press pranks both and awards more chaos than a single prank.

## How to play and first-run tour

- The home screen has a **HOW TO PLAY** button that opens a one-screen,
  touch-first guide: two columns of icon-chip cards (move, prank, sneak, jump,
  throw, pause, staying hidden, daily challenge) plus the chaos-meter goal and a
  BACK button. Each card pairs a tinted icon with a short mobile instruction.
- New profiles get a five-step **guided tour** the first time they enter a level.
  It pauses the level, dims the HUD, and points a yellow callout at the joystick,
  PRANK, SNEAK, JUMP/THROW, and pause controls as each step is shown.
- Every step has **SKIP ALL**; finishing the last step or skipping records
  `SaveData.tutorialComplete` and resumes play. The level banner is shown again
  once the tour closes.
- Guide and tour copy is mobile-only: it names the on-screen icons and buttons
  instead of WASD, Ctrl, Space, R, or Esc.

## HUD icon refresh

- `UIIcons` generates cached white alpha-mask sprites (target, check, clock,
  heart, star, sparkle, jump arrow, ball, sneak eye, pause, joystick) at runtime,
  so the HUD can tint icons to match cards and buttons without importing art.
- The mission card now stacks objective, progress, timer, and hearts vertically
  with a leading icon on each row. The card is narrower than before, and long
  objectives auto-size within it instead of truncating.
- PRANK, JUMP, THROW, and SNEAK are icon-first buttons with compact labels; the
  existing GameObject names and positions are unchanged for PlayMode tests.
- The level-1 tutorial hint and default level hint now reference the sparkle
  button, not a keyboard key.
- All eight store screenshots were re-captured at 1280×720 with the new HUD.

## Contextual HUD feedback and help access

- The mission card gained a thin `ObjectiveTracker.Progress01` bar. It starts at
  zero, fills as pranks and chaos accumulate, and switches to gold when the
  objective completes. `Progress01` now divides only by the requirements a level
  actually has, so levels without a collectible no longer start at one third.
- The timer turns red and pulses under 30 seconds (the pulse respects reduce
  motion), hearts punch when one is lost, and the existing heart fade marks the
  empty slots.
- PRANK now samples the nearest ready prop at 10 Hz and pulses a soft glow when
  one is in reach. THROW reads `MonkeyController.ThrowReady01` and shows a thin
  recharge bar plus a dimmed icon while cooling down. SNEAK tints its icon and
  label while held, and every accepted action press requests a light haptic.
- `HowToPlayView` is the single shared guide builder for the menu, the pause
  card, and the new HUD `?` button. The `?` button pauses the run, opens the
  guide, and resumes on close; the pause card's HOW TO PLAY returns to the pause
  card instead.
- Settings has a **REPLAY TUTORIAL** row that calls
  `GuidedTour.RequestReplay`, saves immediately, and lets the tour appear on the
  next level.
- New coverage: `HudFeedbackPlayModeTests` checks the progress bar, urgent timer,
  PRANK glow on/off, THROW recharge, and help open/close flow. EditMode tests
  cover partial progress and the replay flag. Final verification: **184/184
  EditMode** and **26/26 PlayMode**.
- Store screenshots 02–08 were re-captured with the final HUD at 1280×720; the
  menu screenshot is unchanged.

## Clarity and mastery pass

- `LevelProgress.BuildStarBreakdown` explains each win star with plain words,
  not check-mark glyphs: `"2 STARS: chaos 140  OK"`, `"(120/140)"`, and
  `"3 STARS: needs 0 catches"`. `NextTip` names the exact chaos gap or the
  catch-free requirement still missing. `FormatRunTime` and
  `FormatRunSummary` share the `m:ss` and `TIME · BEST CHAIN · PRANKS · COINS ·
  CAUGHT` line between the win and lose cards.
- `GameManager.LastRunNewBest` and `LastRunMastered` are runtime-only flags set
  in `CompleteLevel` and cleared by `SetLevelContext`; no save schema changed.
  `ComboSystem.PeakChain` and `LevelController.ElapsedSeconds` supply the run
  telemetry. `Finish` resets the combo only after the result card reads it.
- The win card grew to 820×820 and now shows the two-line star breakdown, the
  next-star tip, the Golden Banana result, the run summary, and NEW BEST /
  LEVEL MASTERED chips only when true. The lose card grew to 760×620 and shows
  the same summary. All button names and order are unchanged.
- Mastery is derived as **3 stars + Golden Banana**. The menu header adds
  `MASTERED X/12`, and mastered cards show `"{n} · MASTERED"` in gold with the
  world name beneath. The smaller mastered label leaves room for the banana
  badge on narrow cards.
- `ThreatIndicatorMath` and `CompassMath` are pure helpers. The HUD builds a
  three-slot threat pool (suspicion ring on-screen, red edge arrow off-screen or
  behind the camera) and a Golden Banana compass chip. Both update at 10 Hz,
  respect reduce motion, use unscaled time for pulses, and hide during pause,
  help, tour, win/lose, or while the player is hidden. The compass appears after
  30 s, shows `RIGHT HERE` inside 3 m, and hides on pickup.
- `UIIcons` gained procedural `Ring`, `Arrow`, and `Banana` alpha masks.
- New coverage: `ThreatIndicatorMathTests`, `CompassMathTests`,
  `ResultsAndGuidancePlayModeTests`, and `MasteryPlayModeTests`, plus extended
  `LevelProgressTests`, `ComboSystemTests`, `UIIconsTests`, and
  `HudFeedbackPlayModeTests`. Final verification: **208/208 EditMode** and
  **32/32 PlayMode**.
- All eight 1280×720 store screenshots were re-captured; the menu shows the new
  mastery line and the gameplay shots keep the monkey, objective card, and
  action buttons clear.

## Permanent upgrade shop

- The coin + XP shop now has **SKINS** and **UPGRADES** tabs. Six upgrades each
  have three tiers costing **200 / 450 / 900** coins and gated at player levels
  **1 / 3 / 5**.
- Upgrade cards show three tier pips, the current effect, the next cost, the
  level requirement, and a lock reason. Level gates are reported before coin
  shortages, so a level-locked card says **"Reach player level 3"** instead of
  hiding the real blocker behind a coin message.
- `UpgradeCatalog` is the single source of truth for ids, names, costs, level
  gates, effect maths, effect text, and purchase validation. The six effects are
  combo window +0.5 s/tier, prank cooldown -10%/tier, coin magnet +0.5 m/tier,
  throw cooldown -15%/tier, crouch visibility -10%/tier, and +1 starting life at
  tier 2.
- `GameManager.BuyUpgrade(id)` checks max tier, player level, and coins, then
  deducts the cost, increments the tier, raises `CoinsChanged`, and saves
  immediately. Failed purchases leave coins and tiers untouched.
- `LevelController.BuildWorld` applies the saved tiers to a runtime copy of
  `PlayerConfig` plus a global `PrankTarget.CooldownScale`, so upgrades affect
  gameplay without mutating the shared ScriptableObject assets. `MenuController`
  refreshes the card, coin chip, and header after every purchase.
- SaveData moved to **schema 5** with `int[] upgradeLevels`; migration creates a
  zeroed array for older profiles, `EnsureShape` resizes it to the catalogue, and
  every tier is clamped to 0..3.
- New coverage: `UpgradeShopTests` (catalogue costs/gates/effects, level-gated
  and coin-gated purchase failures, max-tier and unknown-id rejection, schema-4
  migration, tier clamping, save round-trip) and
  `UpgradeCooldownPlayModeTests` (buy tier 1, reload the level, and verify a
  prop's effective cooldown is 90% of its design cooldown).

## Petting Zoo signature: Goat Thief

- `LevelDefinition` gained a `LevelMechanic` enum (`None`, `GoatThief`) and a
  serialized `mechanic` field. `Level_03_PettingZoo` and `Level_04_PettingZoo`
  now carry `GoatThief`; the asset factory sets the same value for every
  Petting Zoo spec so regenerating data assets is idempotent.
- `GoatThiefRules` is a pure tuning class covering the 8 m notice radius, 1.2 m
  contact radius, 8-coin steal clamp, 12 s cooldown, 5 s startup grace, tutorial
  gate, 4 m prank-drop radius, and 1.6× flee speed for 4 s.
- `GoatThief` wanders between nearby points, walks over to a visible monkey,
  steals once in range, then flees. It listens to `PrankEvents` and drops the
  loot immediately when any prank lands within 4 m.
- Stolen coins live in a visible `StolenCoinPile` attached to the goat. The pile
  is not collectible while carried; dropping it adds a `CoinPickup`. If the
  level finishes or unloads with a pile still on the ground,
  `LevelController` refunds its value so coins are never lost permanently.
- `LevelBuilder` spawns 1–2 goats on the far side of the plaza from the player,
  each with its own nearby wander loop. `LevelController` binds the spawned
  monkey to every goat after the player exists.
- `HudController` gained goat-specific toasts plus a world-anchored, pulsing
  **`"!"`** marker while the goat approaches (suppressed when reduce motion is
  on).
- `MonkeyController.SetHidden(bool)` forces the hidden state for scripted
  moments and tests; a `_forcedHidden` flag keeps the regular crouch-release
  path from clearing it until it is explicitly released.
- New coverage: `GoatThiefRulesTests` (steal clamp, startup/cooldown gates,
  hidden check, notice/contact ranges, empty wallet, 4 m drop radius, planar
  distance) and `GoatThiefPlayModeTests` (load Level_03, hide the monkey, wait
  past the startup grace, verify no theft, then unhide and verify the theft and
  recoverable pile).

## Zone finale: Head Keeper

- `NpcRole.HeadKeeper` is appended after the existing values, so saved or
  serialized `Keeper = 0` / `Visitor = 1` roles keep their meaning.
  `LevelDefinition.eliteKeeper` is enabled on **Level_06_Cafe** and
  **Level_12_Safari**, and `AssetFactory` carries an `EliteKeeper` field on those
  two `LevelSpec`s.
- `EliteKeeperRules` is the pure tuning surface: **1.35×** vision range, **0.8×**
  patrol speed, **12 m** whistle radius, **0.65** whistle suspicion, **3 m**
  distraction radius, and **4 s** stun. Non-elite roles keep their base values.
- `NpcBrain` treats Head Keepers as keepers for chase/catch rules and gained
  `Alert(suspicion)` for whistles plus `Distract(seconds)`, which enters
  `Reacting`, clears suspicion, and queues no catch.
- `NpcController` computes the effective vision/patrol values without mutating
  the shared `AIConfig`, always builds a warm flashlight `VisionCone` for the
  elite, drives the persistent HUD `"!"` while the monkey is visible, and
  whistles once on entering Suspicious (4 s cooldown). Keepers within 12 m are
  alerted. A throwable impact calls the static `NpcController.Distract`, which
  finds Head Keepers within 3 m and stuns them for 4 s.
- `AudioManager` gained a distinct synthesized `whistle` clip. `NpcVisual` draws
  the red elite cap and the larger red/gold chest badge.
- `HudController` gained a persistent, pulsing `HEAD KEEPER SPOTTED` banner that
  stays up only while the elite can see the player; hiding clears it normally.
- New coverage: `EliteKeeperTests` (enum append, 1.35×/0.8× config, whistle
  radii, alert transition, 4 s distraction then Return) and
  `EliteKeeperPlayModeTests` (Level_06 spawns exactly one Head Keeper with the
  elite vision range and flashlight cone).

## Per-level world pass

- `WorldCatalog` adds twelve authored worlds (one per level) and keeps the
  mapping data-only so EditMode tests can verify it without loading a scene.
  `LevelDefinition.world` is explicit in every generated asset; `Auto` still
  resolves by level order, with a zone-family fallback for custom content.
- Each world changes the palette, ground treatment, path shape, perimeter,
  centrepiece, sun colour/intensity, fog range, banner, and a signature
  landmark. The same six zoo zones now produce two visibly different places:
  - Entrance: **Entrance Plaza** (fountain, festival balloons) and
    **Carnival Gate** (carousel, tents, dusk palette).
  - Petting Zoo: **Sunny Farmyard** (windmill, hay, scarecrow) and
    **Goat Canyon** (mesas, canyon arch, winding trail).
  - Cafe: **Garden Cafe** (pergola, flower arch, hedges) and **Rooftop Bistro**
    (night terrace, lounge bar, skyline).
  - Reptile House: **Reptile Swamp** (boardwalk, pools, dead trees) and
    **Serpent Temple** (stone courtyard, temple, obelisks).
  - Aquarium: **Coral Reef** (sand, shallow water, coral arch, clams) and
    **Sunken Ruins** (broken columns, sunken arch, deep-blue fog).
  - Safari: **Savannah** (watering hole, palms, termite mounds) and
    **Volcano Basin** (basalt, lava cracks, volcano, rock wall).
- Ground builders add world-specific detail: meadow flowers, canyon outcrops,
  terrace seams, marsh reeds, temple tiles, reef shallows, fallen slabs, grass
  tufts, and emissive basalt cracks. Paths switch between crosswalks, rings,
  boardwalks, meanders, dirt trails, and no path.
- Invisible boundary colliders are always created, so open perimeters (water,
  hedges, railings, palms) are as safe as the classic fence and the monkey can
  never walk off the plot.
- The level-select card label now shows the world name rather than the zone.
- New coverage: `WorldCatalogTests` (twelve distinct authored worlds, auto and
  explicit resolution, zone fallbacks, unique palettes/lighting, and definition
  properties) and `WorldVarietyPlayModeTests` (Level_01 builds the fountain
  plaza while Level_02 builds the carousel and carnival tents).

## Google Play release prep

- Store identity is centralized in `ReleaseInfo`: version **1.2.0**, Android
  version code **3**, target API **36**, minimum API **26**, package
  `com.zoochaos.monkeyprank`, and the product name
  **Monkey Prank in the Zoo**. `BuildTools.ConfigureProjectSettings`
  writes those values and `AssetFactory` keeps `GameConfig.gameVersion` in sync.
- Android target SDK is now explicit (`AndroidApiLevel36`) instead of `Auto`, so
  a different SDK install cannot silently change the Play target. Install
  location is `Auto`.
- **1.2.0 permission change:** the Google Mobile Ads Unity plugin (11.7.0) is
  vendored, so the merged manifest requests `INTERNET`, `ACCESS_NETWORK_STATE`,
  `AD_ID`, the AdServices permissions, `WAKE_LOCK`, and the ad foreground
  service. `Builds/Android/ZooChaos.apk` was audited with `aapt2` and no longer
  matches the 1.1.0 “VIBRATE only” profile. Release builds ship with empty ad
  unit IDs and fall back to `StubAdService`, so no ads are requested, but the
  Play **Data safety** and **Ads** declarations must be updated before the build
  is uploaded. Keep ads disabled until that review is signed off.
- Removed the placeholder **FREE COINS (AD)** and **REMOVE ADS · $2.99**
  controls. The `IAdService` / `IPurchaseService` boundaries and stubs remain for
  a future integration, but the release UI does not expose them.
- The menu version line now reads from `ReleaseInfo` and no longer calls itself
  an “offline demo build”. Release players do not see debug/analytics log spam:
  `GameManager` and `GameBootstrap` gate verbose logging on `Debug.isDebugBuild`.
- Added original, procedural launcher art in
  `Assets/_Project/StoreIcons/` (legacy, round, and two-layer
  adaptive icons at every Android size), generated by
  `tools/generate_store_icons.py`. They sit outside `Resources` because only the
  editor build tool needs the PNGs; PlayerSettings references them for the
  launcher, so bundling the uncompressed sources again would waste several MB.
  `StoreAssets/` contains the 512×512 Play icon and 1024×500 feature graphic.
  `StoreIconBuilder` applies the icons to `PlayerSettings` and the release guard
  fails if any slot is empty.
- `BuildTools.CollectBuildProblems` now also checks the version name, version
  code, explicit target API, product name, and launcher icons, so
  `ReleaseBuildGuard` stops an incomplete Play build.
- New coverage: `ReleaseReadinessTests` (identity, matching project settings, and
  complete legacy/round/adaptive icon slots).
- Added `docs/PRIVACY_POLICY.md` and `docs/PLAY_STORE_CHECKLIST.md` for the
  policy, Data safety, content-rating, and upload steps that live outside the
  Unity project.

## Offline daily challenge

- `DailyChallenge` is a pure static generator. A UTC date is hashed into a
  stable seed (`yyyyMMdd` mixed without `string.GetHashCode`), a level index, and
  two distinct modifiers from **Short Timer**, **Extra Keeper**, **Double
  Coins**, and **Focus Pranks Only**. `DailyChallengePlan` exposes the date key,
  seed, level, and both modifiers.
- `GameManager.StartDailyRun()` sets `IsDailyRun`, stores the plan, emits
  `daily_start` and `daily_modifiers` analytics, and loads the chosen scene via
  the normal `StartLevel` path. `RestartLevel` keeps the daily context; starting
  a regular level or returning to the menu clears it.
- `LevelController.ResolveDefinition` clones the resolved `LevelDefinition`,
  applies the plan to the clone, and keeps the original asset untouched.
  Short Timer multiplies the limit by 0.8, Extra Keeper adds one NPC, Double
  Coins doubles completion rewards and the runtime `CoinMultiplier` for pickups
  and pranks, and Focus Pranks Only gates non-focus pranks and sets the focus
  objective to the level's prank target.
- `SaveData` is now **schema 7** (schema 6 added the daily fields; 7 adds the
  review-prompt and accessibility flags). Migration starts legacy profiles empty,
  and `EnsureShape` clamps negative streak/best values. `DailyChallengeProgress`
  records wins/losses,
  increments consecutive-day streaks, resets after a gap, and pays the
  **+100 coin / +100 XP** bonus only on the first clear of each UTC day. A retry
  can improve the best score but cannot duplicate the reward or streak.
- The menu home screen has a tappable **DAILY CHALLENGE** card with today's level
  and modifiers, streak, best, and claimed/not-claimed status. Win and lose
  panels add a daily result line with the bonus and updated streak.
  `HudController` reads `GameManager.LastDailyResult`, so regular levels hide it.
- New coverage: `DailyChallengeTests` (deterministic plans, valid distinct
  modifiers, modifier application, streak increment/gap reset, loss not
  consuming the reward, duplicate-reward prevention, clamping, schema-5
  migration) and `DailyChallengePlayModeTests` (menu card exists, starting a run
  loads the planned scene, applies modifiers to a clone, and leaves the source
  asset unchanged).

## Store submission assets

- Eight phone screenshots were captured from the running build at 1280×720
  (16:9): the main menu plus Entrance Plaza, Carnival Gate, Goat Canyon, Rooftop
  Bistro, Coral Reef, Savannah, and Reptile Swamp. They live in
  `StoreAssets/Screenshots/` and are tracked through Git LFS.
- The 512×512 listing icon and 1024×500 feature graphic were regenerated from
  `tools/generate_store_icons.py`; the feature graphic now carries the
  **Monkey Prank in the Zoo** subtitle.
- The privacy policy has a self-contained hosted copy at
  `docs/privacy-policy.html`, with `docs/index.html` as the Pages landing page
  and `docs/.nojekyll` to serve the files verbatim. The Play Console URL is
  `https://taslimr.github.io/zoo-chaos-monkey/privacy-policy.html`; the support
  contact is `rahamantaslimur0@gmail.com`.
- `docs/PLAY_CONSOLE_ANSWERS.md` records the exact declarations: no data
  collected or shared, no ads, no purchases, 13+ general audience, and mild
  cartoon slapstick for content rating.
- The upload checklist now starts with the ready-state summary and keeps the
  rebuild, Pages, upload, and internal-testing steps explicit.

## Verification log

| Check | Result |
| --- | --- |
| Script compilation (`unity command script recompile_status`) | Clean, 0 errors |
| EditMode tests | **208/208 passed** (added star-breakdown, run-summary, mastery, threat-math, compass, and new-icon coverage) |
| PlayMode tests | **32/32 passed** (added results breakdown, mastery labels, threat pause gate, and compass pickup coverage) |
| Play Mode: `Boot` → `MainMenu` | Menu renders, services start, console clean |
| Play Mode: `Level_01_Entrance` | Fountain plaza, player, NPCs, props, HUD spawn; pranks award chaos; console clean |
| Play Mode: `Level_02_Entrance` | Carousel, carnival tents, ring path, and dusk palette build without errors |
| Play Mode: first-run level | Tour shows, pauses, SKIP ALL records and resumes |
| Play Mode: edge-polish visual check | No visible gaps at neck/shoulder/knee/finger joints; tail tube blends smoothly |
| Android player settings | v1.2.0 / code 3, target API 36, min API 26, landscape, ARM64, IL2CPP, auto install location |
| Google Play release validation | Passed: version, code, target API, product name, package, signing config, scenes, shaders, icons |
| Android release APK smoke test | Menu diorama/UI and level 1 render on an Android 17 x86_64 emulator (ARM64 translation); no ZooChaos exceptions |
| APK 1.2.0 config audit | `versionCode 3`, `versionName 1.2.0`, target SDK 36, label `Monkey Prank in the Zoo`; permissions are `VIBRATE` plus the AdMob/AdServices set (`INTERNET`, `ACCESS_NETWORK_STATE`, `AD_ID`, AdServices, `WAKE_LOCK`, ad foreground service). No ad unit IDs are configured, so ads stay on the stub path |
| APK launcher icon audit | Legacy, round, and adaptive background/foreground resources are present at every Android density; adaptive XML points at the authored background and foreground layers |
| Android AAB structure audit | 1.2.0 bundle contains the correct package/version, target API 36, ARM64 IL2CPP libraries, and all launcher icon densities; source icon PNGs are no longer bundled as runtime resources |
| Signed store artifacts | APK and AAB signed with the upload key (`CN=taslim`), version 1.2.0 / code 3, label `Monkey Prank in the Zoo`; `jarsigner -verify` reports `jar verified` |
| Store listing graphics | 512×512 icon and 1024×500 feature graphic regenerated with the new subtitle; eight phone screenshots at 1280×720 |
| Hostable privacy policy | `docs/privacy-policy.html` + `docs/index.html` + `.nojekyll`; support email filled in; Play Console URL recorded |
| Play declarations | **Needs refresh for 1.2.0.** The 1.1.0 form said no data collected/shared and no ads; the bundled AdMob/AdServices permissions now require an ads and device-identifier declaration when ads are enabled. Until that review is signed off, release builds keep empty ad unit IDs and serve no ads. Audience 13+, mild cartoon slapstick. |
| APK shader audit | `Universal Render Pipeline/Lit`, `Unlit`, `Sprites/Default`, shader templates, and `ShaderReferences` are inside the APK |

Captured verification frames: menu diorama with pull-back camera, level 1 HUD with
non-overlapping action buttons, single-line tutorial hint, and a hidden interaction
prompt when no target is in range. Edge-polish screenshots confirm no gaps at
neck/shoulder/knee junctions; tail tube renders as one continuous curl.

## EditMode coverage

`ComboSystemTests`, `ChaosMeterTests`, `ObjectiveTrackerTests`, `LevelProgressTests`,
`VisionConeTests`, `NpcBrainTests`, `SaveServiceTests`, `GameStateTests`,
`ShapeKitTests` (mesh bounds, caching, regeneration, normals, winding, limbs),
`VirtualJoystickTests` (pivot-centred stick maths and clamping),
`GuidedTourTests` (first-run gating, step content, control coverage, mobile-only
copy with no desktop key names),
`UIIconsTests` (all twelve procedural icons have visible and transparent pixels
and are cached rather than rebuilt),
`SettingsTests` (touch anchors per handedness, haptics gating, sensitivity maths),
`GameFeelTests` (trauma accumulate/decay/clamp, shake curve, chaos intensity clamp),
`PrankChainTests` (chain radius, depth cap, duplicate guard, nearest-first order),
`GoldenBananaPlacementTests` (seed determinism, candidate range, 1.2 m pickup
range, spawn height, behind-anchor offset),
`UpgradeShopTests` (catalogue costs/level gates/effect maths, coin- and
level-gated purchases, max tier, unknown ids, schema-5 migration, tier clamping,
save round-trip),
`GoatThiefRulesTests` (steal clamp, startup/cooldown gates, hidden and tutorial
checks, notice/contact ranges, empty wallet, prank drop radius, planar distance),
`EliteKeeperTests` (appended role values, 1.35× vision / 0.8× patrol config,
whistle radii, alert transition, and the four-second distraction returning the
Head Keeper to its route),
`DailyChallengeTests` (same-date determinism, level/modifier validity, modifier
application, streak increment and gap reset, loss preserving the reward,
same-day duplicate-reward prevention, field clamping, and schema-5 migration),
`WorldCatalogTests` (twelve distinct worlds, auto/explicit resolution, zone
fallback, authored palette/lighting, and definition world properties).

PlayMode smoke coverage: boot flow into the menu, level spawn, prank → chaos and
objective progress, prank → NPC reaction, heard noise → suspicion, level finish,
first-run tour pause/skip, queued touch-button presses surviving the frame
boundary, live left/right-handed HUD mirroring, the cooldown ring on a resting
prop, two isolated props chaining from one press with bonus chaos, collecting
the hidden Golden Banana (toast, profile flag, disk persistence, menu badge and
total, explicit star rules), buying the Prank Cooldown upgrade before verifying
the next level's props use the shortened cooldown, the Petting Zoo goat thief
respecting a hidden monkey before stealing from a visible one, Level_06
spawning exactly one elite Head Keeper with its flashlight cone, starting a
daily run from the menu so its cloned definition and runtime coin multiplier
carry the day's modifiers while the source asset stays unchanged, and loading
the two entrance levels back-to-back to verify they build different centrepieces
and signature landmarks.

## Editor entry points

`Tools/Monkey Prank/…` menu items (all idempotent):

1. **Build All** — input actions → data assets → shader references/templates → scenes → player settings → launcher icons → build scene list.
2. Build Input Actions / Build Data Assets / Build Scenes — individual steps.
3. Configure Project Settings / Apply Build Settings.
4. **Apply Store Icons** — applies the legacy, round, and adaptive Android icon slots.
5. **Validate Release Build** — checks scenes, shaders, templates, signing, ARM64, IL2CPP, version code, target API, product name, package, and icons.
6. **Build Android APK** — signed APK at `Builds/Android/ZooChaos.apk` for device testing.
7. **Build Android AAB** — signed bundle at `Builds/Android/ZooChaos.aab` for Google Play.

Equivalent CLI verification used during development:

```bash
unity command script recompile --project-path /home/hridoy/zoo-chaos-monkey
unity command test run --mode EditMode --project-path /home/hridoy/zoo-chaos-monkey
unity command test run --mode playmode --async-tests --project-path /home/hridoy/zoo-chaos-monkey
unity command test status --project-path /home/hridoy/zoo-chaos-monkey
```

## Visual professionalization plan

`docs/VISUAL_UPGRADE_PLAN.md` turns the 5 December benchmark review into a
phased, implementation-ready plan. It covers the boot/loading screen, a
"Toy Diorama" UI kit, main-menu recomposition, HUD v2, level briefings, a
polaroid win/lose ceremony, world dressing and lighting, store assets, and the
gated general-audience ad release. Each phase includes a copy-ready prompt,
file list, acceptance criteria, and capture matrix.

## Known gaps

- The upload-keystore passwords are session-only: the signed artifacts exist
  locally, but a future build must have the passwords entered in the Editor
  again. They are deliberately not stored in the project.
- Play Console upload, the live privacy-policy URL, and Pages enablement are
  console/account tasks. The eight refreshed screenshots, policy source, and the
  512×512 icon / feature graphic are in the repository.
- No real ad, IAP, or analytics SDKs — stubs are used behind interfaces, as scoped.
- Art and audio are placeholder: runtime-generated procedural meshes and
  synthesized clips. No external art or audio files are imported.
- Climb and swing routes ship with the levels, but traversal feel has only been
  tuned in Editor playtests; a device tuning pass is pending.
- Android device profiling (30 FPS on 3 GB RAM) is pending a physical build.
- Cinemachine is installed but the shipped camera is a custom rig.
