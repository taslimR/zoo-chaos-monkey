# Visual Baseline — Monkey Prank in the Zoo

**Date:** 5 December 2026  
**Branch:** `visual/professional-polish`  
**Commit:** `d1ba72c` (`d1ba72cdb74dcf198387ed6c14565dbb7744e1e8`)  
**Engine:** Unity 6 LTS `6000.0.85f2`, URP, Linux Editor  
**Quality level:** Mobile (`QualitySettings` index 0, `Mobile_RPAsset`, render scale 0.8)  
**Purpose:** freeze the pre-upgrade test, visual, and performance baseline for `docs/VISUAL_UPGRADE_PLAN.md`. No source, scene, package, save-schema, or level-definition changes were made.

---

## 1. Test baseline

| Suite | Command | Result | Notes |
| --- | --- | --- | --- |
| EditMode | `unity command test run --mode editor` | **208 / 208 passed**, 0 failed, 0 skipped | Raw results: `/tmp/opencode/baseline/editmode_result.json` |
| PlayMode | `unity command test run --mode playmode --async-tests true` | **32 / 32 passed**, 0 failed, 0 skipped, **48.18 s** | Raw status: `/tmp/opencode/baseline/playmode_status.json` |

**First-run note:** the first EditMode run reported one failure, `ReleaseReadinessTests.ProjectSettingsMatchReleaseIdentity`. The running Editor still held the pre-rebrand company name `Zoo Chaos Studio` in memory, while `ProjectSettings/ProjectSettings.asset` on disk already contained `Monkey Prank Studio`. Refreshing the Editor's in-memory `PlayerSettings.companyName` to the value already on disk (no file write) and rerunning gave 208/208. This is a stale-Editor-state artifact, not a code regression; a fresh Editor load reads the correct value.

**Acceptance status:** both suites are green on the baseline commit.

---

## 2. Capture method

- Opened `Assets/_Project/Scenes/Boot.unity`, entered Play Mode, and let the boot flow load `MainMenu`.
- Drove the existing UI with its own buttons (`LEVELSButton`, `SHOPButton`, `SETTINGSButton`, `HOW TO PLAYButton`, `Back`) through `script eval`; no test-only or debug hooks were added.
- Loaded Level 1 with `GameManager.LoadLevel(0, "Level_01_Entrance")` and waited longer than the 3.4 s intro banner before capturing gameplay.
- Captured with the Editor's Game View at each requested size:

```bash
unity command capture game_view --width <w> --height <h> --output-path /tmp/opencode/baseline/<screen>_<w>x<h>.png
```

- The capture size changes the real Game View render target, so `CanvasScaler` and `SafeAreaFitter` lay out at that resolution. This was verified by comparing 1280×720 and 2400×1080 captures.
- Win and lose were shown in isolation after loading a fresh level and freezing `Time.timeScale` to 0, so the HUD could not end the run underneath the card:
  - Win: `HudController.ShowWin(2, 140, 60, 0)`.
  - Lose: `HudController.ShowLose(85, "Pranks 1/3  ·  Chaos 85/120")`.
  - These are layout captures with representative values. The run-summary line reflects the freshly loaded level (`TIME 0:04`), not a completed run.
- The Editor was restored afterwards: Game View unmaximized, Play Mode stopped, `Boot` scene open again.

---

## 3. Capture inventory

All files are outside the repository under `/tmp/opencode/baseline/`. Each screen was captured at 1280×720, 1920×1080, 2400×1080, and 1440×1080.

| Screen | 1280×720 | 1920×1080 | 2400×1080 | 1440×1080 |
| --- | --- | --- | --- | --- |
| Main menu | `/tmp/opencode/baseline/menu_1280x720.png` | `/tmp/opencode/baseline/menu_1920x1080.png` | `/tmp/opencode/baseline/menu_2400x1080.png` | `/tmp/opencode/baseline/menu_1440x1080.png` |
| Level select | `/tmp/opencode/baseline/levels_1280x720.png` | `/tmp/opencode/baseline/levels_1920x1080.png` | `/tmp/opencode/baseline/levels_2400x1080.png` | `/tmp/opencode/baseline/levels_1440x1080.png` |
| Shop | `/tmp/opencode/baseline/shop_1280x720.png` | `/tmp/opencode/baseline/shop_1920x1080.png` | `/tmp/opencode/baseline/shop_2400x1080.png` | `/tmp/opencode/baseline/shop_1440x1080.png` |
| Settings | `/tmp/opencode/baseline/settings_1280x720.png` | `/tmp/opencode/baseline/settings_1920x1080.png` | `/tmp/opencode/baseline/settings_2400x1080.png` | `/tmp/opencode/baseline/settings_1440x1080.png` |
| How to play | `/tmp/opencode/baseline/howtoplay_1280x720.png` | `/tmp/opencode/baseline/howtoplay_1920x1080.png` | `/tmp/opencode/baseline/howtoplay_2400x1080.png` | `/tmp/opencode/baseline/howtoplay_1440x1080.png` |
| Level 1 gameplay | `/tmp/opencode/baseline/gameplay_1280x720.png` | `/tmp/opencode/baseline/gameplay_1920x1080.png` | `/tmp/opencode/baseline/gameplay_2400x1080.png` | `/tmp/opencode/baseline/gameplay_1440x1080.png` |
| Win panel | `/tmp/opencode/baseline/win_1280x720.png` | `/tmp/opencode/baseline/win_1920x1080.png` | `/tmp/opencode/baseline/win_2400x1080.png` | `/tmp/opencode/baseline/win_1440x1080.png` |
| Lose panel | `/tmp/opencode/baseline/lose_1280x720.png` | `/tmp/opencode/baseline/lose_1920x1080.png` | `/tmp/opencode/baseline/lose_2400x1080.png` | `/tmp/opencode/baseline/lose_1440x1080.png` |

Review sheets (2×2 per screen) are also under `/tmp/opencode/baseline/_contact_<screen>.png`.

---

## 4. Visual observations

### Main menu

- **No clipping or overlap** at any of the four sizes. The `MONKEY PRANK` title auto-sizes and fits inside its 800×220 card.
- At **1440×1080** the left column (logo, progress, daily challenge) takes most of the left half, the six equal-width buttons sit against the right edge, and the monkey is partly hidden behind the daily card. It is tight but readable.
- At **2400×1080** the fixed 800-unit left column and 400-unit right buttons leave a very wide empty center; the mascot is small. This is a composition problem, not a clipping problem.
- The six menu buttons are all the same width and weight, so `PLAY`, `LEVELS`, `SHOP`, `HOW TO PLAY`, `SETTINGS`, and `QUIT` have no visual hierarchy.

### Level select

- **No clipping** at any size. The 4×3 grid and `BACK` button fit.
- At **1440×1080** the star-rule lines are the smallest important text in the build (roughly 11–14 px equivalent). Level 1’s `ENTRANCE PLAZA` title wraps to two lines.
- At **2400×1080** the modal stays at its fixed reference width, so it occupies the middle third of the screen and the text is small relative to the display.

### Shop

- **No clipping** at any size. The 3×2 skin grid, `SKINS`/`UPGRADES` tabs, and `BACK` button fit.
- At **1440×1080** the cards are readable but small; at **2400×1080** the modal leaves large side margins.
- The shop is a flat card grid: no 3D preview, no selected/locked emphasis beyond button tint, and no next-unlock card.

### Settings

- **No clipping** at any size. The stacked rows, `RESET PROGRESS`, and `BACK` fit, including the taller 1440×1080 card.
- The rows are all the same cream bar with no grouping or icons; the destructive `RESET PROGRESS` is the only strong color.

### How to play

- **No clipping** at any size. The two-column icon-card grid and the gold `GOAL` banner fit at 1440×1080 and 2400×1080.
- At **2400×1080** the fixed-width card leaves wide margins; at **1440×1080** the rows grow but remain inside the card.

### Level 1 gameplay

- **No clipping** at any size. The mission card, chaos meter, coin pill, help/pause buttons, joystick, action cluster, and prompt all stay inside the frame.
- At **1440×1080** the prompt pill (`Plant the cushion`) sits left of `SNEAK`/`PRANK` and above the bottom edge; **the audit’s ~30 px prompt/`CrouchButton` overlap was not reproduced with this short prompt**. A longer prompt string remains a risk, so the planned `LayoutMath.PromptY` guard is still warranted.
- At **2400×1080** the action cluster is comfortably inside the right edge, but the HUD elements are small relative to the screen because the canvas uses a fixed reference size.
- The HUD is entirely flat cream cards: no grouping frame, no press depth, no icon+label hierarchy beyond the existing buttons.

### Win panel

- **No clipping** at any size. At **1440×1080** the tall card fits between the top and bottom edges; at **2400×1080** it is small but complete.
- The “stars” are three diamonds, the card is text-heavy, and there is no photo, ribbon, reward reveal, or mastery progress bar.

### Lose panel

- **No clipping** at any size. At **1440×1080** the card fits; at **2400×1080** it is small but complete.
- The card is a plain cream panel with a red `BUSTED!` heading, a two-line summary, and two buttons; it has no ribbon, mascot reaction, or retry ceremony.

### Cross-cutting issues

| Issue | Where | Severity | Note |
| --- | --- | --- | --- |
| Fixed-width cards do not scale up at 20:9 | Menu, levels, shop, settings, how-to-play, win/lose | Medium | Large empty side margins; text looks small at 2400×1080 |
| Menu hierarchy is flat | Main menu | High | Six equal-width buttons; no Continue card; mascot partly hidden |
| Level-card rules are tiny | Level select, 1440×1080 | Medium | ~11–14 px equivalent; below comfortable mobile reading size |
| Prompt overlap is latent, not reproduced | Gameplay, 1440×1080 | Medium | Short prompt fits; longer strings can still collide with `CrouchButton` |
| Result panels have no ceremony | Win/lose | High | Diamonds instead of stars; no photo, ribbon, reward, or next-goal progress |
| All panels share one flat cream treatment | Every screen | High | No chunky outline, ribbon, gloss, sticker, or press depth |

---

## 5. Performance baseline

**Method:** Editor Profiler, Mobile quality, Level 1, 1280×720, 180 frames, Game View maximized, Profiler modules `CPU`, `Rendering`, `Memory`, frames 1–179 analyzed. Capture: `/tmp/opencode/baseline/level1_mobile_max.data` (session `1b5326fb`).

| Counter | Median | p95 | Min | Max |
| --- | ---: | ---: | ---: | ---: |
| Draw calls | **1,623** | 1,643 | 1,595 | 1,710 |
| Triangles | **555,557** | 562,249 | 545,311 | 562,611 |
| SetPass calls | **70** | 71 | 69 | 164 |
| CPU total frame time | **19.372 ms** | 33.472 ms | 14.04 ms | 323.7 ms |
| GC allocated per frame | **14,069 B** | 40,425 B | 13,757 B | 2,068,658 B |

A second sample with the Game View not maximized produced draw calls **1,626**, triangles **554,865**, SetPass **74**, CPU **16.677 ms**, and GC **14,605 B** median. The draw-call and triangle medians are stable; CPU varies with Editor load.

### Comparison with the 4 December audit

| Metric | Audit (4 Dec) | This baseline | Delta |
| --- | ---: | ---: | --- |
| Draw calls | 1,027 | 1,623 | +596 |
| Triangles | ~331,500 | 555,557 | +224k |
| SetPass calls | 115 | 70 | −45 |
| CPU total | 16.3 ms | 19.4 ms | +3.1 ms |
| GC/frame | 20.8 KB | 14.1 KB | −6.7 KB |

**Why the draw-call and triangle numbers differ:** the current Profiler `Rendering` counters include the shadow pass, while the audit’s lower numbers are consistent with a main-pass-only count (Game View Stats or Frame Debugger). A control recording with all scene lights set to `LightShadows.None` produced:

| Counter | Median | p95 |
| --- | ---: | ---: |
| Draw calls | **770** | 815 |
| Triangles | **254,261** | 254,497 |
| SetPass calls | **68** | 115 |
| CPU total | **16.345 ms** | 26.087 ms |
| GC/frame | **13,989 B** | 27,785 B |

The shadow pass therefore accounts for roughly **853 draw calls** and **301k triangles** in this scene. The audit’s 1,027 / 331k sits between the shadow-off and full-frame samples, so it is not directly comparable without knowing its exact counter. **Use the same `Render/Draw Calls Count` and `Render/Triangles Count` counters for every future phase comparison.**

**Caveat:** these are Linux Editor numbers on a desktop, not device FPS or thermal data. They are valid for relative before/after comparison only.

---

## 6. Environment and limitations

- **No physical Android device or `adb`** is available. On-device FPS, frame-time p95, thermal throttling, battery, cold start, crash-free rate, and notch/cutout safe areas remain unmeasured.
- Captures are Editor Game View renders, not device screenshots. They exercise the same runtime UGUI layout, but not hardware scaling or cutouts.
- Win and lose were invoked through their public `HudController` methods with representative values after freezing time; they were not produced by a real end-of-run flow.
- The untracked AdMob/EDM files and the pre-existing modified `Packages/manifest.json`, `Packages/packages-lock.json`, and Android build profile were left untouched.
- No source, scene, package, level, balance, or save-schema changes were made. The only repository addition is this document.
- The running Editor’s in-memory company name was refreshed to the value already on disk; `ProjectSettings/ProjectSettings.asset` was not modified.

---

## 7. What the next phases must improve

1. **Menu hierarchy:** one hero `PLAY`, a `CONTINUE` card, a visible mascot, and restyled shop/settings entry points.
2. **4:3 and 20:9 layout:** move the prompt with `LayoutMath.PromptY`, scale the action cluster, and stop fixed-width cards from collapsing at 20:9.
3. **Result ceremony:** chunky stars, a polaroid photo, a red loss ribbon, reward reveal, and next-goal progress.
4. **Level briefing:** show objective, target pranks, chaos goal, time, and star rules before play.
5. **Readable type:** raise the level-card rules above the current ~11–14 px equivalent and add a consistent type scale.
6. **Performance:** keep draw calls ≤ baseline +10% and triangles ≤ baseline +5% while adding UI, particles, and world dressing; profile with the same counters.

These map directly to Phases 1–7 in `docs/VISUAL_UPGRADE_PLAN.md`.

---

## 8. Current verification (8 December 2026)

**Purpose:** confirm the full suite is still green on the current branch head. This
section is an addendum only. It does **not** replace sections 1–7, which remain the
frozen 5 December 2026 pre-upgrade baseline.

**Verified at:** `visual/professional-polish`, HEAD `fae5a9f`
(`fae5a9fe97d6fb1f0738d0111a30ed93c7816cbe`), Unity `6000.0.85f2`, Linux Editor.

**Context:** since the baseline commit `b2600a4`, 12 visual/UI and release commits
have landed (Phases 1–9 in `docs/VISUAL_UPGRADE_PLAN.md`). The suite has therefore
grown from the historical 208 + 32 totals to 277 + 42. No baseline captures or
profiler recordings were re-taken, because capturing now would record the
post-upgrade build rather than the pre-upgrade reference this document exists to
preserve.

| Suite | Command | Result | Raw output |
| --- | --- | --- | --- |
| EditMode | `unity command test run --mode editor --project-path .` | **277 / 277 passed**, 0 failed, 0 skipped | `/tmp/opencode/baseline-verify/editmode.txt` |
| PlayMode | `unity command test run --mode playmode --async-tests true --project-path .` | **42 / 42 passed**, 0 failed, 0 skipped, **68.95 s** | `/tmp/opencode/baseline-verify/playmode_start.txt` (`unity command test status`) |

**Acceptance status:** both suites are green at `fae5a9f`.

**Repository state:** the test runs made no source, scene, package, or asset
changes. The only working-tree changes are the pre-existing unrelated ones
(`Assets/Settings/Build Profiles/*`, `docs/PROGRESS.md`,
`docs/PROFESSIONALIZATION_AUDIT.md`), which were left untouched.

**Note on the original artifacts:** the `/tmp/opencode/baseline/` captures and
`level1_mobile_max.data` profiler recording referenced in sections 2–5 are no
longer present on disk (temporary storage was cleaned). The capture inventory,
observations, and profiler medians in those sections are preserved here as the
authoritative record.
