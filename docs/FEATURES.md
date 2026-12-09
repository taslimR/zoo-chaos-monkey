# Monkey Prank in the Zoo — Features

Non-violent, cartoon stealth-comedy. The monkey pranks zoo props, builds chaos
combos, and avoids keepers. Everything runs offline with placeholder art/audio.

## Controls

| Action | Keyboard / gamepad | Touch |
| --- | --- | --- |
| Move | WASD / arrows / left stick | Left joystick icon (mirrors in left-handed mode) |
| Look | Gamepad right stick | Drag anywhere on open screen |
| Jump | Space / south button | Up-arrow icon |
| Sprint | Shift / left-stick press | Auto when stick is pushed far |
| Crouch / sneak | C / left Ctrl / east button | Sneak eye icon (hold) |
| Prank | Q / F / north button | Sparkle icon |
| Throw | R / right trigger | Ball icon |
| Interact / hide | E / west button | Context prompt near props |
| Pause | Esc / start | Pause icon (top right) |
| Help | — | `?` icon (top right) |

## Core and services

- `GameStateMachine` with legal-transition table: Boot, MainMenu, LevelSelect,
  Loading, Playing, Paused, Won, Lost, Shop, Settings.
- `GameBootstrap` builds persistent services once (manager, save, input, camera,
  audio, event system) and can auto-load the menu.
- `SceneLoader` async single-flight loads with progress/completion events.
- Interface boundaries with local stubs: `IAdService`, `IPurchaseService`,
  `IAnalyticsService`, `ISaveService`.
- `GameSystems.Ensure()` lets any level scene run directly in the Editor.

## Save and settings

- Versioned JSON profile (`schemaVersion 6`) with atomic temp-file replace and a
  rolling `.bak` fallback. Migration on load ensures legacy profiles have a
  correctly-sized `bool[] goldenBananas` array, a clamped `int[] upgradeLevels`
  array, and clamped daily streak/best fields.
- Migration clamps legacy values; `EnsureShape` resizes per-level arrays, clamps
  each upgrade tier to 0..3, and repairs the owned-skins list after content
  changes.
- Persists coins, XP, unlocked levels, stars, best chaos, Golden Bananas,
  permanent upgrade tiers, skins, audio toggles, haptics, touch layout,
  handedness, sensitivity, quality, reduce motion, text size, colour-blind cues,
  the one-time review-prompt flag, tutorial completion, and the legacy
  ad-removal flag kept for save compatibility.
- Settings apply live: camera sensitivity scales look input each frame, the HUD
  mirrors its touch clusters when handedness changes, and vibration is gated by
  the profile and platform.

## Player

- Camera-relative locomotion with acceleration and turn smoothing.
- Sprint, crouch (half visibility before upgrades), jump with coyote time and
  jump buffering.
- Climbing (`Climbable`) and a timed swing across `SwingPoint` gaps.
- Hiding (`HideSpot`) makes the monkey undetectable while inside.
- Stun on catch, respawn at the last checkpoint, coin magnet, throwable props.
- Haptics pulse on pranks, coins, catches, wins, and losses; the profile setting
  and platform are checked before every pulse.
- Custom third-person camera: orbit, collision pull-in, snap-on-respawn, plus a
  diorama mode used behind the main menu.
- Procedural trauma shake: pranks, catches, wins, and losses add 0..1 trauma that
  drains at 1.6/s and drives a quadratic-strength Perlin yaw/pitch/roll plus
  positional sway in `LateUpdate`. The whole effect is skipped when reduce motion
  is on.

## Pranks

Ten data-driven prank types: Banana Peel, Sign Swap, Water Splash, Fake Snake,
Noise Maker, Bucket Drop, Whoopee Cushion, Food Cart Tip, Sprinkler, Balloon Pop.

- `PrankTarget` props advertise themselves for the nearest-target prompt, cool
  down between uses, and play a visual effect burst. Cooling-down props show a
  dashed ring so the state does not rely on colour.
- `PrankEffectsRunner` spawns the matching particle/flash placeholder per type.
- `ComboSystem` rewards chained pranks with up to a 4× multiplier inside a 4 s
  window; `ChaosMeter` fills toward the level requirement and decays over time.
- Pranks propagate to NPCs through `NpcController.NotifyPrank`: close NPCs react,
  farther ones hear the noise and investigate.
- Each prank awards coins and feeds level objectives and the combo toast.
- Combo pranks (multiplier ≥ 2) trigger a 60 ms hit-stop on unscaled time; the
  freeze is only started while `GameManager.State == Playing` and always restores
  the previous time scale (including when the level ends mid-freeze).
- Impact audio varies by picking a short synthesized clip and pitch-shifting it
  with the combo chain, so repeated pranks do not sound identical.
- Chain reactions: a prank spawns a `PrankChainRunner` (created by the level
  root) that waits 0.2 s, then pranks up to two ready props within 4.5 m. Each
  chained hop adds +25% chaos, draws a brief procedural arc from the source, and
  shows `CHAIN xN` in the HUD. Chains stop after two hops, never fire the same
  prop twice in one burst, and reset the burst set after 1 s.

## Golden Banana Collectibles

- A **Golden Banana** is hidden in every level, deterministically placed by
  `LevelBuilder.BuildGoldenBanana` using the level's `seed` and candidate anchors
  (climb-route end, hide-spot behind bush/barrel, or ticket booth).
- Collect radius **1.2 m**. A sparkle burst of golden particles plays and a
  short high-pitched "golden" jingle sounds when collected.
- Toast **`"Golden Banana found!"`** and HUD `ShowGoldenBanana()` call.
- The banana's save flag is stored in the profile via
  `GameManager.CollectGoldenBanana(index)` and persisted immediately.
- Menu level buttons show a **golden banana badge** in the top-right corner; the
  header reads **`"GOLDEN BANANAS X/12"`**. Each level button and the win
  panel show the explicit star rule line
  **`"2 stars: chaos N - 3 stars: chaos M and never caught"`**.
- A level is **mastered** when it has all three stars and its Golden Banana. The
  menu header reads **`"MASTERED X/12"`**, and a mastered level card replaces
  the number line with **`"{n} · MASTERED"`** in gold. Mastery is derived from
  existing save arrays, so the profile schema is unchanged.
- After 30 seconds of play the HUD shows a compact **Golden Banana compass**
  under the mission card. It points toward the banana with a rotating arrow,
  shows the rounded distance, switches to **`"RIGHT HERE"`** inside 3 m, and
  hides immediately on pickup, pause, help, tour, win, or lose.
- Golden Banana flags live in `bool[] goldenBananas`; migration gives legacy
  profiles a correctly-sized array (the flag arrived in schema 4, and the current
  profile schema is 6).

## Daily Challenge

- `DailyChallenge` is pure static code: today's UTC date produces a stable
  `DailyChallengePlan` with a seed, a level index, and **two distinct**
  modifiers from Short Timer, Extra Keeper, Double Coins, and Focus Pranks Only.
  The same UTC date always produces the same plan, including across restarts.
- `GameManager.StartDailyRun()` marks the run, loads the chosen scene, and emits
  `daily_start` / `daily_modifiers` analytics. `LevelController` clones the
  level's `LevelDefinition` after resolving it, applies the modifiers to the
  clone, and never edits the shared asset. **Short Timer** uses 0.8× time,
  **Extra Keeper** adds one NPC, **Double Coins** doubles completion rewards and
  runtime coin pickups, and **Focus Pranks Only** gates other prank types and
  raises the focus objective to the level's prank target.
- The menu has a tappable **DAILY CHALLENGE** card showing today's level and
  modifiers, the current streak, the best score, and whether today's reward has
  already been claimed.
- `SaveData` schema **6** adds `lastDailyDate`, `dailyStreak`, and `dailyBest`;
  migration and `EnsureShape` clamp negative values. A daily clear awards
  **+100 coins and +100 XP once per UTC day**; retries can improve the best score
  but never pay the reward or increment the streak twice. Missing a UTC day
  resets the streak to 1 on the next clear.
- Win and lose panels add a daily line with the result, bonus, and updated
  streak. Analytics records `daily_complete` / `daily_fail` and the current
  streak as a user property.

## Zone Signature: Goat Thief

- `LevelDefinition` now carries a `LevelMechanic` (`None`, `GoatThief`). The two
  Petting Zoo levels (`Level_03_PettingZoo`, `Level_04_PettingZoo`) are set to
  `GoatThief`; all other levels stay `None`.
- `LevelBuilder` spawns **1–2 goat thieves** on the far side of the plaza from
  the player spawn. Each goat has a short nearby wander loop.
- Goat behaviour is tuned by the pure `GoatThiefRules` class:
  - Wanders between nearby points until a visible player is within **8 m**.
  - Walks over at 2.4 m/s and steals at **1.2 m** contact range.
  - Takes at most **8 coins** per theft, clamped to the current wallet.
  - Theft has a **12 s** cooldown and is disabled for the first **5 s** and
    during tutorial levels.
  - After stealing it flees at **1.6×** wander speed for **4 s**.
- The HUD shows a toast and a pulsing floating **`"!"`** marker over the goat
  while it approaches; the marker also flashes on the theft.
- Stolen coins are never destroyed: the goat carries a visible
  `StolenCoinPile`. A prank within **4 m** makes it drop the pile immediately;
  otherwise the pile drops when the flee timer ends. The pile only becomes
  collectible after it is dropped, and any still-uncollected pile is refunded
  to the wallet when the level finishes or unloads.
- The goat listens to `PrankEvents`, so any prank type (including a chain hop)
  inside 4 m startles it into dropping the loot.

## Zone Finale: Head Keeper

- `NpcRole` gained an appended `HeadKeeper` value (existing `Keeper` and
  `Visitor` values keep their numbers). `LevelDefinition.eliteKeeper` is enabled
  on the two zone finales, **Level_06_Cafe** and **Level_12_Safari**, and the
  asset factory sets the same flag for those specs.
- `LevelBuilder` adds exactly **one** Head Keeper to an elite level, in addition
  to the normal keeper patrols. The spawn sits on a wider ring so the elite is
  visible early.
- Elite behaviour is tuned by the pure `EliteKeeperRules` class:
  - **1.35×** vision range (9 m → 12.15 m) and **0.8×** patrol speed
    (1.8 → 1.44 m/s).
  - Always carries a warm **flashlight cone** built through the existing
    `VisionCone` visual path, even when debug cones are disabled.
  - Shows a persistent **`"!"` HUD warning** (`HEAD KEEPER SPOTTED`) while the
    monkey is in sight. Hiding fully conceals the player and clears the warning.
- On entering **Suspicious** the Head Keeper whistles: a distinct synthesized
  three-note whistle plays and every keeper within **12 m** gets suspicion
  raised to 0.65 (and turns Suspicious if patrolling). A 4 s cooldown prevents
  whistle spam when the state re-enters.
- Counterplay: a **Throwable** landing within **3 m** calls
  `NpcController.Distract`, stunning the Head Keeper for **4 s** and clearing
  suspicion so the monkey gets an escape window.
- The procedural model gives the Head Keeper a **red cap** with a gold badge
  plus a larger red shield badge on the chest, so the role reads at a glance.

## Permanent Upgrade Shop

- The shop has **SKINS** and **UPGRADES** tabs. Upgrade cards show three tier
  pips, the current effect, the next coin cost, the player-level gate, and a
  clear lock reason such as **`"Reach player level 3"`** or
  **`"Need 50 more coins"`**. Buying refreshes the card, coin chip, and header
  immediately.
- Six permanent upgrades, each with three tiers costing **200 / 450 / 900**
  coins and unlocking at player levels **1 / 3 / 5** (`LevelProgress.PlayerLevel`,
  500 XP per level):

  | Upgrade | Per-tier effect |
  | --- | --- |
  | Combo Window | +0.5 s combo window |
  | Prank Cooldown | -10% prop cooldown |
  | Coin Magnet | +0.5 m pickup radius |
  | Throw Cooldown | -15% throw cooldown |
  | Sneak Detection | -10% crouched visibility |
  | Extra Life | +1 starting life at tier 2 |

- `GameManager.BuyUpgrade(id)` validates the max tier, player level, and coin
  cost, then deducts coins, increments `SaveData.upgradeLevels`, and saves
  immediately.
- `LevelController.BuildWorld` applies the purchased tiers to runtime copies of
  the shared config, so bonuses never leak into the project's `PlayerConfig`
  asset: combo window, coin magnet radius, throw cooldown, a global
  `PrankTarget.CooldownScale`, crouched visibility, and starting lives.
- SaveData schema version bumped to **6**; migration gives legacy profiles a
  zeroed `int[] upgradeLevels` sized to the catalogue plus empty daily fields,
  and `EnsureShape` clamps every saved tier and daily counter to a valid range.

## AI and stealth

- Three roles: keepers (enforce), visitors (flee, then recover), and elite
  Head Keepers (stronger senses, whistles, and a flashlight cone).
- States: Patrol, Suspicious, Chase, Reacting, Return, Wander, Flee.
- Vision is a range + field-of-view wedge with a flat height tolerance and a
  physics line-of-sight check; hearing has its own radius.
- Suspicion rises while seen and decays when unseen; keepers chase at full
  suspicion and can catch inside `catchDistance`.
- Reactions (Slip, Scream, Soaked, Dizzy) clear suspicion, stun, or alert.
- Keepers return to patrol routes; visitors wander, flee, then resume.
- Debug vision cones are available through `AIConfig.showVisionCones`.

## Levels and progression

- 12 levels across six zoo zones, generated procedurally from ScriptableObjects:
  entrance, petting zoo, cafe, reptile house, aquarium, safari.
- Every level also has its own **world**: `WorldCatalog` authors twelve distinct
  palettes, ground treatments, path shapes, perimeters, centrepieces, lighting,
  fog ranges, and signature landmarks. Levels in the same zone therefore never
  share a layout; the level-order fallback keeps custom content valid when
  `LevelDefinition.world` is left on `Auto`.
- `LevelBuilder` creates palette and world geometry, props, coins, hiding spots,
  climb and swing routes, checkpoints, NPC patrol routes, and bakes the NavMesh
  at runtime. Petting Zoo levels also spawn the Goat Thief signature mechanic,
  and the Cafe/Safari finales spawn an elite Head Keeper.
- Objectives combine: prank count, focus-prank count, chaos threshold, and coin
  collection, with an optional timer.
- Star rules: 2 stars at the level's second threshold; 3 stars at the top
  threshold **only if never caught**. Rewards scale by level.
- The win card explains every star with plain words (`OK` / `MISSING` style
  progress), states the exact chaos or catch-free requirement that was missed,
  and gives an actionable next-star tip. It also shows the Golden Banana result,
  a run summary (time, best chain, pranks, coins, catches), and **NEW BEST** /
  **LEVEL MASTERED** chips only when those conditions are true.
- The lose card carries the same compact run summary between the failure reason
  and the daily-result line, so a failed attempt still shows what was achieved.
- Level select gates by `unlockedLevels`; XP/player level use a 500 XP curve.
- Win/lose/restart/next-level flow through `GameManager`, with analytics events.

### Level list

| # | Scene | Zone | World | Objective |
| --- | --- | --- | --- | --- |
| 1 | Level_01_Entrance | Entrance | Entrance Plaza | Prank 3 props (tutorial) |
| 2 | Level_02_Entrance | Entrance | Carnival Gate | Prank 5 props, reach 130 chaos |
| 3 | Level_03_PettingZoo | Petting Zoo | Sunny Farmyard | 2 banana peels + 5 pranks |
| 4 | Level_04_PettingZoo | Petting Zoo | Goat Canyon | 6 pranks + 10 coins |
| 5 | Level_05_Cafe | Cafe | Garden Cafe | 2 food-cart tips + 6 pranks |
| 6 | Level_06_Cafe | Cafe | Rooftop Bistro | 7 pranks + 14 coins |
| 7 | Level_07_ReptileHouse | Reptile House | Reptile Swamp | 2 fake snakes + 7 pranks |
| 8 | Level_08_ReptileHouse | Reptile House | Serpent Temple | 8 pranks + 16 coins |
| 9 | Level_09_Aquarium | Aquarium | Coral Reef | 2 water splashes + 8 pranks |
| 10 | Level_10_Aquarium | Aquarium | Sunken Ruins | 9 pranks + 18 coins |
| 11 | Level_11_Safari | Safari | Savannah | 2 noise makers + 9 pranks |
| 12 | Level_12_Safari | Safari | Volcano Basin | 10 pranks + 20 coins |

### Per-level worlds

- `WorldCatalog` is the data-only source of truth for the twelve worlds. Each
  entry specifies a zone palette, ground style, path style, perimeter style,
  centrepiece, sun colour/intensity, fog range, banner text, and display name.
- Ground treatments include meadow flowers, canyon rocks, terrace deck seams,
  marsh pools and reeds, temple tiles, reef shallows, sunken slabs, savannah
  grass, and basalt lava cracks.
- Paths switch between plaza crosswalks, rings, boardwalks, meandering trails,
  dirt trails, and open basalt. Perimeters use fences, festival banners, rock
  walls, hedges, rooftop railings, ruined columns, water borders, or palms.
- Centrepieces are authored per world: fountain, carousel, windmill, canyon
  arch, garden pergola, rooftop lounge, swamp pool, serpent temple, coral reef
  arch, sunken ruins, watering hole, and volcano.
- Signature landmarks (carnival tents, scarecrow, mesas, flower arch, skyline,
  dead trees, obelisks, giant clams, sunken arch, termite mounds, lava pools)
  make each level readable from its opening camera angle.
- Invisible collision walls sit at the playable bounds for every perimeter
  style, so water/hedge/railing worlds remain as safe as the classic fence.
- The level-select card label now shows the world name instead of repeating the
  zone name.

Levels 3 and 4 also run the Petting Zoo **Goat Thief** signature mechanic.
Levels 6 and 12 are elite finales with exactly one **Head Keeper**.

## UI

- Main menu with animated diorama, Play, Levels, Shop, Settings, Quit, coin chip,
  star progress, a daily challenge card, and the build version. There are no
  purchase controls; the only ad surface is the optional win-card `DOUBLE COINS`
  offer plus a capped between-level interstitial behind `IAdService`. If ads are
  unavailable or the ID config is empty, the reward button is hidden and the
  offline flow is unchanged.
- Level select grid with lock/stars; shop with SKINS / UPGRADES tabs, skin cards,
  and permanent upgrade cards; settings with audio, haptics, sensitivity,
  handedness, quality, reduce motion, text size, colour-blind cues, replay
  tutorial, and reset.
- HUD: mission card, chaos meter, timer, lives, coin counter, combo badge, prank
  toast, contextual prompt (hidden when no target), pause/win/lose panels with a
  daily result line when applicable, and safe-area-aware touch buttons.
- Up to three **keeper awareness cues** track suspicious or chasing keepers: a
  tinted suspicion ring above an on-screen keeper, or a red edge arrow when the
  keeper is off-screen or behind the camera. The pool refreshes at 10 Hz, is
  capped at three, and hides during pause, help, the guided tour, win/lose, and
  while the monkey is hidden.
- The win panel uses the full star breakdown, next-star tip, Golden Banana line,
  run summary, and NEW BEST / LEVEL MASTERED chips. The lose panel shows the run
  summary. The Golden Banana compass sits under the mission card after 30 s.
- The mission card stacks the objective, progress, timer, and hearts vertically,
  each with a tinted procedural icon (target, check, clock, heart). Long
  objectives auto-size instead of being clipped. A thin progress bar tracks
  `ObjectiveTracker.Progress01`, the timer turns red and pulses under 30 seconds,
  a lost heart punches, and the completed objective switches to the gold state.
- Action buttons pair a large procedural icon with a compact label: sparkle for
  PRANK, up-arrow for JUMP, ball for THROW, and a slashed eye for SNEAK. PRANK
  glows when a ready prop is in reach, THROW shows a recharge bar and dims while
  cooling down, and SNEAK tints while held. Accepted action presses give a light
  haptic pulse when the profile and platform allow it.
- A `?` button beside pause opens the same HOW TO PLAY guide used by the menu,
  pausing the run and resuming on close. The pause card also links to that guide,
  and Settings → REPLAY TUTORIAL clears the completion flag so the first-run tour
  returns on the next level.
- HOW TO PLAY is a two-column icon-chip guide written for touch only, and the
  first-run tour uses the same mobile-first wording. Desktop key hints are gone.
- All HUD icons come from `UIIcons`, which generates cached white alpha-mask
  sprites at runtime so they can be tinted per card or button without art files.
- Prank feedback: a world-anchored `+24` / `+24 x2` label rises from the prop and
  fades over 0.8 s, and the combo badge scale-punches whenever the chain grows.
- All UI is built at runtime by `UIFactory` with procedural sprites, so no prefab
  YAML is hand-authored.

## Audio and art

- `AudioManager` synthesizes all clips (click, jump, coin, prank, chaos, splash,
  slip, scream, whoopee, pop, win, lose, monkey jingle, looping music) at runtime.
- Adaptive music: `SetChaosIntensity(0..1)` crossfades a second synchronized loop
  with a four-on-the-floor kick, fast hats, and an octave-up arpeggio as the chaos
  meter fills, and fades back to the calm baseline as chaos decays.
- `ShapeKit` is a cached procedural mesh kit: rounded boxes, lathed vessels,
  tapered limbs, smooth spheres, noisy foliage blobs, cones, and discs. Meshes are
  generated once per shape/size and reused so SRP batching stays effective.
- Characters are assembled from the kit: the monkey has an egg-shaped torso, fur
  and skin patches, layered face, ears, eyelids, bent elbows/knees, a five-joint
  tail, idle/walk/jump/crouch/climb/swing/prank/stun animation, and shop skins
  (Classic, Banana, Ninja, Royal, Robot, Party). Keepers and visitors have tapered
  shirts, belts, collars, shoes, faces, and deterministic cap/beanie/sun-hat and
  backpack variants.
- Props are built from the same kit: layered trees and palms, rounded benches,
  lathed barrels/fountains/topiary/planters/bins, booths, glass tanks, animal
  silhouettes (elephant, giraffe, goat), banners, flower patches, and path stones.
- Lighting is a two-light rig per scene: a warm soft-shadow key sun plus a cool
  shadowless bounce fill, with trilight ambient and linear distance fog matched to
  the zone palette. The menu diorama uses the same rig at a closer fog range.
- Emissive prank markers and particle effects close the presentation loop; every
  asset is generated in code and no external art files are imported.

## Editor tooling

- `InputActionsFactory` writes the Input System `.inputactions` JSON asset.
- `AssetFactory` generates configs, 10 prank assets, 12 level assets, and both
  databases idempotently.
- `LevelSceneFactory` generates all 16 scenes from code.
- `BuildTools` applies Android settings (landscape, ARM64, IL2CPP, API 26–36,
  explicit target 36, auto install location, stripping, frame pacing) and
  exposes signed AAB/APK builds.
- `ReleaseInfo` is the single source of truth for the store identity: version
  `1.2.0`, version code `3`, target API `36`, package
  `com.zoochaos.monkeyprank`, and product name.
- `StoreIconBuilder` applies legacy, round, and two-layer adaptive launcher icons
  generated by `tools/generate_store_icons.py`; `StoreAssets/` also contains the
  512×512 Play icon, 1024×500 feature graphic, and eight 1280×720 phone
  screenshots under `StoreAssets/Screenshots/`.
- Release validation checks the version name/code, target API, product name,
  package, ARM64/IL2CPP, keystore, scenes, shaders, and launcher icons. The same
  check runs from `IPreprocessBuildWithReport`, so a Build Profile build cannot
  skip it.
- The 1.2.0 manifest is no longer permission-minimal: the bundled Google Mobile
  Ads plugin merges `INTERNET`, `ACCESS_NETWORK_STATE`, `AD_ID`, the AdServices
  permissions, `WAKE_LOCK`, and the ad foreground service alongside `VIBRATE`.
  Ads stay dormant (empty IDs → `StubAdService`), but the permission list and the
  Play Data safety form must be updated before uploading.
- Accessibility: a global **TEXT SIZE** scale (1.15×, 14 sp floor) attached to
  every runtime label, **COLOR BLIND** cues (heart X overlays and earned-star
  checks), plus the existing reduce-motion and left-handed modes. Buttons expose
  `AccessibilityLabel` semantic names for a future TalkBack bridge.
- A neutral, one-time store review card appears only after a 3-star clear of
  level 3, never in a Daily Challenge, with no reward and no star gate.
- `docs/PRIVACY_POLICY.md` is mirrored by the hostable, self-contained
  `docs/privacy-policy.html` (GitHub Pages root: `docs/index.html`).
  `docs/PLAY_CONSOLE_ANSWERS.md` holds the exact Data safety, content-rating, and
  audience answers; `docs/PLAY_STORE_CHECKLIST.md` holds the upload sequence.

## Not in this milestone

Real IAP/analytics backends, server-authoritative economy, localization,
cloud saves, and additional zones or skins beyond the starter set. AdMob is
wired behind `IAdService` but stays dormant until production IDs are supplied
locally for a release build.
