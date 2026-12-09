# Device smoke report — 1.2.0 (version code 3)

**Status: PARTIAL.** One emulator completed the functional pass. The required
three physical devices (low / mid / high) are **BLOCKED — no hardware attached**.
This report must not be used to sign off a production rollout.

## Build under test

| Field | Value |
| --- | --- |
| Package | `com.zoochaos.monkeyprank` |
| Version | `1.2.0` (version code `3`) |
| Artifact | `Builds/Android/ZooChaos.apk` |
| APK SHA-256 | `7769f69de717cae59c2590c575d6be4cac12df5899caeb91ec7bca24059e031a` |
| APK size | 41,219,823 bytes (39.3 MB) |
| AAB SHA-256 | `1b86dc188e35609ed97b583072a320cd825a7b8ccb4116e42c2110b904c291a2` |
| AAB size | 43,842,159 bytes (41.8 MB) |
| Signer | `CN=taslim, O=Zoo Chaos Studio` (upload key, SHA-256 `58b8206c…c7558e`) |
| Target / min SDK | 36 / 26 |
| ABI | `arm64-v8a` only |

`aapt2 dump badging` and `apksigner verify` were run against the APK; the AAB was
checked with `jarsigner -verify` (`jar verified`). No `ZOO CHAOS` string was found
in either artifact.

## Environment

| Field | Value |
| --- | --- |
| Device | Android emulator, `Medium_Phone_API_37.0` |
| Android | 17 (API 37), `google_apis_playstore` x86_64 image |
| Display | 1080 × 2400 @ 420 dpi, landscape app |
| Rendering | `-gpu swiftshader_indirect` (software), headless |
| CPU | 2 vCPU, 4 GB RAM |
| Notes | ARM64 binary runs through the emulator's ARM translation layer |

**This is emulator-only evidence.** It validates that the release binary installs,
starts, builds its runtime UI, and handles the core flow. It does **not** measure
thermal throttling, battery drain, real-GPU frame pacing, notch/cutout behaviour,
or haptics/audio quality.

## Results

| Check | Result | Evidence |
| --- | --- | --- |
| Install over 1.0.0 signature | Pass after uninstall | `INSTALL_FAILED_UPDATE_INCOMPATIBLE` with the old build, then clean install |
| Cold start to interactive menu | Pass | Unity init logged at 22:17:55; menu rendered at ~22:21 |
| Menu diorama, HUD, version footer | Pass | `OFFLINE / v1.2.0`, coins, stars, continue card, daily card |
| Settings screen | Pass | Sound, music, vibration, sensitivity, graphics, reduce motion, controls, text size, colour blind |
| Large text toggle | Pass | Label changes to `TEXT SIZE: LARGE`; 1.15× scale applied to runtime labels |
| Colour-blind toggle | Pass | Label changes to `COLOR BLIND: ON`; spent hearts show an X overlay |
| First-run tutorial | Pass | 5 steps, NEXT/LET'S GO advance, hint pill and joystick overlay |
| Level 1 load and live HUD | Pass | Timer counts down, objective, chaos goal, hearts, action cluster |
| Pause / resume | Pass (with caveat) | `PAUSED` card, timer freezes, RESUME restores play |
| Catch and lose flow | Pass | `BUSTED!` card with pranks, chaos, time, caught count, TRY AGAIN / MAIN MENU |
| Return to main menu | Pass | Scene reloads; process stays alive |
| Crashes (`FATAL EXCEPTION`) | None from the game | The only FATALs in logcat were `com.google.android.dialer` |
| ANRs | None from the game | No `ANR in com.zoochaos` |
| Package/version on device | Pass | `dumpsys package`: `versionCode=3`, `versionName=1.2.0` |

## Metrics (emulator, not representative)

| Metric | Reading | Interpretation |
| --- | --- | --- |
| Startup | ≈ 3–4 min | ARM translation + software GPU; not a device number |
| Frame rate | ≈ 1 FPS (4 frames / 30 s, avg 834 ms) | `dumpsys SurfaceFlinger --timestats`; unusable for performance sign-off |
| Battery | 100 %, 25.0 °C reported | Emulator battery is synthetic |
| Thermal | `Thermal Status: 0`, skin 30.1 °C | No throttling possible to observe |
| Session | ≈ 17 min continuous | No game crash, no game ANR |

## Observations / risks

1. **Non-fatal Input System exception.** Logcat shows
   `ArgumentException: 'InputUpdateType.None' is not a valid update mask` from
   `EnhancedTouch.Finger` when the touchscreen device is discovered. Touch and UI
   clicks still work. This is a Unity Input System device-discovery path; confirm
   whether it also appears on a physical Android 16/17 device.
2. **Pause card reasserted after resume.** During injected `adb` taps the `PAUSED`
   card reappeared a few seconds after RESUME, while the timer continued to
   advance. Automated PlayMode tests do not reproduce it. Re-test with real touch
   on hardware before shipping; if it reproduces, treat as a release blocker.
3. **`START ADVENTURE` label overflow at 20:9.** On the 1080 × 2400 emulator the
   label touches/exceeds the card edge. Large text was off. Re-check on a 20:9
   physical phone; widen the button or shorten the label if it still clips.
4. **Continue card vs loaded level.** In one pass the card showed
   `LEVEL 1 / ENTRANCE MAYHEM` and `FINISH LEVEL 1 TO UNLOCK LEVEL 2`, while PLAY
   opened the level 2 briefing. The emulator may have restored an older profile
   through Android auto-backup, so this needs a clean-install physical repro
   before it is called a bug.
5. **Not exercised on device:** level 6 elite keeper, a 3-star win, the review
   prompt, shop purchase, golden banana, daily challenge, notch/cutout, rotation,
   background/foreground, low-battery behaviour, haptics and audio.
6. **Performance/thermal/battery acceptance is unproven.** Automated frame-budget
   and gameplay tests pass, but they run in the Editor, not on device.

## Screenshots

Committed under `docs/evidence/1.2.0/` (emulator captures, 2400 × 1080).
The repository stores images through **Git LFS**, so run `git lfs pull` before
opening them. GitHub Pages serves the LFS pointer text rather than the image, so
use the local checkout to review the evidence.

- `01-menu.png` — main menu, version footer, cards, action stack
- `02-settings.png` — settings with TEXT SIZE and COLOR BLIND rows
- `03-large-text.png` — TEXT SIZE: LARGE
- `04-level-1.png` — live level 1 HUD
- `05-pause.png` — pause card
- `06-busted-colorblind.png` — BUSTED card with colour-blind heart crosses

A `COLOR BLIND: ON` settings capture was also taken during the run; the toggle
state and its effect are visible in `06-busted-colorblind.png`.

## Required before sign-off

- [ ] Run the same checklist on **three physical devices** (low / mid / high).
- [ ] Capture frame-time p95, thermal status, battery delta, and memory over a
      20-minute session on each device.
- [ ] Verify notch/cutout insets and safe areas on at least one notched phone.
- [ ] Reproduce or clear observations 1–4 on hardware.
- [ ] Exercise level 6, a 3-star win (review prompt), shop, golden banana, and a
      full daily challenge.
- [ ] Record audio/haptics checks and background/foreground behaviour.
