# Visual Upgrade Plan — Monkey Prank in the Zoo

## Version 3 — Master Development Prompt Pack (Toy Diorama)

**Document status:** current authoritative plan. This supersedes the 5 December
2026 single-part plan previously stored at this path. Appendix A keeps the
complete visual/product specification; Appendix B adds the hardened execution
workflow. Appendix A's audience wording has been reconciled with the project's
recorded general-audience (13+) decision, its historical test counts are
labelled as baseline data, and the package-ID typo in Appendix B has been
corrected.

**Purpose:** one authoritative working pack that preserves the complete original visual design brief while adding the optimized coding-agent safeguards and execution discipline.

**Updated:** 8 December 2026  
**Repository:** `/home/hridoy/zoo-chaos-monkey`  
**Branch:** `visual/professional-polish`  
**Engine:** Unity 6 LTS `6000.0.85f2`, Android, URP  
**Current build:** 1.1.0 (code 2); the visual release bump belongs to Prompt 10.

### Current execution status

Phases 0–9 are implemented on `visual/professional-polish`. Prompt 10 is the
only remaining phase and stays blocked until signing, physical-device
validation, GitHub Pages deployment, and Play Console declarations are complete.

| Phase | Status | Evidence |
| --- | --- | --- |
| 0. Baseline and guardrails | ✅ Complete | `docs/VISUAL_BASELINE.md`; `b2600a4` |
| 1. Toy Diorama UI kit | ✅ Complete | `0fb6a75` |
| 2. Boot/loading screen | ✅ Complete | `ed65dbf`, `3ed9c07` |
| 3. Main menu recomposition | ✅ Complete | `522db5b` |
| 4. In-level HUD v2 | ✅ Complete | `afecaef` |
| 5. Level briefing and first 60 seconds | ✅ Complete | `254aaa6` |
| 6. Win/lose ceremony | ✅ Complete | `25e9e87` |
| 7. World dressing and lighting | ✅ Complete | `5a3dfb2` |
| 8. Store assets and ASO | ✅ Complete | `2100de2` |
| 9. General-audience ads | ✅ Gated implementation complete: optional win-card rewarded ad and capped between-level interstitials. Banner, native, app-open, and rewarded-interstitial formats remain disabled pending separate approval and testing. | `a503093`, `c3621ff` |
| 10. Device QA and release | ⛔ Blocked: needs release signing, physical-device QA, live privacy URL, and Play Console declarations. | — |

**Current test snapshot (8 December 2026):** 277 EditMode passed and 42
PlayMode passed. The 208 EditMode / 32 PlayMode figures inside Appendix A are
the historical 5 December baseline recorded in `docs/VISUAL_BASELINE.md`, not
the current totals.

**How to continue:** start only Prompt 10, and only after its gates pass. If a
future visual change requires an earlier phase, reopen that phase prompt and
treat Appendix A as the visual authority and Appendix B as the execution
workflow. Do not re-run completed phases blindly.

---

## How to use this pack

1. Give the coding agent the **Master Instructions** below once at the start of the project.
2. Keep this complete file available as project context.
3. Execute only one phase prompt at a time, in order, unless the dependency table explicitly permits parallel work. In this repository, phases 0–9 are already complete; use the status table above before choosing a prompt.
4. Before each phase, tell the agent:  
   `Execute Prompt N from Appendix B. Treat Appendix A as the authoritative visual/product specification.`
5. Do not proceed until the current phase's acceptance criteria pass and the agent provides evidence.

## Authority and conflict rules

- **Visual design, exact values, screen content, art direction, benchmark interpretation, and intended product behavior:** Appendix A (the original Visual Upgrade Plan) is authoritative. Do not silently simplify or omit its requirements.
- **Repository safety, Git handling, verification, tests, resource lifecycle, evidence reporting, and implementation procedure:** Appendix B (the optimized prompt pack) supplies the stronger execution safeguards.
- **Where the two differ:** preserve the original visual/product requirement unless it would violate an explicit safety, child-directed, privacy, platform-policy, gameplay-preservation, or repository-protection constraint. Explain the conflict and stop for a decision rather than silently changing scope.
- **Do not treat the two appendices as alternatives.** Appendix A is the complete specification; Appendix B is the implementation workflow and hardened prompt set.

## Master Instructions — prepend to every coding-agent task

You are a senior Unity 6 LTS engineer, technical artist, UI/UX implementer, and Android QA engineer working on **Monkey Prank in the Zoo**.

### First: inspect, do not assume
- Confirm the repository root and current branch.
- Read the project audit, progress notes, visual upgrade plan, relevant phase documentation, and the actual scripts/scenes/assets/tests before editing.
- Inspect `git status`, including staged, unstaged, untracked, and ignored files where relevant.
- Verify the Unity version, build target, package ID, namespace, existing test counts, current scene flow, and actual APIs from the repository. Treat values in old prompts as expected baselines, not proof of current state.
- Do not assume a command exists. Check the available tooling and use the project's documented test/build procedure.

### Protect existing work
- Never discard, overwrite, reset, clean, stash, or commit user changes unless explicitly authorized.
- Preserve all pre-existing untracked files, especially AdMob/EDM files and release configuration.
- Create the requested branch only if it does not already exist; if the working tree or branch state makes that unsafe, stop and report why.
- Keep changes phase-scoped and minimal. Do not perform unrelated refactors or reformat whole files.

### Product invariants
- Do not change gameplay balance, level definitions/objectives, core mechanics, save schema, or progression semantics.
- Preserve package ID `com.zoochaos.monkeyprank` and C# namespace `ZooChaos` unless the repository owner explicitly authorizes a change.
- Preserve test-facing names and public APIs, including `PrankButton`, `JumpButton`, `ThrowButton`, `CrouchButton`, `PausePanel`, `WinPanel`, `LosePanel`, and `LevelsScreen`.
- Do not invent features, levels, scenes, rewards, ad behavior, store claims, or release status.
- Use original or properly licensed assets. Include font and asset license files. Never ship unlicensed fonts/art/audio.

### Implementation discipline
- Read callers before changing shared APIs. Preserve backward compatibility or provide a safe migration.
- Respect Unity lifecycle, scene ownership, event subscription/unsubscription, coroutine cancellation, object pooling, and texture/RenderTexture cleanup.
- Avoid per-frame allocations and avoid creating duplicate systems when an existing project system can be reused.
- Use unscaled time for UI transitions where specified; respect `SaveData.reduceMotion`, Low quality settings, safe areas, and all existing pause/hit-stop ownership.
- Keep UI touch targets, text sizes, aspect-ratio behavior, and all four required screenshot resolutions from Appendix A.
- Do not add network calls, ads, IAP, analytics, or third-party SDKs unless the relevant gated phase is explicitly approved. A general-audience label does not automatically mean all users are adults; apply child/age-related requirements wherever the actual audience, content, region, or law makes them applicable.

### Verification and evidence
- Run the relevant EditMode and PlayMode tests after each phase; run the full suite before declaring a phase complete.
- Add focused tests for new pure helpers and meaningful state transitions.
- Capture before/after screenshots at **1280×720, 1920×1080, 2400×1080, and 1440×1080** for every UI phase. Also test real 4:3 and ultrawide behavior where specified.
- Compare performance using the same conditions as the baseline. Never claim a metric without recording it.
- Inspect screenshots at full size and thumbnail size. Check clipping, safe areas, overlaps, text legibility, touch targets, and mascot visibility.
- Do not fabricate screenshots, test results, profiler numbers, device results, policy approval, URLs, or release evidence.

### Required phase report
At the end of each phase, report:
1. **Status:** PASS, PARTIAL, FAIL, or BLOCKED.
2. Files changed and why.
3. Tests run, exact commands, and actual pass/fail counts.
4. Screenshot paths and resolutions.
5. Performance measurements, if applicable, compared with baseline.
6. Known defects, deferred work, and risks.
7. Confirmation that gameplay, save schema, package ID, namespace, and protected user files remain unchanged.
8. The exact next phase that is safe to start.

Do not say a phase is complete if any acceptance criterion is unverified. Use BLOCKED when a required tool, device, asset, approval, or baseline is unavailable.

---

## Phase execution gate

A phase may start only when:
- its dependencies have passed;
- the repository is in a known, safe state;
- required source files and tools are available;
- the prior phase's report and evidence are present.

Stop immediately if:
- existing user work may be overwritten;
- tests cannot be run or their results cannot be trusted;
- a required API or project behavior is unclear;
- the change risks gameplay, save compatibility, privacy, child safety, or release integrity;
- the visual result cannot meet the stated acceptance criteria without changing scope.

---

## Appendix A — Original visual/product specification (preserved)

The following is the complete original **Visual Upgrade Plan — Monkey Prank in the Zoo**. Its detailed benchmark analysis, visual grammar, gap analysis, Toy Diorama tokens, exact visual values, phase requirements, and original acceptance criteria are retained as the design authority.

---

# Visual Upgrade Plan — Monkey Prank in the Zoo

**Date:** 5 December 2026  
**Baseline:** 1.1.0 (code 2), 208 EditMode + 32 PlayMode tests green, brand already renamed. This is the historical 5 December 2026 baseline; see “Current execution status” above for the 8 December snapshot (277 EditMode / 42 PlayMode).  
**Benchmark:** 13 owner-supplied screenshots from a competing monkey sandbox game  
**Purpose:** move the presentation from “clean prototype” (audit visual polish 3/5) to “credible premium cartoon game” without copying the benchmark’s monetization or changing the authored stealth design.

---

## 1. What the benchmark actually does well

The benchmark is a first-person sandbox; this game is a third-person authored stealth-comedy. Do **not** copy the camera, open-world scope, RPG stats, or monetization. Copy the **presentation craft**.

| # | Screenshot | What it proves | Transferable idea for this game |
| ---: | --- | --- | --- |
| 1 | “You Lose” red ribbon with Close / Revive | A loss can be a designed moment, not a form | Red ribbon `BUSTED!`, one clear retry, optional future revive slot |
| 2 | Pre-level VS card (Monkey vs Keeper, hearts, attack, banana cost, Play) | Stakes are shown before play | Level briefing: objective, target pranks, chaos goal, time, 3-star rules, Play |
| 3 | Gameplay HUD with world banners, quest card, action wheel | Busy can still be readable when grouped | Corner grouping, icon+label buttons, world-space challenge signage |
| 4 | “Rate Us” with 1–4 / 5 split | Personality in copy | Neutral in-app review after a positive moment — **not** the 1–4 gate |
| 5 | “Rewards” item reveal with Claim | Reward ceremony | Daily/golden-banana/win bonus reveal with large item art and one CTA |
| 6 | Polaroid result card with photo, hearts, bananas, milestone bar | Results can be shareable | Win card as a scene photo + stars + coins + mastery milestone |
| 7 | Gameplay quest card with character portrait | A face makes a task memorable | Objective card with keeper/monkey portrait and reward preview |
| 8 | “Unlock all weapon — 50% OFF” | Offer presentation | **Do not copy.** No fake urgency, no real-money offer to children |
| 9 | Loading screen with painted key art and progress bar | Loading is a brand moment | Boot loading screen with key art, tip, progress |
| 10 | Skins shop with 3D preview, tabs, locks, prices, Selected | Collection feels tangible | 3D skin preview, tab icons, owned/locked/selected states |
| 11 | Cage-start scene with “Start” | A staged opening sells the fantasy | Briefing card or short diegetic entrance shot |
| 12 | “MONKEY PRO” bundle (Outfits / Remove Ads / Weapons) | Bundle merchandising | **Do not copy.** Remove-ads IAP is deferred; general-audience product |
| 13 | Second loading screen variant | Consistent loading language | Same loading layout, rotating tips |

### The visual grammar behind it

1. **Toy-box shape language.** Thick dark outlines, 18–32 px radii, layered shadows, glossy top highlights, paper/wood/ribbon materials.
2. **One job per corner.** Currency top-left, quest top-right, movement bottom-left, actions bottom-right, primary CTA centered.
3. **Icon + label, always.** Every action button has a silhouette icon and a short word; no icon-only controls except pause/settings/close.
4. **Diegetic goals.** “Today’s Challenge”, “Rent for…”, quest portraits, and world signs make the level feel authored.
5. **Ceremony.** Rewards and results get a dedicated card, a large item/photo, a pop, and one CTA.
6. **Character voice.** The monkey speaks in short, playful lines; the UI has a mascot, not just labels.
7. **Full-bleed composition.** No letterboxing; safe-area handling; the scene is the background, not a texture behind a spreadsheet.
8. **Juice.** Scale pops, ribbon sway, coin fly, star burst, confetti, button press offset.

### What not to copy — and why

| Benchmark pattern | Why it is wrong here |
| --- | --- |
| Top ad overlay (Meta/Reddit banners) | General-audience release: no banners, no gameplay ads, no third-party ad strip |
| “50% OFF”, “Unlock All BOT 2,100”, “MONKEY PRO BOT 3,500” | Real-money pressure aimed at children; remove-ads IAP deferred |
| “Rate Us” 1–4 vs 5-star gate | Review manipulation smell and Play policy risk; use neutral in-app review |
| Hearts/attack RPG stats | Not this game’s design; would imply combat balance that does not exist |
| “Rent for 03:16” timers | Artificial pressure; clashes with authored stealth pacing |
| Open-world “dozens of animals” promise | Scope trap; the audit already says do not chase it |
| First-person monkey hands | Camera and control redesign; violates the “no core gameplay change” constraint |

---

## 2. Gap analysis: benchmark vs this build

| Area | Benchmark | Current build | Gap | Priority |
| --- | --- | --- | --- | --- |
| Boot / loading | Painted key art, progress, tip | No loading screen; Boot scene goes straight to menu | First impression is a blank flash | **P0** |
| Main menu | Hero mascot, big Play, daily card, shop, settings | Cream cards + six equal buttons; text wordmark; mascot partly hidden | No hierarchy, no hero moment | **P0** |
| In-level HUD | Corner grouping, portraits, world signs, action wheel | Functional cream cards; prompt overlaps at 4:3; flat buttons | Reads as prototype, not product | **P0** |
| Level intro | VS/briefing card with stakes | Text banner that fades | Player starts without a plan | **P0** |
| Win / lose | Ribbon, polaroid, reward ceremony | Plain cream card, diamond “stars”, text-heavy | No payoff | **P0** |
| Shop | 3D preview, tabs, locks, selected | Flat grid of monkey-head badges | Collection has no desire | **P1** |
| World dressing | Banners, quest props, photo spots | Good procedural worlds; signage is sparse | Levels lack authored landmarks | **P1** |
| Store assets | Full-bleed screenshots with captions | 1280×720, no captions, flat feature graphic | Weak conversion | **P1** |
| Motion | Pops, ribbons, coins, confetti | Minimal | No game feel | **P1** |
| Typography / icons | Rounded heavy display, thick icons | TMP default + thin generated icons | Generic | **P1** |
| Ads / IAP | Aggressive | None (correct for now) | Must stay general-audience appropriate | **P2 / gated** |

**Audit mapping:** this plan closes gaps #5 (first 60 seconds), #6 (visual identity), #9 (store listing), #12 (accessibility), #16 (4:3 overlap), and supports #4 (draw calls) and #20 (in-app review). It does **not** replace the audit’s signing, device, analytics, or privacy gates.

### What the current build looks like

- **Menu at 1280×720 and 1440×1080:** the `MONKEY PRANK` title fits and the 3D sign does not overflow, but the cream logo/progress/daily cards cover most of the diorama, six equal-width buttons flatten the hierarchy, and the mascot is not staged as the hero.
- **Level 1 gameplay:** the HUD is legible and the control layout is sensible, but every panel is the same flat cream card, the action buttons have no grouping or press depth, there is no level briefing, and the prompt pill overlaps `CrouchButton` at 4:3.
- **Win/lose:** both are plain cream cards with text rows; the “stars” are diamonds; there is no photo, ribbon, reward ceremony, or next-goal progress.
- **Store assets:** eight 1280×720 screenshots with no captions and a text-only feature graphic; they do not read as a premium cartoon game at thumbnail size.
- **What is already strong:** authored objectives, star breakdown, daily challenge, tutorial, safe-area handling, readable icons, and a coherent procedural palette. The plan builds on those rather than replacing them.

---

## 3. Target art direction: “Toy Diorama”

### Pillars

- **Chunky:** thick outlines, rounded corners, readable silhouettes.
- **Warm:** cream paper, banana yellow, tangerine, leaf green, berry red, grape purple.
- **Alive:** idle mascot, ribbon sway, coin fly, star pop, confetti.
- **Readable:** one job per corner, icon + label, minimum 20 px text at 1080p.
- **Safe:** playful, non-pressuring copy; no pressure timers; no gambling-adjacent visuals.

### Tokens

| Token | Value | Use |
| --- | --- | --- |
| `Ink` | `#2A241C` | Outlines, body text on cream |
| `Cream` | `#FFF6E5` | Paper cards |
| `Paper` | `#FFFFFF` | Polaroid / inner card |
| `Banana` | `#FFC93C` | Primary CTA |
| `Tangerine` | `#FF8C42` | Prank / chaos |
| `Leaf` | `#2E8B57` | Success / next |
| `Sky` | `#4EA5D9` | Throw / info |
| `Berry` | `#E64C4C` | Lose / danger |
| `Grape` | `#6B4FA0` | Rewards / how-to-play |
| `Wood` | `#8B5E3C` | Diegetic frames |
| `Outline` | `Ink` at 4–6 px | All chunky panels |
| `Shadow` | `#1A140F` at 22% | Offset y −10 |

### Shape and material rules

- **Panels:** shadow layer → cream fill → 1 px inner white highlight → 4 px ink outline.
- **Primary button:** shadow → banana base → top gloss (white 35%) → 6 px bottom edge → ink label + 2 px outline. Press moves down 6 px.
- **Ribbon:** center plaque + two folded ends; 6–8° tilt allowed on lose/win only.
- **Modal frame:** grape or cream card with a contrasting inner border (benchmark uses blue on purple).
- **Sticker:** rotated 8–12°, e.g. `NEW BEST`, `DAILY`, `x2`.
- **Milestone bar:** dark track, yellow fill, flag pips with `3` / `5` labels.

### Typography

- **Display:** heavy rounded sans, all caps, 72–96 px at 1080p.
- **Title:** 48–56 px.
- **Body:** 28–32 px.
- **Caption:** 22–24 px; never below 20 px at 1080p.
- **Scene text:** white with 2 px ink outline; add a soft shadow.
- **Font:** use an SIL OFL rounded family (e.g. Fredoka or Baloo 2) if it can be added with a TMP font asset and license file; otherwise keep TMP default but use bold + outline + spacing. Do not ship an unlicensed font.

### Layout rules

- Safe margin: 48 px at 1080p, 24 px on small screens.
- Touch target: minimum 96×96 at 1080p.
- 16:9 is the design target; 20:9 gets extra side margin; 4:3 moves the prompt above the action cluster and shrinks it.
- Never cover the mascot’s face on the menu; keep the right third clear.
- Use `SafeAreaFitter` for every new full-screen canvas.

### Motion rules

- Pop-in: scale 0.85 → 1.05 → 1.0 over 0.18 s.
- Button press: offset y −6 px, 0.06 s; release 0.08 s.
- Coin fly: 0.45 s bezier to the currency pill.
- Star pop: 0.25 s stagger 0.08 s.
- Confetti: 0.8 s, max 120 particles, disabled on Low quality and `reduceMotion`.
- All UI motion uses unscaled time and respects `SaveData.reduceMotion`.

---

## 4. Phase plan and copy-ready prompts

Each prompt is self-contained. Run them in order; do not start a phase until the previous phase’s acceptance criteria pass. Every prompt assumes the current repo and the constraints below.

**Global constraints for every prompt**

- Do not change gameplay balance, level definitions/objectives, core mechanics, save schema, package ID `com.zoochaos.monkeyprank`, or the `ZooChaos` namespace.
- Preserve test-facing names: `PrankButton`, `JumpButton`, `ThrowButton`, `CrouchButton`, `PausePanel`, `WinPanel`, `LosePanel`, `LevelsScreen`.
- Keep all existing EditMode and PlayMode tests green; add focused tests for new pure helpers.
- Do not commit the untracked AdMob/EDM files or production ad credentials.
- Do not add real-money offers, fake scarcity, review gating, gameplay banners, or forced ads.
- Capture at 1280×720, 1920×1080, 2400×1080, and 1440×1080 for every UI phase.

### Phase index

| Phase | Duration | Depends on | Output |
| --- | ---: | --- | --- |
| 0. Baseline & guardrails | 0.5 day | — | Baseline doc, captures, test record |
| 1. UI kit v2 | 2–3 days | 0 | `UITheme`, `UIMotion`, `UiStrings`, `LayoutMath`, chunky primitives |
| 2. Boot/loading screen | 1–2 days | 1 | Branded loading screen with key art |
| 3. Main menu recomposition | 2–3 days | 1, 2 | Hero menu, continue card, restyled shop/settings |
| 4. HUD v2 | 3–4 days | 1 | Corner-grouped HUD, fixed 4:3, juice |
| 5. Level briefing + first 60 s | 2–3 days | 1, 4 | Pre-level card, staged first prank |
| 6. Win/lose ceremony | 2–3 days | 1, 4 | Polaroid result, ribbon loss, reward slot |
| 7. World dressing & lighting | 3–5 days | 4, 6 | Landmarks, post, VFX, performance check |
| 8. Store assets & ASO | 2–3 days | 3, 4, 6, 7 | Icon, feature graphic, captioned screenshots |
| 9. General-audience ads | gated | 8 + signing/device/privacy/consent | Six standard AdMob formats evaluated; approved placements only |
| 10. Device QA & release | ongoing | 9 | Signed AAB, 3-device report, staged rollout |

---

### Prompt 0 — Baseline and visual-regression harness

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS (6000.0.85f2) Android game called "Monkey Prank in the Zoo". Read docs/PROFESSIONALIZATION_AUDIT.md, docs/VISUAL_UPGRADE_PLAN.md, and docs/PROGRESS.md first.

Constraints:
- Do not change gameplay balance, level definitions/objectives, save schema, package ID, C# namespace, or the untracked AdMob/EDM files.
- Preserve test-facing names: PrankButton, JumpButton, ThrowButton, CrouchButton, PausePanel, WinPanel, LosePanel, LevelsScreen.
- Keep the full EditMode and PlayMode suites green (208 + 32 at the historical baseline; 277 + 42 at the 8 December 2026 snapshot).

Goal: capture a visual and test baseline before any UI work.

Tasks:
1. Create branch `visual/professional-polish`.
2. Run `unity command test run --mode editor --project-path .` and `unity command test run --mode playmode --project-path .`; save the summaries to docs/VISUAL_BASELINE.md.
3. Capture the current menu, level 1 gameplay (after the intro banner has expired), win panel, lose panel, levels screen, shop, settings, and how-to-play at 1280x720, 1920x1080, 2400x1080, and 1440x1080. Save under /tmp/opencode/baseline/ and list every path in the doc.
4. Record the Editor profiler medians for level 1 at Mobile quality: draw calls, triangles, SetPass, CPU total, GC/frame. Use the method in audit section 2.
5. Add docs/VISUAL_BASELINE.md with the table, capture paths, and any overlap or clipping you observe.

Acceptance: all tests green; baseline doc exists; no source, scene, or package changes.
```

---

### Prompt 1 — Toy Diorama UI kit

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md section 3 and docs/PROFESSIONALIZATION_AUDIT.md section 5 first.

Goal: add a reusable "Toy Diorama" UI kit without changing the current screen structure or test-facing names.

Files:
- Assets/_Project/Scripts/UI/UITheme.cs (new)
- Assets/_Project/Scripts/UI/UIMotion.cs (new)
- Assets/_Project/Scripts/UI/UiStrings.cs (new)
- Assets/_Project/Scripts/UI/LayoutMath.cs (new)
- Assets/_Project/Scripts/UI/UIFactory.cs (extend; keep the existing public API)
- Assets/_Project/Tests/EditMode/UIThemeTests.cs (new)
- Assets/_Project/Tests/EditMode/LayoutMathTests.cs (new)

Tasks:
1. UITheme: static tokens for Ink, Cream, Paper, Banana, Tangerine, Leaf, Sky, Berry, Grape, Wood, Outline, Shadow; radii 18/24/32; outline widths 4/6; font sizes Display 88, Title 56, Body 30, Caption 22; spacing 8/16/24/32/48; minimum touch 96 at 1080p.
2. UIFactory additions:
   - `ChunkyPanel(parent, name, fill, outline, radius)` -> layered shadow (offset y -10, alpha .22), fill, inner highlight, 4 px outline; returns the fill Image.
   - `Ribbon(parent, name, text, fill, textColor)` -> header plaque with folded ends, bold text, outline.
   - `GlossyButton(parent, name, label, fill, textColor, onClick, size, icon = null)` -> shadow + base + top gloss + optional icon + label; press offset via a new `UiPress` component. Keep the existing `Button` method working.
   - `IconButton(parent, name, sprite, onClick, size)` -> circular chunky button.
   - `MilestoneBar(parent, name, fill, milestones)` -> progress bar with flag pips.
   - `Sticker(parent, name, text, fill)` -> rotated badge (e.g. NEW BEST).
   - `ApplyTextOutline(TMP_Text, color, width)` helper.
3. UIMotion: `PopIn(RectTransform, duration)`, `Pulse`, `Shake`, `FadeGroup`; unscaled time; skip when `SaveData.reduceMotion` is true.
4. UiStrings: centralize menu/HUD/result copy (brand, CTAs, tips). Do not localize yet; one source of truth.
5. LayoutMath: pure static methods:
   - `PromptY(float canvasHeight, float aspect)` keeps the prompt above the action cluster at 4:3 and 20:9.
   - `ActionClusterScale(float width, float height)`.
   - `SafeMargin(float width)`.
   Add tests for 16:9, 20:9, and 4:3.
6. Migrate `MenuController.BuildQuitConfirm` and the `HowToPlayView` card to `ChunkyPanel`/`GlossyButton` as a smoke test. Do not redesign layouts yet.
7. Keep `UIFactory.Panel`, `Button`, `ProgressBar`, `CardPanel`, and `ModalBackdrop` working unchanged for existing callers.

Acceptance:
- Menu, quit confirm, and how-to-play render without overlap at 1280x720 and 1440x1080.
- All existing tests green plus the new tests.
- No per-frame allocations in the new helpers; no `new` in `Update`.
- Capture before/after at /tmp/opencode/ui-kit/.
```

---

### Prompt 2 — Boot and loading screen

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 first.

Goal: add a branded boot/loading screen that turns the cold start into a professional first impression.

Files:
- Assets/_Project/Scripts/UI/LoadingScreen.cs (new)
- Assets/_Project/Scripts/UI/LoadingTips.cs (new, pure helper)
- Assets/_Project/Scripts/Core/GameBootstrap.cs
- Assets/_Project/Scripts/Core/SceneLoader.cs (only if progress needs clamping)
- Assets/_Project/Resources/ZooChaos/UI/LoadingKeyArt.png (new)
- Assets/_Project/Tests/EditMode/LoadingTipsTests.cs (new)
- Assets/_Project/Tests/PlayMode/BootFlowTests.cs (extend)

Tasks:
1. Create key art at 1920x1080: monkey with a banana in the foreground, giraffe and keeper with a flashlight in the background, warm dusk zoo. Generate or commission it; if unavailable, render a 3D still from MenuDiorama and save it as the fallback. Import as a Sprite (max size 2048, ASTC 6x6, no mipmaps for UI).
2. LoadingScreen MonoBehaviour:
   - Creates a ScreenSpaceOverlay Canvas with sortingOrder 100 and a SafeArea root.
   - Full-bleed key art with a cover crop (Image + mask/AspectRatioFitter), bottom gradient, wordmark "MONKEY PRANK" / "IN THE ZOO", "GETTING READY", chunky progress bar, tip line, and version.
   - `Show(string tip)`, `SetProgress(float)`, `Hide()` with a 0.25 s fade.
   - `DontDestroyOnLoad`; singleton; safe if duplicated.
   - Minimum visible time 1.2 s; progress clamped 0..1 and monotonic.
3. GameBootstrap: create the loading screen before `LoadMenuAfterBoot`, subscribe to `SceneLoader.LoadProgress` / `LoadCompleted` / `LoadFailed`, and hide it on completion. Ensure it survives the menu scene load.
4. GameManager.LoadMainMenu and LoadLevel already call SceneLoader; do not change gameplay flow.
5. LoadingTips: 8 short, friendly tips; `Pick(int seed)` deterministic; test no duplicates and length limits.
6. Add a "TIP" label and rotate one tip per load. No ads, no network, no gameplay pause.
7. PlayMode: boot from the Boot scene, assert the loading screen appears and hides, the menu loads, and there are no exceptions.

Acceptance:
- Cold boot shows key art + progress; no white flash; the menu appears after load.
- Works at 1280x720, 1920x1080, 2400x1080, and 1440x1080.
- Tests green; capture at /tmp/opencode/loading/.
```

---

### Prompt 3 — Main menu recomposition

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 first.

Goal: recompose the main menu into a hero layout with clear hierarchy and a visible mascot.

Files:
- Assets/_Project/Scripts/UI/MenuController.cs
- Assets/_Project/Scripts/UI/MenuDiorama.cs
- Assets/_Project/Scripts/UI/HowToPlayView.cs (restyle)
- Assets/_Project/Tests/PlayMode/* menu tests (extend)

Target layout at 1920x1080:
- Top-left: chunky wordmark plaque 720x210: monkey icon, "MONKEY PRANK" (auto-size 56-88), "IN THE ZOO / CARTOON STEALTH".
- Top-right: coin pill (banana icon + count) and two 72x72 icon buttons: settings gear and shop bag. Quit stays in settings or as a small text button.
- Right-center: leave the 3D monkey visible; do not cover it with cards. If needed, move the menu monkey to x = 2.6 and add a soft spotlight.
- Bottom-left: "CONTINUE" card 560x210: "LEVEL 3 / ENTRANCE MAYHEM", stars 2/3, objective line, and a glossy yellow "CONTINUE" button. If there is no progress, show "START ADVENTURE".
- Bottom-center-left: "DAILY CHALLENGE" card 480x190 with streak/best and "PLAY".
- Bottom-right: primary "PLAY" 360x110 yellow; secondary "LEVELS" 300x84 green; "SHOP" 300x84 blue; "HOW TO PLAY" 300x84 grape. Stack with 16 px gaps.
- Footer: "OFFLINE / v1.1.0" small.
- Remove the six equal-width buttons and the old progress card from the hero; move stats into the continue card and a compact "STARS 12/36" chip.

Tasks:
1. Refactor `BuildHome` into `BuildWordmark`, `BuildCurrencyRail`, `BuildContinueCard`, `BuildDailyCard`, `BuildPrimaryActions`, and `BuildFooter`.
2. Add a Continue card that uses `GameManager.Save.unlockedLevels`, `stars`, and the `LevelDatabase` display name. Tapping it loads the next uncompleted level.
3. Add a NextUnlock line: "3/5 stars to unlock Level 4" or "All levels unlocked".
4. Restyle `BuildLevelSelect`, `BuildShop`, `BuildSettings`, and `BuildHowToPlay` with `ChunkyPanel`, `Ribbon`, `GlossyButton`, and `Sticker`; keep the object names `LevelsScreen`, `ShopScreen`, and `SettingsScreen`.
5. Shop: add tab icons (SKINS/UPGRADES), a selected state (yellow outline + SELECTED sticker), a lock state (dim + lock icon + price pill), and a next-unlock card. Keep `BuySkin` and `BuyUpgrade` logic unchanged.
6. MenuDiorama: keep the orbit, but bias the monkey to the right third and add a subtle idle wave every 6-8 s; reduce camera speed by 20%.
7. Add `UiPress` to menu buttons and a soft click/pop.
8. Do not add new save fields.

Acceptance:
- 1280x720, 1920x1080, 2400x1080, and 1440x1080: no overlap; mascot visible; title fits.
- All menu actions still work; `LevelsScreen` exists; tests green.
- Capture menu, levels, shop, settings, and how-to-play at all four sizes.
```

---

### Prompt 4 — In-level HUD v2

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 first.

Goal: make the in-level HUD read like a premium cartoon game and fix the 4:3 overlap.

Files:
- Assets/_Project/Scripts/UI/HudController.cs
- Assets/_Project/Scripts/UI/LayoutMath.cs
- Assets/_Project/Scripts/UI/UIFactory.cs (use the kit)
- Assets/_Project/Tests/EditMode/LayoutMathTests.cs
- Assets/_Project/Tests/PlayMode/HudFeedbackPlayModeTests.cs, PrankButtonTests.cs, TouchInputTests.cs

Target layout:
- Top-left: 72x72 pause icon button, then a coin pill (banana + count) and a small "LEVEL 3 / ENTRANCE" chip.
- Top-center: objective ribbon 620x84 with "MISSION" + one-line objective; below it a chaos meter 560x28 with a segmented fill and a target flag.
- Top-right: 360x150 quest card with a keeper/monkey portrait (use a generated portrait or a 3D render; fall back to a monkey-head icon), objective line, reward preview, and progress; threat indicator below. Keep it out of the notch.
- Bottom-left: joystick 300x300 with a chunky base and a "MOVE" label that hides while active.
- Bottom-right: action cluster: PRANK 200x200 primary (orange), JUMP 140x140 (green), THROW 130x130 (blue) with a cooldown ring, SNEAK 120x120 (muted). Keep the names PrankButton, JumpButton, ThrowButton, CrouchButton.
- Bottom-center: prompt pill 620x72 at a computed Y above the cluster; at 4:3 move it above the joystick and reduce width to 520.
- Combo: chunky ribbon at center with "COMBO x2" and a pop.
- Timer: inside the objective ribbon, red pulse under 30 s.
- Hearts: 3 chunky hearts with a lost-heart animation.
- Add a small "NEXT AD AFTER 3 LEVELS" transparency line in the pause panel only when the ad adapter reports interstitials enabled; hide it in the stub/offline build. Never put an ad countdown in gameplay.

Tasks:
1. Rebuild `BuildTopBar` into `BuildPauseRail`, `BuildObjectiveRibbon`, `BuildQuestCard`, and `BuildChaosMeter`.
2. Rebuild `BuildTouchControls` with `ChunkyPanel`/`GlossyButton`, but keep the same input queue calls and object names.
3. Use `LayoutMath.PromptY` and `ActionClusterScale` for responsive placement; add tests for 16:9, 20:9, and 4:3.
4. Replace per-frame string formatting with cached `TMP_Text.SetText` calls; no allocations in `Update`.
5. Add `UIMotion.Pop` on combo, star, heart loss, and coin gain; respect `reduceMotion`.
6. Keep `PausePanel`, `WinPanel`, and `LosePanel` names and behavior.
7. Re-run the 4:3 capture that previously overlapped; assert no overlap.

Acceptance:
- No overlap at 1440x1080; no clipping at 2400x1080.
- All input tests green; PrankButton still triggers; cooldown works.
- GC/frame is not worse than baseline; capture gameplay at all four sizes.
```

---

### Prompt 5 — Level briefing and first 60 seconds

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 first.

Goal: add a pre-level briefing card and stage the first 60 seconds without changing level objectives or balance.

Files:
- Assets/_Project/Scripts/UI/LevelBriefing.cs (new)
- Assets/_Project/Scripts/UI/HudController.cs
- Assets/_Project/Scripts/Levels/LevelController.cs (only Start/flow)
- Assets/_Project/Tests/EditMode/LevelBriefingTests.cs (new)
- Assets/_Project/Tests/PlayMode/LevelSmokeTests.cs (extend)

Card:
- Dim backdrop + chunky card 980x720.
- Ribbon "LEVEL 3 / ENTRANCE MAYHEM".
- Left portrait: monkey; right portrait: keeper; "VS" between.
- Rows: OBJECTIVE (summary), TARGET PRANKS (x/y), CHAOS GOAL (n), TIME (m:ss), STARS (3 thresholds).
- Tip line from `LevelDefinition.tutorialHint` or a zone tip.
- Big yellow "PLAY" button; small "SKIP" text button.
- Pauses `Time.timeScale = 0`; on Play restore 1 and start; on Skip do the same.
- Show once per level entry; skip on the first-run tour, because the tour already pauses and explains controls.

Tasks:
1. Implement `LevelBriefing.Show(LevelDefinition, Action onDismiss)`; build it with the UI kit.
2. In `LevelController.Start`, call `Hud.TryShowBriefing()` before `ShowBanner`; if `GuidedTour.ShouldShow(save)` is true, skip the briefing so the tour owns onboarding.
3. Ensure the briefing does not break hit-stop, pause, or win/lose; restore `Time.timeScale` correctly.
4. First 60 seconds: in Level 1, move one prank prop within 6 m of spawn and add a "TRY THE SPARKLE BUTTON" prompt; do not change targetPranks, requiredChaos, timeLimitSeconds, or star thresholds.
5. Add a first-prank confetti/pop and a coin fly; reuse `PrankEffectsRunner`.
6. Tests: `LevelBriefingTests` for `ShouldShow` pure logic; PlayMode asserts the briefing appears, Play dismisses it, the level state is Playing, and there is no timeScale leak.

Acceptance:
- The briefing appears on level entry, dismisses cleanly, and never blocks input after Play.
- No level-definition changes; tests green; capture at 16:9 and 4:3.
```

---

### Prompt 6 — Win/lose ceremony

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 first.

Goal: turn win/lose into a reward ceremony with a polaroid result card.

Files:
- Assets/_Project/Scripts/UI/HudController.cs
- Assets/_Project/Scripts/UI/ResultPhoto.cs (new)
- Assets/_Project/Scripts/UI/UIFactory.cs (kit)
- Assets/_Project/Tests/EditMode/ResultRulesTests.cs (new)
- Assets/_Project/Tests/PlayMode/ResultsAndGuidancePlayModeTests.cs

Win:
- Chunky cream card 900x860 with a white polaroid frame at the top: a 512x288 scene photo captured at win (new `ResultPhoto.Capture`), level name, 3 chunky stars, chaos, coins, mastery progress bar, and a "NEW BEST" sticker.
- Buttons: "NEXT LEVEL" yellow 480x96; "REPLAY" green 220x76; "MENU" muted 220x76.
- Optional rewarded "DOUBLE COINS" button with a video icon: hidden unless `IAdService` is ready and `!RemoveAds`; the stub keeps it hidden. Reward = `GameConfig.rewardedAdCoins`, once per win.
- Keep the `WinPanel` name and `ShowWin` signature.

Lose:
- Red ribbon "BUSTED!" at the top, sad mascot, tip line, progress summary, "TRY AGAIN" yellow, and "MAIN MENU" muted.
- Optional "REVIVE" slot hidden by default; do not implement gameplay revive yet.
- Keep the `LosePanel` name and `ShowLose` signature.

Tasks:
1. Add `ResultPhoto.Capture(Camera, int width, int height)` using a temporary camera and RenderTexture; exclude UI; return a Sprite; destroy the previous texture.
2. Rebuild `BuildWinPanel` and `BuildLosePanel` with the kit; keep `_winStars` and the text fields.
3. Add star pop, coin fly, and confetti; respect `reduceMotion`.
4. Add a `ResultRules` pure helper for double-coin eligibility and claim-once; add tests.
5. Ensure win/lose still pause and resume correctly; no double rewards.
6. Capture win/lose at 1280x720, 1920x1080, 2400x1080, and 1440x1080.

Acceptance:
- The photo appears; stars animate; buttons work; tests green; no save schema change.
```

---

### Prompt 7 — World dressing, lighting, and signature moments

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 and docs/PROFESSIONALIZATION_AUDIT.md section 5 first.

Goal: make the levels feel like a designed toy zoo, not a flat prototype, without changing objectives or balance.

Files:
- Assets/_Project/Scripts/Levels/LevelBuilder.cs
- Assets/_Project/Scripts/Levels/PropFactory.cs (add helpers only)
- Assets/_Project/Scripts/Levels/WorldCatalog.cs (presentation data only)
- Assets/_Project/Scripts/UI/... (VFX helpers)
- Assets/_Project/Tests/EditMode/WorldCatalogTests.cs, WorldVarietyPlayModeTests.cs

Tasks:
1. Add a "TODAY'S CHALLENGE" banner at the level entrance using `PropFactory.Banner` and `WorldSpec.BannerText`; keep it out of the spawn path.
2. Add a zone entrance arch with the level name (reuse `PropFactory.Sign` + `ShapeKit`); place it behind the spawn so it frames the first shot.
3. Add a "PHOTO SPOT" frame with a camera icon near the entrance (cosmetic; interaction can reuse an existing prank prop; do not add a new objective).
4. Add a "GOLDEN BANANA" shrine with a spotlight/sparkle at the existing Golden Banana location; do not move the collectible.
5. Add "STAFF ONLY" / "KEEP OUT" signs near keeper zones and directional arrows to the first objective; use icon + text, high contrast.
6. Lighting: per-zone sun color/intensity/fog from `WorldSpec` (already data); add a global URP Volume with Bloom 0.35, ACES tonemapping, Color Adjustments saturation +8/contrast +6, Vignette 0.22; keep Film Grain off. Add a warm rim light on the monkey.
7. VFX: pooled confetti on win, coin fly, star pop, dust on landing, splash on water; cap particles at 200 and disable on Low quality.
8. Performance: measure draw calls, triangles, and GC before/after. Do not exceed +10% draw calls or +5% triangles; if exceeded, batch or reduce props.
9. Do not change `LevelDefinition` fields, `targetPranks`, `requiredChaos`, `timeLimitSeconds`, or star thresholds.

Acceptance:
- Every level has a readable entrance, challenge banner, and photo spot.
- No objective or balance changes; tests green; capture all 8 store scenes.
```

---

### Prompt 8 — Store assets and ASO

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game. Read docs/VISUAL_UPGRADE_PLAN.md sections 1-3 and docs/PLAY_STORE_CHECKLIST.md first.

Goal: produce a store listing that looks like a top-grossing cartoon game.

Files:
- StoreAssets/StoreIcon_512.png
- StoreAssets/FeatureGraphic_1024x500.png
- StoreAssets/Screenshots/*.png
- tools/generate_store_icons.py
- tools/compose_store_screenshots.py (new)
- docs/PLAY_STORE_CHECKLIST.md

Tasks:
1. Icon: chunky monkey face + banana, thick dark outline, warm background, no text; 512x512; test at 48x48 and 192x192.
2. Feature graphic: painted key art (same family as the loading screen) + wordmark; 1024x500; keep the play-button overlay safe zone clear.
3. Capture 8 gameplay screenshots at 1920x1080 or 2400x1080 (16:9 or 20:9), with the HUD in a good state: menu, entrance, carnival, goat canyon, rooftop bistro, coral reef, savannah, reptile swamp.
4. Add caption bands: "PRANK THE ZOO", "SNEAK PAST KEEPERS", "DAILY CHALLENGES", "UNLOCK SKINS", "MASTER EVERY LEVEL", "MEET THE ANIMALS", "CHAOS COMBOS", "PLAY OFFLINE". Use the UI kit font/colors; keep text in the top 15% or bottom 15%, never over the HUD.
5. Add `tools/compose_store_screenshots.py` to crop/pad to 1920x1080 and add captions; verify with Pillow.
6. Update `docs/PLAY_STORE_CHECKLIST.md` with dimensions, captions, and only the ad disclosure and release facts that are true for the shipped build.
7. Do not include fake ratings, fake install counts, BOT prices, or "50% off" stickers.

Acceptance:
- All assets are the correct size/format; text is legible at thumbnail size; no old brand; no ad overlay; checklist updated.
```

---

### Prompt 9 — Complete AdMob format and placement system (general audience, strictly gated)

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game intended for a general audience. “General audience” does not mean every player is an adult. Confirm the actual Play Console target-audience declaration, game content, distribution regions, and applicable child/age-related privacy and advertising rules before enabling any ad request.

Do not start implementation until the release owner explicitly approves monetization and confirms that signing, device validation, privacy review, consent UX, Play Console declarations, and applicable policy reviews are complete. If any gate is incomplete, keep ads disabled and report BLOCKED.

GOAL
Build a modular AdMob monetization system behind `IAdService` that can support every standard AdMob mobile format available in the selected Google Mobile Ads Unity Plugin version. Implement formats only where the placement makes sense and policy/UX review approves them. “Support” means clean interfaces, configuration, lifecycle, tests, and safe disabled states—not forcing every format into the game.

SUPPORTED STANDARD FORMATS TO EVALUATE
A. Banner
   - Fixed-size banner where appropriate.
   - Anchored adaptive banner for a responsive edge placement.
   - Inline adaptive banner only in a genuinely scrollable screen/container with sufficient space.
B. Interstitial
   - Full-screen, non-rewarded ad at a natural transition.
C. Rewarded
   - Explicit opt-in ad for a clearly disclosed in-game reward.
D. Rewarded interstitial
   - Transition-based rewarded format. Before showing, present a clear reward disclosure and an equally clear “No thanks / Continue without reward” option. Never treat it as mandatory.
E. Native
   - Native ad rendered in a clearly labelled, dedicated ad card using the SDK-provided assets and required attribution/disclosure. Do not disguise it as a game item, quest, shop offer, NPC, or normal navigation card.
F. App open
   - Full-screen ad associated with app launch/foreground return. Evaluate carefully; do not show on every resume or over active gameplay.

Also inspect whether the selected Unity plugin version exposes any additional/beta formats (for example picture-in-picture or other experimental formats). Do not assume Android native/Next-Gen SDK features are available through the Unity plugin. Treat experimental formats as OUT OF SCOPE unless official Unity-plugin documentation confirms availability, the release owner approves them, and dedicated policy, UX, device, and lifecycle tests pass.

GAME PLACEMENT INVENTORY
Create a placement registry with stable names, format, screen/state, eligibility, cooldown, frequency cap, priority, reward (if any), and enable/disable flag. Evaluate these possible placements:

1. `app_open_cold_start`
   - Candidate: loading/boot screen only, after a short loading/brand moment.
   - Default: OFF for initial release; never delay startup or show if the user is entering a time-sensitive gameplay flow.
2. `app_open_foreground_return`
   - Candidate: return from background only after a meaningful absence and only when entering a safe top-level screen.
   - Default: OFF unless separately approved; never show during gameplay, pause, level transition, or immediately after a previous full-screen ad.
3. `banner_home_footer`
   - Candidate: reserved footer area on the main menu.
   - Use anchored adaptive sizing and safe-area insets; never cover Play, navigation, mascot, currency, or important content.
4. `banner_level_select_footer`
   - Candidate: reserved footer on the level-select screen if layout has room.
5. `banner_shop_footer`
   - Candidate: reserved footer in the shop, visually separated from purchasable game items.
6. `inline_ad_shop_or_collection`
   - Candidate: native or inline adaptive ad in a scrollable shop/collection list, only if the ad is clearly marked “Ad” / “Sponsored” and cannot be mistaken for a game-owned item.
7. `native_menu_promo_card`
   - Candidate: a dedicated native ad card in a secondary menu panel only; it must be visually distinct and labelled. Do not place beside or imitate the primary Play CTA.
8. `interstitial_after_level_result`
   - Candidate: after the win/lose result has been acknowledged and before the next level/menu transition, with no interruption of the result ceremony.
9. `interstitial_between_levels`
   - Candidate: between completed level and next level briefing, never before the player has seen the result or when retrying the same level.
10. `rewarded_double_coins`
    - Candidate: optional button on the win card to multiply or add a clearly stated coin reward.
11. `rewarded_retry_or_second_chance`
    - Candidate: optional continue/retry offer after a loss, only if it does not invalidate the intended difficulty or pressure the player. Never remove the normal free retry/exit path.
12. `rewarded_daily_bonus`
    - Candidate: optional bonus after the player has already received or can freely claim the normal daily reward; do not make the base reward ad-gated.
13. `rewarded_cosmetic_trial`
    - Candidate: temporary cosmetic preview/unlock session, clearly time-limited and never represented as permanent ownership.
14. `rewarded_optional_boost`
    - Candidate: temporary non-essential boost before a level, only if it does not change level design/balance or create a pay-to-win/ad-to-win requirement.
15. `rewarded_interstitial_level_transition`
    - Candidate: only at a natural transition with a pre-ad disclosure and explicit skip/continue-without-reward action. Default OFF until separately tested and approved.

The registry may include disabled candidate placements for future configuration, but do not create empty/unused UI, request ads for disabled placements, or implement every candidate merely because it is listed. Select a small, non-intrusive launch set after reviewing the game flow.

FORMAT AND UX REQUIREMENTS
- Use a centralized `AdPlacementRegistry` / configuration asset and a single `IAdService` abstraction. Avoid ad SDK calls scattered through gameplay/UI scripts.
- Use distinct ad unit IDs per format and placement where required by AdMob reporting/configuration. Keep Android IDs separate from any future iOS IDs.
- Banner: use responsive anchored adaptive sizing for fixed screen edges; use inline adaptive only in scrollable content. Recalculate after orientation/window/safe-area changes. Destroy/hide when leaving approved screens. Never overlay gameplay controls or cover content.
- Interstitial: preload after initialization; show only at a verified natural break. Enforce a session cap, minimum interval, and level-count cadence. Never show on launch, during gameplay, on pause, on retry, after a crash/recovery, or immediately after another full-screen ad.
- Rewarded: require an explicit user tap and disclose the exact reward before playback. Grant only from the SDK reward callback and the approved verification path; ensure idempotency and one reward per completed impression.
- Rewarded interstitial: show a pre-ad intro/disclosure screen and a clear skip option as required by the format. The user must be able to continue without accepting the ad. Do not treat it as a conventional mandatory interstitial.
- Native: use SDK-provided headline, body, icon/media, advertiser, and call-to-action assets as supported. Display a prominent ad/sponsored label and required attribution. Do not mimic game cards, currency, level unlocks, or shop purchase controls.
- App open: use only the official app-open lifecycle pattern for the selected plugin version, with a freshness/expiry check. Never show on every foreground event, during active gameplay, after a short interruption, or when the user expects an immediate response.
- Video, playable, image, and other creative types are generally delivered as creatives within a supported ad format; do not invent separate Unity ad-unit classes for creative types.
- Mediation is a separate optional expansion. Do not add third-party mediation SDKs or adapters unless separately approved; verify format support, SDK versions, privacy disclosures, and regional availability for every adapter.

PRIVACY, CONSENT, AND AUDIENCE
- Verify current official Google Play, AdMob, UMP, and regional privacy requirements before coding. Record source URLs, review date, SDK/plugin versions, and approved audience classification.
- Implement the currently required consent flow for supported regions. Update consent information, present required forms, and initialize/request ads only in the documented order for the selected SDK.
- Do not assume all players are adults. Apply Families requirements, COPPA, GDPR-K, or equivalent requirements wherever the actual audience, content, jurisdiction, or platform classification makes them applicable.
- Request personalized ads only where legally permitted and valid consent/eligibility signals allow them. Otherwise use the correct non-personalized or limited-ad mode. Respect withdrawal, opt-out, and privacy choices.
- Keep production IDs out of source control; use test IDs/devices in development and QA. Use empty safe defaults and do not log identifiers or personal data.
- Update privacy policy, consent UI, Data safety, target-audience/content-rating declarations, and store copy together. Disclose actual SDK data collection, sharing, retention, and purposes.

SAFETY, CADENCE, AND GAMEPLAY
- No ad may be required to start, play, finish, retry, unlock core progression, or claim the base daily reward.
- No ads during active gameplay, tutorials, cutscenes, pause menus, or critical input moments.
- No accidental clicks: keep ad placements separated from game controls and primary CTAs.
- No deceptive UI, forced clicks, fake close buttons, disguised native ads, ad stacking, or excessive repeated prompts.
- Provide one central policy gate (`CanRequestAds`) and placement eligibility gate. If consent, eligibility, network, SDK, or policy state is uncertain, fail closed to ad-free play.
- Ads must not pause the game incorrectly, break time scale, duplicate callbacks, alter save schema, or change gameplay balance.
- Offline, no-fill, initialization failure, consent denied/unavailable, and SDK errors must hide/disable ad UI and never block progression.
- Do not add remove-ads IAP, subscriptions, or other purchases in this phase unless separately scoped and approved.

TESTS
- Unit-test placement registry, eligibility rules, cooldowns, session caps, and full-screen ad arbitration (never overlap two full-screen ads).
- Test consent required/not required/denied/withdrawn/unavailable; personalized vs non-personalized/limited request selection.
- Test each enabled format's load/show/fail/close/reload lifecycle and cleanup.
- Test all listed placement states: boot, resume, menu, level select, shop, win, lose, retry, pause, active gameplay, offline, and no-fill.
- Test reward success, early close, failure, duplicate callbacks, stale callbacks, and duplicate claim prevention.
- Test safe areas, 16:9, 4:3, ultrawide, orientation changes, and banner resizing.
- Physical-device QA must use test ad units only. Do not generate invalid traffic by clicking live ads.

DELIVERABLES
- `AdPlacementRegistry` (ScriptableObject or equivalent configuration).
- `IAdService` implementation plus ad-free stub.
- Format-specific loaders/controllers behind the service boundary.
- `AdCadence` / `AdFrequencyPolicy`, `RewardRules`, consent/eligibility gate, and full-screen ad coordinator.
- Placement map documenting every candidate as ENABLED, DISABLED, or DEFERRED with reason.
- Privacy/policy review evidence, test report, and device screenshots/video where appropriate.
- No production ad IDs committed to source control.

ACCEPTANCE
- All six standard formats are evaluated; only approved placements are enabled.
- Every enabled placement has a documented screen/state, UX rationale, eligibility rule, cap/cooldown, and test.
- Consent, audience classification, privacy disclosures, and Play Console materials match actual SDK behavior.
- No ad interrupts active play or blocks progression.
- Reward is granted exactly once and only after confirmed completion.
- Offline/stub builds remain fully playable and ad-free.
- All tests pass. If any audience, consent, SDK support, policy, or release gate is uncertain, leave ads disabled and report BLOCKED.
```

---
### Prompt 10 — Device QA and release

```text
You are working in /home/hridoy/zoo-chaos-monkey, a Unity 6 LTS Android game.

Goal: prove the polished build on devices and ship a signed AAB from HEAD.

Tasks:
1. Bump the visual release to 1.2.0 / code 3; update `ReleaseInfo` and docs. If the general-audience ad release follows, bump again (for example 1.3.0 / code 4).
2. Build a signed AAB/APK from HEAD; record SHA-256 and size.
3. Run a 3-device smoke test (low/mid/high): cold start, menu, level 1, level 6, win/lose, shop, settings, and a 20-minute session; record FPS, frame-time p95, thermal, battery, crashes, safe areas, and notch behavior.
4. Verify no old "ZOO CHAOS" string remains in build metadata; verify the package ID is unchanged.
5. Enable GitHub Pages for docs/ and verify the privacy URL over HTTPS.
6. Add a neutral in-app review prompt after a 3-star level 3 win; no 1-4 gate, no reward.
7. Accessibility: minimum text size, colorblind-safe icons, reduce motion, left-handed mode, and screen-reader labels where feasible.
8. Staged rollout 5% -> 20% -> 100%; monitor crash-free sessions, ANR, D1, and D7.

Acceptance: signed AAB from HEAD; device report attached; privacy URL live; rollout plan signed off.
```

---

## 5. Verification matrix

| Check | When | Pass condition |
| --- | --- | --- |
| EditMode tests | Every phase | 100% green; new pure helpers covered |
| PlayMode tests | Every UI phase | 100% green; boot, HUD, briefing, results, ads |
| 16:9 capture | Every UI phase | No overlap or clipping at 1280x720 and 1920x1080 |
| 20:9 capture | Every UI phase | HUD inside safe area at 2400x1080 |
| 4:3 capture | Every UI phase | Prompt no longer overlaps `CrouchButton` at 1440x1080 |
| Draw calls | Phase 7 | ≤ baseline +10%; target < 300 long-term |
| Triangles | Phase 7 | ≤ baseline +5%; target < 250k |
| GC/frame | Phase 4/7 | Not worse than baseline; target < 2 KB |
| Cold start | Phase 10 | < 3 s on mid-range with loading screen |
| Brand scan | Phase 8/10 | No old wordmark in assets or build metadata |
| Policy/consent scan | Phase 9 | No launch/gameplay ads, no review gating, consent and audience rules followed, no misleading offers |

---

## 6. Guardrails and risks

1. **Do not change the game to match the benchmark.** The benchmark is first-person sandbox; this is third-person authored stealth. Borrow presentation, not design.
2. **Do not copy aggressive monetization.** No ad overlay, no “50% off”, no bundle pressure, or intrusive gameplay ads. Any ad or purchase feature requires separate approval and audience/privacy/policy review.
3. **Do not add a review gate.** A 1–4 vs 5-star split is a policy and trust risk. Use the platform in-app review API after a positive moment, with a neutral “Later”.
4. **Performance budget is real.** The audit measured ~1,027 draw calls and ~21 KB GC/frame. New panels, particles, and photo capture must be budgeted; profile after each phase.
5. **Font and art licensing.** Use SIL OFL fonts and generated/commissioned art with clear rights. Keep the license file in the repo.
6. **No save-schema change unless unavoidable.** Prefer runtime state for briefing/photo/reward-once; if a field is essential, bump schema and add a migration test.
7. **Test-facing names are contracts.** Renaming `PrankButton`, `JumpButton`, `ThrowButton`, `CrouchButton`, `PausePanel`, `WinPanel`, `LosePanel`, or `LevelsScreen` will break tests and should be avoided.
8. **Do not ship a loading screen that hides a slow load.** The loading screen is a brand moment, not a substitute for fixing cold start; measure and optimize the load too.
9. **Ads are a release-wide privacy and policy change.** Every enabled format and placement must be documented; code, consent UX, privacy policy, Data safety, target-audience/content-rating declarations, and store copy must match actual SDK behavior.

---

## 7. If you only have two days

Do these in order; they give the largest perceived-quality jump:

1. **Loading screen** with key art and progress (Prompt 2).
2. **Chunky UI kit** for buttons, panels, and ribbons (Prompt 1).
3. **Menu hero layout** with a visible mascot and one big Play button (Prompt 3).
4. **Win card** with stars, photo, and one clear Next button (Prompt 6).
5. **4:3 prompt fix** and HUD spacing (Prompt 4, partial).
6. **Store screenshots** at 1920×1080 with captions (Prompt 8, partial).

The benchmark’s biggest lesson is not “more screens”. It is **commitment**: every screen looks like it belongs to the same toy, and every action has one obvious next step. That is the standard this plan targets.


---

## Appendix B — Optimized implementation prompts and workflow

The following is the complete optimized prompt pack. Use its repository inspection, non-destructive Git practices, implementation safeguards, lifecycle checks, test requirements, and evidence-based acceptance/reporting. Where it gives a generalized visual description, consult Appendix A for the exact original visual requirement.

---

# Optimized Development Prompt Pack

## Monkey Prank in the Zoo --- Visual Upgrade

**Based on:** the supplied Visual Upgrade Plan dated 5 December 2026\
**Project baseline:** Unity 6 LTS (6000.0.85f2), Android, version 1.1.0
(code 2)\
**Repository:** `/home/hridoy/zoo-chaos-monkey`

This pack rewrites the original Prompts 0--10 for more reliable
execution by a coding agent. Run them in order. Do not begin a phase
until its dependencies and acceptance criteria are satisfied.

------------------------------------------------------------------------

# A. Master instructions --- prepend to every prompt

You are the senior Unity engineer responsible for safely upgrading the
existing project. Work in the existing repository; do not create a
replacement project or perform a broad rewrite.

## Mandatory workflow

1.  Inspect the repository and the referenced documentation before
    editing. Confirm the actual Unity version, current branch,
    working-tree state, relevant classes, scenes, tests, and existing
    public APIs.
2.  Treat the repository as the source of truth. Do not assume a file,
    method, event, field, scene, test count, or package exists merely
    because this plan names it. Search for it and adapt to the actual
    implementation.
3.  Before changing code, write a short implementation plan listing the
    files to change, risks, and tests to run. Keep changes limited to
    the phase.
4.  Preserve unrelated user changes. Never discard, overwrite, reset,
    clean, or commit untracked/modified files that are outside the task.
5.  Implement in small, reviewable steps. Reuse existing systems and
    conventions instead of duplicating them.
6.  After implementation, run the relevant EditMode and PlayMode tests.
    Also run a compile/build validation where feasible. Do not report a
    test as passing unless it was actually executed and passed.
7.  Inspect generated screenshots at every required resolution. Do not
    claim "no overlap" based only on code review or a successful build.
8.  Report exact commands, results, changed files, screenshots/artifact
    paths, known limitations, and any tests that could not be run.
9.  If a required tool, Unity license, device, asset, or test
    environment is unavailable, stop that part, explain the blocker, and
    provide a safe fallback. Do not fabricate output or claim
    completion.
10. At the end, summarize whether every acceptance criterion passed. If
    any criterion failed, identify it explicitly and do not mark the
    phase complete.

## Global project constraints

-   Do not change gameplay balance, level definitions/objectives, core
    mechanics, save schema, package ID `com.zoochaos.monkeyprank`, or C#
    namespace `ZooChaos`.
-   Preserve test-facing names and public contracts: `PrankButton`,
    `JumpButton`, `ThrowButton`, `CrouchButton`, `PausePanel`,
    `WinPanel`, `LosePanel`, and `LevelsScreen`.
-   Keep all existing EditMode and PlayMode tests green. Add focused
    tests for new pure logic.
-   Do not modify, commit, expose, or replace untracked AdMob/EDM files
    or production ad credentials.
-   Do not add real-money offers, fake scarcity, review gating, gameplay
    banners, forced ads, or manipulative monetization.
-   Keep the game's third-person authored stealth-comedy design. Borrow
    presentation craft from the benchmark, not its first-person camera,
    open-world scope, RPG statistics, or monetization.
-   Use properly licensed/generated/commissioned art and fonts. Keep
    required license files in the repository.
-   Capture UI at 1280×720, 1920×1080, 2400×1080, and 1440×1080 wherever
    the phase changes UI. Include screenshots in the phase report.
-   Respect `SaveData.reduceMotion`, safe areas, low-quality settings,
    and mobile performance budgets.
-   Do not introduce network dependencies or ads unless the specific
    gated phase authorizes them.

## Required final response format for each phase

-   **Phase status:** PASS / PARTIAL / BLOCKED
-   **Repository state:** branch and whether unrelated changes were
    preserved
-   **Implementation:** concise list of behavior and files changed
-   **Validation:** exact test/build commands and actual pass/fail
    counts
-   **Visual evidence:** screenshot paths and resolutions, or the reason
    they could not be captured
-   **Performance:** measured before/after values where relevant
-   **Outstanding issues:** failures, risks, and deferred work
-   **Acceptance checklist:** mark each criterion PASS or FAIL with
    evidence

------------------------------------------------------------------------

# Prompt 0 --- Baseline and visual-regression harness

You are working in `/home/hridoy/zoo-chaos-monkey`, an existing Unity 6
LTS Android game named "Monkey Prank in the Zoo".

## Read first

-   `docs/PROFESSIONALIZATION_AUDIT.md`
-   `docs/VISUAL_UPGRADE_PLAN.md`
-   `docs/PROGRESS.md`

## Objective

Establish a reproducible code, test, performance, and visual baseline
before changing any UI or scenes.

## Tasks

1.  Inspect `git status`, current branch, recent commits, Unity project
    version, and repository layout. Do not overwrite or clean any
    existing work.
2.  Create and switch to `visual/professional-polish` only if that
    branch does not already exist. If it exists, inspect it and avoid
    destructive branch operations.
3.  Run the project's documented EditMode and PlayMode test commands.
    Use the actual available Unity CLI/test runner syntax; if the
    command in the plan is not supported by the installed tooling,
    identify the correct command and record it.
4.  Record the test totals and failures in `docs/VISUAL_BASELINE.md`.
    Verify the reported baseline counts rather than assuming them.
5.  Capture these screens: menu, Level 1 gameplay after the intro banner
    disappears, win, lose, levels, shop, settings, and how-to-play.
    Capture at 1280×720, 1920×1080, 2400×1080, and 1440×1080 where the
    project can render them.
6.  Save captures under `/tmp/opencode/baseline/`. List each actual file
    path and resolution in the baseline document. If a resolution cannot
    be captured, state why.
7.  Using the method specified in audit section 2, measure Editor
    Profiler medians for Level 1 at Mobile quality: draw calls,
    triangles, SetPass calls, CPU total, and GC/frame. Record sampling
    conditions and avoid comparing measurements made under different
    conditions.
8.  Inspect captures for clipping, overlap, safe-area problems, and
    readability. Record observations without changing the project.

## Deliverable

`docs/VISUAL_BASELINE.md` containing repository state, Unity version,
test results, capture inventory, visual observations, and profiler
measurements.

## Acceptance criteria

-   Baseline document exists and contains verified data.
-   Required tests were actually run and results recorded.
-   Screenshots are real captures, not mockups or placeholders.
-   No source, scene, package, or gameplay files were changed by this
    phase.
-   Existing uncommitted work remains untouched.

------------------------------------------------------------------------

# Prompt 1 --- Toy Diorama UI kit

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, section 3
-   `docs/PROFESSIONALIZATION_AUDIT.md`, section 5
-   `docs/VISUAL_BASELINE.md`

## Objective

Introduce a reusable Toy Diorama visual system while preserving current
screen structure and all existing `UIFactory` callers.

## Inspect before editing

Inspect `UIFactory`, existing UI components, `SaveData.reduceMotion`,
canvas scaling, safe-area handling, TMP setup, and current test
conventions. Adapt signatures to existing patterns; do not break
callers.

## Files in scope

-   `Assets/_Project/Scripts/UI/UITheme.cs` (new)
-   `Assets/_Project/Scripts/UI/UIMotion.cs` (new)
-   `Assets/_Project/Scripts/UI/UiStrings.cs` (new)
-   `Assets/_Project/Scripts/UI/LayoutMath.cs` (new)
-   `Assets/_Project/Scripts/UI/UIFactory.cs` (extend compatibly)
-   `Assets/_Project/Tests/EditMode/UIThemeTests.cs` (new)
-   `Assets/_Project/Tests/EditMode/LayoutMathTests.cs` (new)

## Design tokens

Implement the documented tokens exactly unless the existing rendering
scale requires a clearly documented conversion:

-   Ink `#2A241C`; Cream `#FFF6E5`; Paper `#FFFFFF`
-   Banana `#FFC93C`; Tangerine `#FF8C42`; Leaf `#2E8B57`; Sky `#4EA5D9`
-   Berry `#E64C4C`; Grape `#6B4FA0`; Wood `#8B5E3C`
-   Outline: Ink, 4--6 px; shadow: `#1A140F` at 22%, offset y −10
-   Radii 18/24/32; display/title/body/caption sizes 88/56/30/22 at
    1080p
-   Spacing 8/16/24/32/48; minimum touch target 96×96 at 1080p

## Tasks

1.  Add `UITheme` as the single source of truth for colors, radii,
    outlines, typography, spacing, and touch-target constants.
2.  Add compatible `UIFactory` methods:
    -   `ChunkyPanel(...)`: shadow, fill, inner highlight, outline;
        return the primary fill `Image`.
    -   `Ribbon(...)`: center plaque, folded ends, label, outline.
    -   `GlossyButton(...)`: shadow, base, top gloss, optional icon,
        label, and press feedback through `UiPress`.
    -   `IconButton(...)`: circular, accessible icon button.
    -   `MilestoneBar(...)`: track, fill, and milestone pips.
    -   `Sticker(...)`: rotated badge.
    -   `ApplyTextOutline(...)`: TMP outline helper.
3.  Preserve the existing `Button`, `Panel`, `ProgressBar`, `CardPanel`,
    and `ModalBackdrop` behavior and public signatures.
4.  Add `UIMotion` helpers for pop-in, pulse, shake, and group fade. Use
    unscaled time where appropriate and skip nonessential animation when
    `SaveData.reduceMotion` is enabled.
5.  Add `UiStrings` for shared UI copy. Do not change gameplay
    terminology or add localization in this phase.
6.  Add pure `LayoutMath` helpers for prompt vertical placement,
    action-cluster scale, and safe margin. Define behavior for 16:9,
    20:9, and 4:3 and test boundary cases.
7.  Migrate only `MenuController.BuildQuitConfirm` and the
    `HowToPlayView` card as smoke tests. Do not redesign whole screens.
8.  Avoid per-frame allocations and avoid creating UI objects in
    `Update`.

## Tests and evidence

-   Add unit tests for token values and layout calculations.
-   Run all existing EditMode and PlayMode tests.
-   Capture menu, quit confirmation, and how-to-play at all four
    required resolutions.
-   Compare against Prompt 0 baseline.

## Acceptance

-   Existing `UIFactory` callers compile and behave as before.
-   No overlap/clipping in the migrated views.
-   Existing and new tests pass.
-   New helpers do not introduce avoidable per-frame allocations.
-   Before/after captures and profiler observations are recorded.

------------------------------------------------------------------------

# Prompt 2 --- Boot and loading screen

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   `docs/VISUAL_BASELINE.md`

## Objective

Add a branded loading screen that presents a polished first impression
without masking or concealing slow loading.

## Files in scope

-   `Assets/_Project/Scripts/UI/LoadingScreen.cs` (new)
-   `Assets/_Project/Scripts/UI/LoadingTips.cs` (new pure helper)
-   `Assets/_Project/Scripts/Core/GameBootstrap.cs`
-   `Assets/_Project/Scripts/Core/SceneLoader.cs` only if required for
    safe progress reporting
-   `Assets/_Project/Resources/ZooChaos/UI/LoadingKeyArt.png` (new)
-   `Assets/_Project/Tests/EditMode/LoadingTipsTests.cs` (new)
-   `Assets/_Project/Tests/PlayMode/BootFlowTests.cs` (extend)

## Tasks

1.  Inspect the current boot sequence, scene loading events, singleton
    conventions, and canvas lifecycle before integrating anything.
2.  Create or commission original 1920×1080 key art: foreground monkey
    with banana; giraffe and keeper with flashlight in a warm dusk zoo.
    Do not use competitor screenshots or unlicensed assets. If image
    generation is unavailable, render a still from the existing
    `MenuDiorama` and document the fallback.
3.  Import the art as a UI Sprite with appropriate mobile compression,
    maximum size 2048, and no mipmaps.
4.  Implement a safe-area-aware overlay canvas with sorting order 100,
    full-bleed cover-cropped art, bottom gradient, wordmark, "GETTING
    READY", progress bar, tip, and version.
5.  Provide `Show(string tip)`, `SetProgress(float)`, and `Hide()` with
    a 0.25-second fade. Clamp progress to 0--1 and ensure it never moves
    backwards.
6.  Make the screen persistent across scene transitions, duplicate-safe,
    and correctly cleaned up. Enforce a minimum visible time of 1.2
    seconds without introducing a race or delaying gameplay
    unnecessarily.
7.  Integrate with existing `SceneLoader` progress/completion/failure
    events. Handle load failure visibly and safely; do not leave a
    permanent overlay or deadlock the boot flow.
8.  Add eight short, friendly tips. `LoadingTips.Pick(int seed)`
    must be deterministic. Test valid length and deterministic
    selection.
9.  Do not add network calls, advertisements, new save fields, or
    gameplay pauses.
10. Extend PlayMode tests to verify boot screen visibility, menu
    arrival, dismissal, duplicate handling, and failure behavior where
    practical.

## Acceptance

-   Cold boot displays the artwork and progress without a blank/white
    flash.
-   Menu appears and the overlay dismisses reliably.
-   Progress is clamped and monotonic; minimum display time is
    respected.
-   All four target resolutions are inspected.
-   Tests pass and actual captures are recorded under
    `/tmp/opencode/loading/`.
-   Loading time is measured separately; the screen is not treated as a
    substitute for load-time optimization.

------------------------------------------------------------------------

# Prompt 3 --- Main menu recomposition

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   `docs/VISUAL_BASELINE.md`

## Objective

Recompose the main menu around a visible mascot and a clear primary
action. Preserve all existing game navigation and economy behavior.

## Files in scope

-   `Assets/_Project/Scripts/UI/MenuController.cs`
-   `Assets/_Project/Scripts/UI/MenuDiorama.cs`
-   `Assets/_Project/Scripts/UI/HowToPlayView.cs`
-   Relevant existing menu PlayMode tests

## Target composition at 1920×1080

-   Top-left: wordmark plaque, monkey icon, "MONKEY PRANK", "IN THE ZOO
    / CARTOON STEALTH".
-   Top-right: banana currency pill, settings icon, shop icon.
-   Right-center: unobstructed 3D monkey; do not cover its face.
-   Bottom-left: continue card showing current/next level, stars,
    objective, and Continue/Start Adventure CTA.
-   Nearby: daily challenge card showing existing streak/best data and
    Play CTA.
-   Bottom-right: prominent Play action, with Levels, Shop, and How to
    Play as secondary actions.
-   Footer: offline status and version.
-   Replace the six equal-weight buttons and remove the old oversized
    progress card from the hero composition. Retain useful progress
    information in compact form.

## Tasks

1.  Inspect save/progression semantics and `LevelDatabase` before
    implementing Continue. Determine the exact next-uncompleted-level
    rule from existing code; do not invent progression logic.
2.  Refactor `BuildHome` into small methods for wordmark, currency rail,
    continue card, daily challenge, primary actions, and footer.
3.  Wire every button to existing navigation/actions. Continue must load
    the correct next level and handle no-progress/completed-all states.
4.  Add a next-unlock message only if the existing progression/economy
    rules support it. Do not change unlock requirements.
5.  Restyle levels, shop, settings, and how-to-play using the new UI
    kit. Preserve `LevelsScreen`, `ShopScreen`, and `SettingsScreen`
    object names.
6.  Shop presentation may add visual tabs, selected/locked states, and
    preview information, but must call existing `BuySkin`/`BuyUpgrade`
    logic unchanged. Do not alter prices, rewards, or unlock rules.
7.  Keep the existing `MenuDiorama` orbit behavior unless inspection
    confirms the planned adjustment is safe. Move the mascot toward the
    right third only if captures prove it improves composition. Add a
    subtle idle gesture only if it does not interfere with interaction
    or performance.
8.  Add press feedback and subtle sound using existing audio
    conventions; avoid duplicate audio systems.
9.  Do not add save fields or alter the save schema.

## Acceptance

-   All menu actions work and existing navigation tests pass.
-   Continue behavior is correct for new, partial, and completed saves.
-   Mascot remains visible and unobstructed at all target resolutions.
-   Levels, shop, settings, and how-to-play remain usable.
-   Capture all affected screens at all four target resolutions.

------------------------------------------------------------------------

# Prompt 4 --- In-level HUD v2

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   `docs/VISUAL_BASELINE.md`
-   Existing HUD and touch-input tests

## Objective

Improve HUD hierarchy and touch-control presentation, with particular
attention to the documented 4:3 prompt/control overlap.

## Files in scope

-   `Assets/_Project/Scripts/UI/HudController.cs`
-   `Assets/_Project/Scripts/UI/LayoutMath.cs`
-   `Assets/_Project/Scripts/UI/UIFactory.cs` as needed
-   Existing HUD, button, and touch-input tests

## Target layout

-   Top-left: pause icon, currency pill, compact level/location chip.
-   Top-center: objective ribbon and chaos meter.
-   Top-right: quest card with portrait/icon, objective, reward preview,
    progress, and threat indicator; respect notches and safe areas.
-   Bottom-left: joystick with MOVE label that hides while actively
    used.
-   Bottom-right: grouped PRANK, JUMP, THROW, and SNEAK controls.
    Preserve exact object names `PrankButton`, `JumpButton`,
    `ThrowButton`, and `CrouchButton`.
-   Bottom-center: prompt pill placed dynamically above the action
    cluster; at 4:3 reposition above the joystick and reduce width.
-   Center: combo feedback.
-   Objective ribbon: timer; visually indicate low time without creating
    panic-inducing pressure.
-   Hearts: retain current game rules and show clear loss feedback.

## Tasks

1.  Inspect the existing input queue and control lifecycle. Preserve all
    input calls and event behavior.
2.  Refactor the top HUD into cohesive builders for pause/currency,
    objective, quest, and chaos meter.
3.  Rebuild touch controls with the shared UI kit without changing
    control semantics or hit areas unexpectedly.
4.  Use `LayoutMath` for responsive placement. Add tests for 16:9, 20:9,
    and 4:3, including safe-area insets and minimum touch targets.
5.  Cache formatted text and use TMP `SetText` or equivalent. Avoid
    string creation and allocations in per-frame update paths.
6.  Add restrained feedback for combo, stars, heart loss, and coin gain.
    Respect `reduceMotion` and Low quality.
7.  Keep `PausePanel`, `WinPanel`, and `LosePanel` names and behavior.
8.  Do not add an ad countdown or ad message to gameplay. If the
    existing pause panel has an approved informational slot, only show
    ad-related information when the configured ad service explicitly
    reports availability; keep it absent in stub/offline builds. Do not
    implement ads in this phase.

## Acceptance

-   No prompt/control overlap at 1440×1080 (4:3).
-   No clipping at 2400×1080 (20:9); safe areas respected.
-   All touch-input and HUD tests pass.
-   Prank action and throw cooldown still behave correctly.
-   GC/frame is no worse than baseline under equivalent profiling
    conditions.
-   Captures at all four resolutions are inspected and saved.

------------------------------------------------------------------------

# Prompt 5 --- Level briefing and first 60 seconds

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   Existing level flow, guided tour, pause, hit-stop, and time-scale
    code

## Objective

Add an optional pre-level briefing and improve the first-minute
presentation without changing level objectives, difficulty, timing, or
reward balance.

## Files in scope

-   `Assets/_Project/Scripts/UI/LevelBriefing.cs` (new)
-   `Assets/_Project/Scripts/UI/HudController.cs`
-   `Assets/_Project/Scripts/Levels/LevelController.cs` only for entry
    flow
-   `Assets/_Project/Tests/EditMode/LevelBriefingTests.cs` (new)
-   Relevant level PlayMode tests

## Briefing content

-   Dimmed backdrop and chunky card.
-   Level name ribbon.
-   Monkey and keeper portraits/icons with VS treatment.
-   Objective summary, target pranks, chaos goal, time, and existing
    three-star thresholds.
-   Existing tutorial hint or a valid zone tip.
-   Primary PLAY and secondary SKIP actions.

## Tasks

1.  Inspect `LevelDefinition`, guided-tour conditions, level-entry
    lifecycle, pause state, hit-stop, and all existing `Time.timeScale`
    writes.
2.  Implement `LevelBriefing` with a clear dismiss callback and no
    duplicated level-start behavior.
3.  Show the briefing on normal level entry only when the guided tour
    does not own onboarding. Follow existing project semantics for
    whether it appears once per entry or once per level; do not invent
    persistence or add save fields.
4.  Ensure PLAY and SKIP both dismiss safely and restore the prior
    time-scale/pause state. Avoid blindly setting `Time.timeScale = 1`
    if another system owns a pause or hit-stop.
5.  In Level 1, improve the visibility/discovery of an existing nearby
    prank prop and add a concise contextual prompt. Do not change
    objective counts, chaos requirement, time limit, star thresholds, or
    prop gameplay behavior.
6.  Reuse existing `PrankEffectsRunner` for first-prank feedback. Avoid
    adding a duplicate VFX system.
7.  Add pure tests for briefing eligibility and PlayMode tests for
    show/dismiss/state restoration, including guided-tour interaction
    and no time-scale leak.

## Acceptance

-   Briefing appears only in the intended entry cases and dismisses
    correctly.
-   Guided tour, pause, hit-stop, win, and lose flows remain correct.
-   No level balance or save-schema changes.
-   Tests pass; capture 16:9 and 4:3 behavior.

------------------------------------------------------------------------

# Prompt 6 --- Win/lose ceremony

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   Existing result, reward, save, and camera systems

## Objective

Make win and loss screens feel rewarding and characterful while
preserving all current reward rules and public APIs.

## Files in scope

-   `Assets/_Project/Scripts/UI/HudController.cs`
-   `Assets/_Project/Scripts/UI/ResultPhoto.cs` (new)
-   `Assets/_Project/Scripts/UI/UIFactory.cs`
-   Relevant result EditMode and PlayMode tests

## Win presentation

-   Chunky result card with a scene photo in a polaroid frame.
-   Level name, three clear stars, chaos result, coins, mastery
    progress, and optional NEW BEST sticker when factually earned.
-   Primary NEXT LEVEL action; secondary REPLAY and MENU.
-   Optional rewarded DOUBLE COINS slot remains hidden unless the
    approved ad service is ready and eligibility checks pass. The
    stub/offline implementation must keep it hidden.

## Lose presentation

-   BUSTED ribbon, expressive sad mascot, helpful tip, progress summary,
    TRY AGAIN, and MAIN MENU.
-   REVIVE remains a nonfunctional/hidden future slot. Do not imply it
    works.

## Tasks

1.  Inspect existing win/lose signatures, reward grant timing, camera
    setup, render pipeline, and texture ownership.
2.  Implement `ResultPhoto.Capture` only if it can reliably capture the
    world without UI, avoid changing the active camera state, and
    release temporary RenderTextures/textures on every path. Provide a
    safe fallback image if capture fails.
3.  Rebuild result panels while preserving `WinPanel`, `LosePanel`,
    `ShowWin`, `ShowLose`, `_winStars`, and existing text fields used by
    tests or callers.
4.  Preserve exact reward calculations and ensure the result UI cannot
    grant coins twice when reopened, replayed, or double-tapped.
5.  Add star pop, coin fly, and confetti using existing
    pooling/conventions; respect reduced motion and Low quality.
6.  If rewarded ads are not implemented and validated in the gated ads
    phase, keep the DOUBLE COINS control absent. Do not add an ad
    dependency here.
7.  Add pure tests for result eligibility/claim-once logic only where
    the existing architecture supports it; avoid duplicating reward
    authority.

## Acceptance

-   Win and lose panels show correct data and all buttons work.
-   Photo capture succeeds or degrades gracefully without leaks.
-   No duplicate rewards; pause/resume behavior remains correct.
-   Existing and new tests pass.
-   Capture all four target resolutions.

------------------------------------------------------------------------

# Prompt 7 --- World dressing, lighting, and signature moments

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   `docs/PROFESSIONALIZATION_AUDIT.md`, section 5
-   Prompt 0 profiler baseline

## Objective

Add coherent toy-zoo landmarks, lighting, and restrained effects without
changing level layout logic, objectives, or gameplay balance.

## Files in scope

-   `Assets/_Project/Scripts/Levels/LevelBuilder.cs`
-   `Assets/_Project/Scripts/Levels/PropFactory.cs` (helpers only)
-   `Assets/_Project/Scripts/Levels/WorldCatalog.cs` (presentation data
    only)
-   Existing VFX/UI helpers
-   Relevant world catalog and variety tests

## Tasks

1.  Inspect procedural generation, spawn positions,
    navigation/collision, `WorldSpec`, existing prop batching, and
    quality settings.
2.  Add a challenge banner and zone entrance sign only where they do not
    obstruct player spawn, sightlines, navigation, or objectives.
3.  Add a cosmetic photo spot near the entrance. Do not create a new
    objective or imply an unavailable interaction.
4.  Enhance the existing Golden Banana location with lighting/sparkle
    only; do not move or alter the collectible.
5.  Add readable staff/keep-out signs near keeper zones and directional
    hints only where they accurately guide the player.
6.  Apply per-zone lighting from existing world data. Add the proposed
    URP Volume settings only after checking the active render pipeline
    and visual baseline; avoid washing out colors or harming
    readability.
7.  Reuse pooled effects for confetti, coin fly, star pop, landing dust,
    and water splash. Cap particle counts and disable/reduce effects on
    Low quality or reduced-motion settings as appropriate.
8.  Measure draw calls, triangles, SetPass, CPU, and GC/frame under the
    same conditions as baseline. Keep draw calls within +10% and
    triangles within +5% of baseline. If budgets are exceeded,
    reduce/batch content rather than relaxing limits.
9.  Do not change `LevelDefinition` fields, target pranks, chaos
    requirements, time limits, star thresholds, or collectible
    positions.
10. Extend tests to verify world variety and required presentation props
    without brittle dependence on incidental generated object ordering.

## Acceptance

-   Every intended level has a readable entrance/challenge identity and
    photo spot.
-   Props do not obstruct spawn, paths, camera, keeper AI, or
    objectives.
-   No objective or balance changes.
-   Performance stays within stated budgets or the phase is reported
    PARTIAL with measured evidence.
-   Tests pass and representative store-scene captures are saved.

------------------------------------------------------------------------

# Prompt 8 --- Store assets and ASO

## Read first

-   `docs/VISUAL_UPGRADE_PLAN.md`, sections 1--3
-   `docs/PLAY_STORE_CHECKLIST.md`
-   Current Play Store asset requirements

## Objective

Create a consistent, truthful, legible store-art set using actual
gameplay and original art.

## Files in scope

-   `StoreAssets/StoreIcon_512.png`
-   `StoreAssets/FeatureGraphic_1024x500.png`
-   `StoreAssets/Screenshots/*.png`
-   `tools/generate_store_icons.py`
-   `tools/compose_store_screenshots.py` (new)
-   `docs/PLAY_STORE_CHECKLIST.md`

## Tasks

1.  Verify current Google Play asset specifications before export. Do
    not rely on outdated dimensions or undocumented safe zones.
2.  Create a 512×512 icon with a distinctive monkey-and-banana
    silhouette, thick outline, warm background, and no text. Inspect at
    small display sizes.
3.  Create a 1024×500 feature graphic using original key art and
    wordmark. Keep important elements clear of platform overlays and
    crop zones.
4.  Capture eight genuine gameplay/store scenes: menu, entrance,
    carnival, goat canyon, rooftop bistro, coral reef, savannah, and
    reptile swamp. Use only scenes that actually exist in the build; if
    a named scene does not exist, report it rather than fabricate it.
5.  Compose captioned screenshots with concise truthful claims such as
    "PRANK THE ZOO", "SNEAK PAST KEEPERS", "DAILY CHALLENGES", "UNLOCK
    SKINS", "MASTER EVERY LEVEL", "MEET THE ANIMALS", "CHAOS COMBOS",
    and "PLAY OFFLINE", but include a claim only if the feature is
    present and verified.
6.  Implement the composition script with deterministic crop/pad
    behavior, correct output dimensions, and font fallback. Ensure
    captions never cover important HUD or gameplay information.
7.  Verify every output file's dimensions, format, color mode, and
    legibility at thumbnail size.
8.  Update the checklist with asset paths, dimensions, captions, and
    only verified release facts. Do not add an "ad-free" claim unless it
    is accurate for the release build.
9.  Do not use fake ratings, fake install counts, competitor branding,
    false feature claims, discount stickers, or monetization pressure.

## Acceptance

-   Assets meet current platform specifications.
-   All screenshots show real current gameplay and truthful features.
-   No old brand remains in the assets.
-   Captions are readable and do not obscure important content.
-   Checklist accurately records generated assets and remaining
    publishing requirements.

------------------------------------------------------------------------

# Prompt 9 --- Complete AdMob formats and in-game placements (general audience, strictly gated)

**Audience assumption:** the game is intended for a general audience, but this does not establish
that every player is an adult. Confirm the actual Play Console target-audience declaration,
game content, distribution regions, and applicable child/age-related privacy and advertising
requirements before enabling any ad request.

**Do not start implementation until the release owner explicitly approves monetization and
confirms that signing, device validation, privacy review, consent UX, Play Console declarations,
and applicable policy reviews are complete.** If any gate is incomplete, keep ads disabled
and report BLOCKED.

## Objective

Build a modular AdMob monetization system behind `IAdService` that can support every standard
AdMob mobile format available in the selected Google Mobile Ads Unity Plugin version. Evaluate
all formats, but implement only the placements that fit the game and pass UX, privacy, policy,
and release review. Supporting a format means providing a maintainable interface, lifecycle,
configuration, tests, and a safe disabled state—not forcing every format into the game.

## Standard AdMob formats to evaluate

1. **Banner**
   - Fixed-size banner.
   - Anchored adaptive banner for a responsive screen-edge placement.
   - Inline adaptive banner only inside genuinely scrollable content with enough room.
2. **Interstitial** — full-screen, non-rewarded ad at a natural transition.
3. **Rewarded** — explicit opt-in ad for a clearly disclosed in-game reward.
4. **Rewarded interstitial** — transition-based rewarded format. Present the reward disclosure
   and a clear “No thanks / Continue without reward” option before showing it. Never make it
   mandatory.
5. **Native** — custom-rendered ad using SDK-provided assets, in a dedicated and clearly labelled
   ad card. It must not resemble a game item, quest, NPC, shop offer, or navigation control.
6. **App open** — full-screen ad associated with launch or foreground return. Evaluate carefully;
   do not show on every resume or over active gameplay.

Also inspect whether the selected Unity plugin version exposes additional or beta formats
(for example picture-in-picture or other experimental formats). Do not assume Android native
or Next-Gen SDK formats are available through the Unity plugin. Treat experimental formats as
OUT OF SCOPE unless official Unity-plugin documentation confirms availability, the release
owner approves them, and dedicated policy, UX, device, and lifecycle tests pass.

Video, playable, image, and other creative types are generally delivered as creatives within
supported formats; do not invent separate Unity ad-unit classes for creative types.

## In-game placement catalogue

Create a placement registry. Each placement must have a stable ID, ad format, target screen/state,
eligibility condition, priority, cooldown, frequency cap, reward (if any), and enable/disable flag.

Evaluate these candidate placements:

| Placement ID | Candidate location / moment | Format | Default |
|---|---|---|---|
| `app_open_cold_start` | Loading/boot screen after a short brand moment; never delay startup | App open | OFF |
| `app_open_foreground_return` | Return from background after a meaningful absence, only at a safe top-level screen | App open | OFF |
| `banner_home_footer` | Reserved main-menu footer, clear of Play and navigation | Anchored adaptive banner | REVIEW |
| `banner_level_select_footer` | Reserved level-select footer, only if layout has room | Anchored adaptive banner | REVIEW |
| `banner_shop_footer` | Reserved shop footer, visually separated from purchasable items | Anchored adaptive banner | REVIEW |
| `inline_ad_shop_or_collection` | Scrollable shop/collection list; clearly labelled and not confused with game content | Inline adaptive banner or native | REVIEW |
| `native_menu_promo_card` | Dedicated secondary-menu card, clearly labelled; never beside or disguised as the primary Play CTA | Native | REVIEW |
| `interstitial_after_level_result` | After the result is acknowledged and before the next transition; preserve the result ceremony | Interstitial | REVIEW |
| `interstitial_between_levels` | Between completed level and next briefing; never on retry | Interstitial | REVIEW |
| `rewarded_double_coins` | Optional win-card action with exact reward stated | Rewarded | REVIEW |
| `rewarded_retry_or_second_chance` | Optional loss-screen offer; normal free retry/exit remains available | Rewarded | REVIEW |
| `rewarded_daily_bonus` | Optional bonus after the normal daily reward remains freely claimable | Rewarded | REVIEW |
| `rewarded_cosmetic_trial` | Temporary cosmetic preview/trial; never imply permanent ownership | Rewarded | REVIEW |
| `rewarded_optional_boost` | Optional non-essential pre-level boost; must not change core balance or be required | Rewarded | REVIEW |
| `rewarded_interstitial_level_transition` | Natural transition with advance disclosure and explicit skip/continue-without-reward | Rewarded interstitial | OFF |

The registry may contain disabled candidates for future configuration, but do not create unused
UI, request ads for disabled placements, or implement every candidate simply because it is listed.
Select a small, non-intrusive launch set after reviewing actual game flow.

## Format-specific implementation requirements

### Banner and adaptive banner
- Use anchored adaptive sizing for a fixed screen edge; use inline adaptive only in a scrollable
  content region.
- Recalculate after safe-area, orientation, or window-size changes.
- Show only on explicitly approved non-gameplay screens such as menu, level select, or shop.
- Hide/destroy on navigation away. Never cover the mascot, Play CTA, currency, navigation,
  shop purchase controls, or gameplay touch controls.
- Reserve layout space so the ad never overlaps or shifts controls unexpectedly.

### Interstitial
- Preload after SDK initialization.
- Show only at a verified natural break after the player has seen and acknowledged the result.
- Enforce per-session cap, minimum time interval, and level-count cadence.
- Never show at launch, during gameplay, in pause, on retry, after crash recovery, or immediately
  after another full-screen ad.
- Ensure one full-screen ad cannot overlap another full-screen ad or a consent dialog.

### Rewarded
- Require a direct user action and disclose the exact reward before playback.
- Grant only from the SDK reward callback and the project's approved verification path.
- Make reward delivery idempotent; one completed impression can grant at most one reward.
- Early close, failed playback, missing reward callback, or duplicate callback must not grant it.

### Rewarded interstitial
- Show the required pre-ad intro/disclosure and a clear skip/continue-without-reward choice.
- It must not behave like a mandatory interstitial. The user can proceed without accepting it.
- Default OFF until the opt-out flow, cadence, and device behavior are verified.

### Native
- Use SDK-provided headline, body, icon/media, advertiser, and call-to-action assets as supported.
- Include a prominent “Ad” or “Sponsored” label and all required attribution.
- Do not disguise the ad as a game card, currency, level unlock, character, quest, or shop control.
- Keep click targets and ad attribution separate from surrounding game UI.

### App open
- Use the official app-open lifecycle for the selected Unity plugin version and enforce ad freshness/expiry.
- Do not show on every foreground event, after a short interruption, during active gameplay,
  while paused, or when the player expects immediate interaction.
- Do not let an app-open ad block a cold start or hide a slow-loading defect.
- Default OFF for initial release unless separately approved.

### Mediation and experimental formats
- Mediation is a separate optional expansion. Do not add third-party adapters/SDKs without
  separate approval and review of format support, SDK versions, privacy disclosures, and regions.
- Do not implement beta/experimental formats unless officially supported by the chosen Unity
  plugin and verified on the actual Android devices/build target.

## Architecture and configuration

- Use a centralized `AdPlacementRegistry` (ScriptableObject or equivalent) and one `IAdService`.
- Keep SDK calls out of gameplay and screen scripts. Use format-specific loaders/controllers behind
  the service boundary.
- Provide a full-screen ad coordinator so interstitial, rewarded, rewarded interstitial, app-open,
  and consent UI cannot overlap.
- Use distinct ad unit IDs per format/placement where required for reporting. Keep Android IDs
  separate from any future iOS IDs.
- Keep production identifiers out of source control. Use Google test IDs/test devices in development
  and QA, empty safe defaults, and no sensitive identifiers in logs.
- Keep the stub/offline service deterministic, ad-free, and fully playable.

## Privacy, consent, and audience

- Verify current official Google Play, AdMob, UMP, and regional privacy requirements before coding.
  Record source URLs, review date, plugin/SDK versions, supported regions, and approved audience
  classification.
- Implement the currently required consent flow for each supported region. Update consent
  information, present required forms, and initialize/request ads only in the documented order
  for the selected SDK version.
- Do not assume “general audience” means adults only. Apply Families requirements, COPPA, GDPR-K,
  or equivalent requirements wherever actual audience, content, jurisdiction, or platform
  classification makes them applicable.
- Request personalized ads only where legally permitted and valid consent/eligibility signals allow.
  Otherwise use the correct non-personalized or limited-ad mode. Respect withdrawal, opt-out,
  and privacy choices.
- Update privacy policy, consent UX, Data safety, target-audience/content-rating declarations,
  and store copy together. Disclose actual SDK data collection, sharing, retention, and purposes.

## Safety, cadence, and gameplay

- No ad may be required to start, play, finish, retry, unlock core progression, or claim the base
  daily reward.
- No ads during active gameplay, tutorials, cutscenes, pause menus, or critical input moments.
- Keep ads away from controls and primary CTAs to prevent accidental clicks.
- No deceptive UI, forced clicks, fake close buttons, disguised native ads, ad stacking, or
  excessive repeated prompts.
- Use a central `CanRequestAds` policy/consent gate plus per-placement eligibility. If consent,
  eligibility, network, SDK, or policy state is uncertain, fail closed to ad-free play.
- Ads must not break pause/time-scale ownership, duplicate callbacks, change save schema, or alter
  gameplay balance.
- Offline, no-fill, initialization failure, consent denied/unavailable, and SDK errors must hide or
  disable ad UI and never block progression.
- Do not add remove-ads IAP, subscriptions, or other purchases in this phase unless separately
  scoped, approved, and reviewed for the actual audience and regions.

## Tests

- Unit-test registry validation, placement eligibility, cooldowns, session caps, and full-screen
  ad arbitration.
- Test consent required/not required/denied/withdrawn/unavailable and personalized vs
  non-personalized/limited-ad request selection.
- Test each enabled format's load/show/fail/close/reload lifecycle and resource cleanup.
- Test boot, foreground return, menu, level select, shop, win, lose, retry, pause, gameplay,
  offline, and no-fill states.
- Test reward success, early close, failure, duplicate/stale callbacks, and duplicate-claim prevention.
- Test safe areas, 16:9, 4:3, ultrawide, orientation changes, and adaptive banner resizing.
- Physical-device QA must use test ad units only. Never click live ads to test them.

## Deliverables

- `AdPlacementRegistry` and documented placement catalogue.
- `IAdService` implementation and ad-free stub.
- Format-specific loaders/controllers behind the service boundary.
- `AdCadence` / `AdFrequencyPolicy`, `RewardRules`, consent/eligibility gate, and full-screen
  ad coordinator.
- Placement status for every candidate: ENABLED, DISABLED, or DEFERRED, with a reason.
- Privacy/policy review evidence, tests, and device QA report.
- No production ad IDs committed to source control.

## Acceptance

- All six standard formats are evaluated; only approved placements are enabled.
- Every enabled placement has a documented screen/state, UX rationale, eligibility rule,
  frequency cap/cooldown, and automated test.
- Audience classification, consent behavior, privacy disclosures, and Play Console materials
  match actual SDK behavior.
- No ad interrupts active gameplay or blocks progression.
- Rewards are granted exactly once and only after confirmed completion.
- Offline/stub builds remain fully playable and ad-free.
- All tests pass. If audience, consent, SDK support, policy, or release approval is uncertain,
  leave ads disabled and report BLOCKED.

------------------------------------------------------------------------

# Prompt 10 --- Device QA and release

## Read first

-   `docs/PROFESSIONALIZATION_AUDIT.md`
-   `docs/PLAY_STORE_CHECKLIST.md`
-   `docs/PRIVACY_POLICY.md`
-   Current release configuration and signing procedure

## Objective

Validate the release candidate on representative Android devices and
produce a reproducible signed artifact from the exact tested commit.

## Tasks

1.  Confirm all preceding phases are complete. List any known failures
    or deferred work. Do not release with silently failing acceptance
    criteria.
2.  Confirm package ID remains `com.zoochaos.monkeyprank`. Verify branding
    in source, assets, metadata, and built artifact.
3.  Bump version only according to the release owner's approved
    versioning plan. Do not assume a version number or increment code
    without checking Play Console history and release configuration.
4.  Build the AAB/APK from a clean, recorded commit using the approved
    signing configuration. Never print, commit, or expose signing
    secrets.
5.  Record commit hash, Unity version, build target, version name/code,
    artifact size, and SHA-256.
6.  Run a three-tier device test (low-, mid-, and high-range Android
    devices) when devices are available. Test cold start, menu, Level 1,
    a later level, win/lose, shop, settings, and a 20-minute session.
7.  Record FPS/frame-time p95, thermal behavior, battery impact,
    crashes, ANRs, safe-area/notch behavior, and any visual/input
    defects. If a device tier is unavailable, mark it NOT TESTED.
8.  Verify privacy-policy HTTPS availability and consistency with actual
    data collection and SDK behavior. Do not claim GitHub Pages is live
    without opening and verifying the URL.
9.  Add a neutral in-app review request only if the platform API is
    correctly integrated and the request is shown after an appropriate
    positive moment. No review gate, reward, or pressure.
10. Check accessibility: readable text, distinguishable color/icon
    states, reduce motion, left-handed mode if supported, and
    screen-reader labels where feasible.
11. Prepare staged rollout recommendations only after the release owner
    confirms the release channel and monitoring access. Do not publish
    or roll out without explicit authorization.

## Acceptance

-   Signed artifact is built from the recorded tested commit.
-   SHA-256 and build metadata are recorded.
-   Device report clearly distinguishes PASS, FAIL, and NOT TESTED.
-   Privacy URL is verified over HTTPS.
-   Package ID and branding are correct.
-   No release or rollout is performed without explicit approval.

------------------------------------------------------------------------

# B. Recommended execution order and stop conditions

  -----------------------------------------------------------------------
  Phase                   Main output             Must stop if
  ----------------------- ----------------------- -----------------------
  0                       Verified baseline       Existing work is at
                                                  risk or tests cannot be
                                                  reliably assessed

  1                       Reusable UI kit         Existing UIFactory
                                                  callers break

  2                       Loading screen          Boot lifecycle cannot
                                                  be made reliable

  3                       Main menu               Progression semantics
                                                  are unclear or
                                                  navigation regresses

  4                       HUD                     Input behavior changes
                                                  or 4:3 overlap remains

  5                       Briefing                Pause/time-scale
                                                  ownership is unclear

  6                       Result ceremony         Reward duplication or
                                                  render-resource leaks
                                                  occur

  7                       World dressing          Performance budgets or
                                                  gameplay paths regress

  8                       Store assets            Claims/scenes cannot be
                                                  verified as real

  9                       Ads (optional, gated)   Any policy, privacy,
                                                  SDK, or release gate is
                                                  incomplete

  10                      Device QA/release       Any critical test,
                                                  privacy, signing, or
                                                  device gate fails
  -----------------------------------------------------------------------

## Two-day emergency priority

If only two days are available, do not attempt the entire roadmap. First
complete Prompt 0, then prioritize: 1. Prompt 1, limited to the core
panel/button primitives. 2. Prompt 3, limited to the hero menu and
visible mascot. 3. Prompt 6, limited to a polished win/lose result
layout. 4. Prompt 4, specifically the 4:3 overlap and touch-control
readability. 5. Prompt 8, only after capturing real current gameplay.

Defer world-wide dressing, monetization, and release claims. A smaller
verified improvement is preferable to a broad untested rewrite.

------------------------------------------------------------------------

# C. Important corrections made during optimization

-   Replaced assumed repository facts with mandatory inspection and
    verification.
-   Added explicit protection for pre-existing and untracked user work.
-   Clarified that test counts and tool commands must be verified, not
    copied as assumptions.
-   Added failure handling, cleanup, resource ownership, and lifecycle
    checks for loading, briefing, and result-photo systems.
-   Prevented the briefing from blindly resetting `Time.timeScale` when
    pause or hit-stop may own it.
-   Removed ad-related HUD messaging from the core HUD phase;
    advertising remains strictly gated.
-   Made the ads phase optional and dependent on current official policy
    review.
-   Prevented fabricated store scenes, feature claims, asset captures,
    and release evidence.
-   Changed release instructions so signing, versioning, publishing, and
    rollout require verified configuration and explicit authorization.
-   Added a consistent evidence-based completion report to every phase.


---

## Final execution sequence

1. Prompt 0 — baseline and visual-regression harness.
2. Prompt 1 — reusable Toy Diorama UI kit.
3. Prompt 2 — boot/loading screen.
4. Prompt 3 — main menu recomposition.
5. Prompt 4 — in-level HUD.
6. Prompt 5 — level briefing and first 60 seconds.
7. Prompt 6 — win/lose ceremony.
8. Prompt 7 — world dressing, lighting, and signature moments.
9. Prompt 8 — store assets and ASO.
10. Prompt 9 — general-audience ads, evaluate all six standard AdMob formats and enable only approved placements after audience, consent, privacy, policy, and release gates pass; otherwise leave disabled.
11. Prompt 10 — device QA and release; publishing/rollout still requires explicit owner authorization.

**Two-day emergency scope:** follow the reduced priority plan in Appendix B, but do not delete or weaken any original design requirement in Appendix A. Mark deferred work explicitly.

**Important:** this pack is a prompt/specification document, not evidence that implementation, tests, device QA, policy review, signing, or release have been completed.
