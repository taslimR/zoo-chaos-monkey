# Professionalization Audit — Monkey Prank in the Zoo

**Date:** 4 December 2026  
**Build audited:** 1.1.0 (Android version code 2)  
**Package:** `com.zoochaos.monkeyprank`  
**Engine:** Unity 6 LTS `6000.0.85f2`, URP, Android, ARM64, IL2CPP  
**Scope:** Read-only audit of code, docs, store assets, build artifacts, tests, Editor performance, UI at four aspect ratios, and the live Play listing for the closest competitor. The audit itself made no source, scene, package, or store-asset changes. The three decisions recorded on 5 December 2026 and the follow-up brand transition in section 1a were applied after the audit.

---

## 1. Executive summary

This is a **well-engineered vertical slice** with unusual strengths for an indie project: 240 automated tests, a clear service boundary, a small offline build, a readable HUD, a real daily challenge, and a coherent procedural art language. It is **not yet a professional store product**. The gap is no longer “does the game work?”; it is **identity, content volume, presentation, measurement, monetization, and launch execution**.

**Overall score: 2.9 / 5.**

The three highest-leverage facts from this audit:

1. **The brand was dangerously close to the competitor.** At audit time the live app was **“Zoo Chaos Monkey Prank Game 3D”** by Avar Games (1M+ installs, 4.6★), while this project’s in-game wordmark and feature graphic said **“ZOO CHAOS”** and the publisher was “Zoo Chaos Studio”. That was a real confusion/trademark risk. The consumer brand has since been replaced with **“Monkey Prank in the Zoo”** / **“Monkey Prank Studio”**; a formal trademark/store search is still required.
2. **The game is technically healthy but not device-proven.** The suite is green, but the last signed artifacts predate `HEAD`, a fresh signed build could not be reproduced in this session (keystore password unavailable), and there is no on-device performance or crash data. The Editor profile shows **~1,027 draw calls** and **~21 KB GC per frame** at Mobile quality.
3. **The product is still feature-complete-prototype, not premium.** The strongest areas are clarity and testability. The weakest are visual identity, content volume, store presence, monetization, analytics, and live operations.

**Recommended positioning:** a **tight, polished, mobile-first zoo stealth-comedy** with authored levels, daily challenges, and mastery — **not** an open-world sandbox clone. Win on clarity, personality, performance, and finish.

**Do not start with ads.** Fix the brand, prove the build on devices, establish measurement, and only then add monetization with the privacy/store changes shipped in the same release.

---

## 1a. Decisions recorded 5 December 2026

The three blocking product decisions are now made.

| Decision | Choice | Consequence |
| --- | --- | --- |
| **Brand** | Replace “Zoo Chaos” with **“Monkey Prank in the Zoo”** | Player-facing UI, 3D signage, store assets, docs, and the publisher name now use the new brand. Internal identifiers — the C# namespace, resource paths, package ID `com.zoochaos.monkeyprank`, and save schema — are intentionally unchanged to avoid breaking references and store identity. A formal trademark/store search is still required. |
| **Monetization** | **Rewarded ads + capped interstitials** | Ads stay behind `IAdService`. Rewarded is optional and win-card only; interstitials are between levels and capped. No gameplay banners. Remove-ads IAP is deferred. |
| **Audience** | **Child-directed** | Google Play Families policy applies. Ads must be non-personalized, family-safe, and served only through Families self-certified SDK versions, with no AAID/`AD_ID` transmission. Privacy policy, Data safety, content rating, and store copy must change in the same release as the ads. |

**Implication:** the ad plan is now materially more constrained than a general-audience rewarded/interstitial plan. Treat the child-directed rules as design requirements, not a post-launch compliance task.

---

## 2. What was measured

| Area | Method | Result |
| --- | --- | --- |
| EditMode tests | `unity command test run --mode editor` | **208 / 208 passed**, 0 failed |
| PlayMode tests | `unity command test run --mode playmode` | **32 / 32 passed**, 0 failed, 47.38 s |
| APK metadata | `aapt2 dump badging Builds/Android/ZooChaos.apk` | `1.1.0` (code 2), min API 26, target API 36, `arm64-v8a`, label “Monkey Prank in the Zoo” |
| APK permissions | `aapt2 dump badging` | `VIBRATE` + Unity’s `DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION`; **no `INTERNET`** |
| APK size | Filesystem | **36 MB** (`ZooChaos.apk`, built 4 Dec 00:55) |
| AAB size | Filesystem | **37 MB** (`ZooChaos.aab`, built 2 Dec 03:29) |
| APK SHA-256 | `sha256sum` | `c56b1c4662ffe205771c6d24cf0e6cb9078d9c2e8abd0104968fa32f8c0acd52` |
| Fresh signed build | `Tools/Monkey Prank/Build Android APK` from `HEAD` | **Failed at signing**: “Unable to sign the application; please provide passwords!” Validation itself passed. |
| UI, 16:9 | 1280×720 and 1920×1080 captures | No clipping or overlap; HUD readable |
| UI, 20:9 | 2400×1080 captures | No clipping; right-side controls sit near the edge but inside the frame |
| UI, 4:3 | 1440×1080 captures | **Prompt pill overlaps `CrouchButton` by roughly 30 px**; otherwise fits |
| UI, small text | Reference-size calculation | Level-card star rules use **16 reference units**, about **11 px at 720p** |
| Performance, Mobile quality | Profiler, level 1, 1280×720, 180 frames | Draw calls **1,027 median** (981–1,093), triangles **~331.5k**, SetPass **115 median** (67–187), CPU total **16.3 ms median / 23.6 ms p95**, GC **20.8 KB median / 31.0 KB p95 per frame** |
| Performance, PC quality | Profiler, same scene | Draw calls **1,619 median**, triangles **~553k**, CPU total **17.7 ms median** — confirms the Android “Mobile” quality is the relevant profile |
| Load time | Editor, hot cache | Main menu **1.17 s**; Level 1 **0.98 s** |
| Device profile | Physical Android device | **Not available in this environment** — no `adb`, no device connected |
| Notch / cutout | `Screen.safeArea` simulation | **Not validated**; `SafeAreaFitter` exists and is used |
| Competitor | Google Play, accessed 4 Dec 2026 | 4.6★, 772 reviews, **1M+ downloads**, Everyone, contains ads + IAP, updated 29 Nov 2026 |

**Caveat:** the performance numbers are from the Linux Editor on a desktop, not a mid-range phone. They are useful for relative comparisons and for finding structural problems (draw calls, GC), not for promising device FPS. The Editor’s PC-quality numbers are included only to show how much the Android Mobile profile already saves.

---

## 3. Competitor teardown

**App:** Zoo Chaos Monkey Prank Game 3D  
**Developer:** Avar Games (AVAR GAMES SL, Spain)  
**Play data (4 Dec 2026):** 4.6★, 772 reviews, 1M+ downloads, Everyone, contains ads and in-app purchases, updated 29 Nov 2026. Data safety says the app **may share location, app info and performance, and device or other IDs** with third parties; data is encrypted in transit; data cannot be deleted. The same page also says **“No data collected”**, which is internally inconsistent with the sharing declaration — a useful reminder to make this project’s own Data safety answers precise. The listing has a support website and email.

**What the listing promises**

- Escape a cage and explore a “massive open-world 3D zoo”.
- Prank guards, visitors, and staff; run, jump, swing, climb.
- Stealth chases with angry keepers.
- Puzzles, hidden keys, locked gates, and freeing caged animals.
- A zoo of animals: lions, tigers, elephants, giraffes, snakes.
- “Dozens of levels” with prank missions and survival challenges.
- Offline, free to play, high-score chasing.

**What they do better than this project**

| Area | Competitor advantage | Implication |
| --- | --- | --- |
| Scope fantasy | Open world, cage escape, free the animals | Easier to sell in a screenshot and a five-second pitch |
| Content volume | “Dozens” of levels, many animals, secrets | 12 levels reads as a demo by comparison |
| Store proof | 1M+ installs, 4.6★, 772 reviews | Social proof is doing a lot of conversion work |
| Monetization | Ads + IAP already operating | Revenue and live-ops budget exist |
| ASO | Keyword-rich title and copy, large install base | Hard to out-rank on generic “zoo monkey” terms |
| Update cadence | “Easier to follow missions and stability improvements” | They are actively tuning onboarding |

**What this project does better**

| Area | This project advantage | Why it matters |
| --- | --- | --- |
| Level design clarity | Authored objectives, star breakdown, “what you missed” guidance | Lower frustration, better completion |
| Progression | Stars, mastery, Golden Bananas, daily challenge, XP, upgrades, skins | A real return loop, not just a sandbox |
| UX | Safe-area HUD, mobile-first tutorial, help, threat cues, banana compass | Better first session on a phone |
| Testability | 240 automated tests and a release guard | Lower regression risk |
| Footprint | 36 MB APK, offline, no account | Fast install, privacy-friendly |
| Privacy | No network permission, no SDKs, no data collection | A genuine trust differentiator — until ads are added |

**What not to copy**

- Do not chase open-world scope. It is expensive, hard to polish, and not this game’s strength.
- Do not copy the competitor’s data-sharing profile or forced-ad feel.
- Do not copy the “Zoo Chaos” name/wordmark. That is the competitor’s leading brand.

**Positioning statement to test**

> “A tight, hand-authored zoo stealth-comedy: 18 levels, daily challenges, and mastery — built for phones, not a sandbox.”

---

## 4. Scorecard

| Category | Score (1–5) | Rationale |
| --- | ---: | --- |
| Store presence | **2** | Assets are ready, but the app is not live, has no rating/install proof, GitHub Pages is not enabled, and there is no public support site. |
| Content | **3** | 12 levels, 6 zones, 10 pranks, daily challenge, 6 skins, 6 upgrades, mastery. Solid for a vertical slice; thin against “dozens” and an open world. |
| Visual polish | **3** | Coherent, readable procedural low-poly style. But it still reads as “clean prototype”: text wordmark, flat store icon, simple lighting, few signature moments. |
| Audio | **3** | Fully synthesized adaptive music and varied SFX; technically impressive. Likely repetitive over long sessions; no ambience layers, voice, or mixer buses. |
| UX | **4** | Mobile-first controls, safe-area HUD, tutorial, help, threat cues, star breakdown. 4:3 prompt overlap and tiny level-card text keep it from a 5. |
| Accessibility | **3** | Reduce motion, left-handed mode, color+icon cues, haptics toggle. No text scaling, screen-reader labels, colorblind mode, or remapping. |
| Technical quality | **3** | 240 green tests, small build, release guard. But ~1,000 draw calls, ~21 KB GC/frame, no device/crash data, and signed builds are not reproducible headlessly. |
| Monetization | **2** | No ads or IAP. `IAdService` and `IPurchaseService` stubs exist, but there is no revenue and no consent/privacy implementation. |
| ASO | **2** | 8 screenshots, 512×512 icon, 1024×500 feature graphic. No captions, no video, no icon A/B test, no live listing, no keyword-tested subtitle. |
| Live ops | **2** | A deterministic daily challenge is a good start. No remote config, events, analytics, seasonal cadence, or review-response loop. |
| Privacy | **5** | Offline, no data collection, `allowBackup=false`, only `VIBRATE`, clear policy. This becomes a liability if ads/analytics are added without a full policy rewrite. |
| Differentiation | **3** | Authored stealth-comedy + clarity is a real niche. But the brand, icon, and art are not distinctive enough yet to own it. |
| **Overall** | **2.9** | Average of the 12 categories. Strong engineering, weak productization. |

---

## 5. Top 20 gaps, ranked by impact vs effort

Effort: **S** = days, **M** = 1–2 weeks, **L** = 3+ weeks. Impact is the expected effect on launch quality, conversion, retention, or risk.

| # | Gap | Impact | Effort | Evidence / why now |
| ---: | --- | --- | --- | --- |
| 1 | **Complete the brand transition and run a trademark/store check** | High | S | Consumer brand, 3D signage, store assets, docs, and publisher name now say “Monkey Prank in the Zoo” / “Monkey Prank Studio”. Package ID and internal namespace are intentionally unchanged. Still required: formal trademark/store search, updated screenshots and listing, and a check that no old wordmark survives in build artifacts or metadata. |
| 2 | **Launch and validate on real devices** | High | M | No Play listing, no device matrix, no notch/thermal/battery data. The game is not yet proven outside the Editor. |
| 3 | **Make signed builds reproducible** | High | S | A fresh build from `HEAD` failed at signing: “please provide passwords”. The AAB is from 2 Dec and the APK from 4 Dec 00:55, both before `HEAD`. |
| 4 | **Cut draw calls and batch the world** | High | M | 1,027 median draw calls and 331k triangles at Mobile quality, with 1,599 GameObjects. This is the most likely device bottleneck. |
| 5 | **Fix the first 60 seconds** | High | M | The level intro title is low-contrast over the scene; the tutorial banner competes with the HUD; the first action is not staged as a guaranteed laugh. |
| 6 | **Build a real visual identity** | High | L | Text wordmark, flat vector icon, generic low-poly characters. Needs a logo, palette discipline, silhouette rules, and one signature VFX moment. |
| 7 | **Add content depth** | High | L | 12 levels vs the competitor’s “dozens”. Add 6 levels, 2 zones, 3 pranks, 2 NPC archetypes, and a Free Play mode. |
| 8 | **Add analytics and crash reporting** | High | M | Only `DebugAnalyticsService` exists. There is no way to measure tutorial drop-off, level failure, retention, or crashes. |
| 9 | **Upgrade the store listing** | High | M | 8 screenshots but no captions/video/icon variants; copy says “NO ADS” and “fully offline”, which blocks a future ad release. |
| 10 | **Add rewarded ads + capped interstitials under the child-directed Families rules** | High | M | No ads today. The `IAdService` boundary exists, but the adapter must set AdMob age treatment **CHILD** and max ad content rating **G**, remove `AD_ID`, use only Families self-certified SDK versions, cap interstitials between levels, and ship with updated privacy/Data safety/store copy. Remove-ads IAP is deferred. |
| 11 | **Defer remove-ads IAP for the child-directed launch** | Low | M | `IPurchaseService` is a stub. A paid remove-ads product aimed at children needs legal and parental-consent review, so it is not part of the launch scope. Revisit after the ad release is stable. |
| 12 | **Accessibility pass** | Medium | M | Level-card rules are ~11 px at 720p. No text scaling, screen-reader labels, colorblind-safe mode, or remapping. |
| 13 | **Retention meta beyond daily** | Medium | L | No weekly challenge, login calendar, collection book, stats page, or “next goal” card. |
| 14 | **Achievements** | Medium | M | No achievement system. The competitor has missions and high-score chasing. |
| 15 | **Localization foundation** | Medium | L | English-only UI and store copy. Add string tables and a top-5 language plan before content doubles. |
| 16 | **Fix 4:3 prompt overlap / notch safe area** | Medium | S | At 1440×1080 the prompt pill overlaps `CrouchButton` by ~30 px; notch behavior is unverified on hardware. |
| 17 | **Reduce per-frame GC** | Medium | M | ~20.8 KB/frame median, ~31 KB p95. At 60 FPS this is ~1.2 MB/s of garbage and periodic spikes. |
| 18 | **Add remote config / feature flags** | Medium | M | Ad frequency, difficulty tuning, and event toggles are all compiled in. A safe offline default is required. |
| 19 | **Establish a live-ops cadence** | Medium | Ongoing | No seasonal event, no update plan, no review-response process, no KPI review loop. |
| 20 | **Add in-app review + public support site** | Medium | S | No review prompt; GitHub Pages is not enabled. The privacy policy URL is not live yet. |

**Also observed but not ranked:** the Editor log contains `InputSystem` assertions (`Map must be contained in state`) around play-mode startup. Tests pass, but this should be reproduced and fixed in the technical-quality phase.

---

## 6. Twelve-week backlog

This maps directly to the professionalization plan. Adjust durations for team size; this assumes one developer with AI assistance. Do not run phases in parallel unless the dependencies below are respected.

| Week | Phase | Deliverables | Exit criteria |
| --- | --- | --- | --- |
| **1** | **0. Audit & baseline** | This audit; device matrix; brand decision; signing runbook; KPI/dashboard spec; approved backlog | Audit approved; brand direction chosen; keystore/signing procedure documented and tested |
| **2–3** | **1. Visual & UX polish** | Art-direction doc; logo/wordmark; menu and HUD polish; lighting/post/VFX pass; first-60-seconds rewrite; before/after captures at 4 aspect ratios | Stable 60 FPS target on the reference device; no HUD overlap/clipping; brand approved |
| **4–6** | **2. Content depth** | 6 new levels (18 total), 2 new zones, 3 pranks, 2 NPC/animal archetypes, one optional rescue/key mechanic, Free Play mode, 20 achievements, schema-7 migration | 18 levels completable; Free Play survives restart; achievements never double-award; all tests green |
| **7–8** | **3. Retention & meta** | Weekly challenge, 7-day login calendar, collection book, mastery rewards, stats page, next-goal card, analytics events | Visible 7-day return path; no duplicate reward or UTC/clock exploit; migrations clean |
| **9–10** | **4. Monetization (child-directed)** | AdMob adapter behind `IAdService`; age treatment **CHILD**; max ad content rating **G**; `AD_ID` removed; rewarded win-card only; capped between-level interstitials; no gameplay banners; no remove-ads IAP; privacy/Data safety/content-rating/store updates; frequency-policy tests | Test ads on a physical device; offline failure is graceful; no gameplay interruption; Families policy checklist signed off; tests green |
| **10–11** | **5. Technical quality** | Crash reporting, product analytics, remote config, performance budgets, 3-device matrix, localization foundation, accessibility pass | Crash-free target measured; p95 frame-time target met; ANR below Play threshold; no text-scaling breakage |
| **11–12** | **6. Store, ASO & launch** | Icon variants, 8 captioned screenshots, 15–30 s gameplay video, keyword-tested description, closed test with 20+ testers, staged rollout plan | Listing approved; internal test passed; rollout plan signed off |
| **Ongoing** | **7. Live ops** | Monthly content/balance update, seasonal event, review responses, KPI review | Cadence sustained; retention and rating trends reviewed monthly |

### Dependencies and guardrails

- **Brand decision before Phase 1.** Every screenshot, icon, video, and wordmark depends on it.
- **Signing runbook before Phase 2.** Do not accumulate unreproducible builds.
- **Analytics before Phase 3.** Retention work without measurement is guesswork.
- **Privacy/store rewrite in the same release as ads.** Never ship an ad SDK while the policy still says “no ads”.
- **Device performance before content scale-up.** Adding 6 levels to a 1,000-draw-call scene will make the problem worse.
- **No open-world scope.** Free Play is a bounded sandbox, not a second game.

---

## 7. Baseline vs target metrics

Treat targets as starting goals, not guarantees. “Unmeasured” is an honest baseline, not a failure.

| Metric | Baseline (this audit) | Target | Notes |
| --- | --- | --- | --- |
| Store status | Not published | Internal → closed → staged production | Enable Pages and upload the AAB first |
| Rating | No rating | 4.5★+ | Needs a live listing and review prompt |
| Installs | 0 | First 1,000 in 30 days | Aspirational; depends on ASO and closed test |
| Tests | 208 EditMode + 32 PlayMode, all green | Keep 100% green | Add coverage for every new pure helper |
| APK size | 36 MB | < 100 MB | Already strong |
| AAB freshness | 37 MB, built 2 Dec | Rebuild from every release tag | Current AAB predates `HEAD` |
| Draw calls | 1,027 median | < 300 | Biggest device-performance lever |
| Triangles | 331k | < 250k | Combine/instance repeated props |
| SetPass calls | 115 median (67–187) | < 80 | Material/atlas discipline |
| GC per frame | 20.8 KB median; 31 KB p95 | < 2 KB | Remove per-frame allocations |
| CPU frame time | 16.3 ms median; 23.6 ms p95 (Editor) | 16.6 ms p95 on mid-range device | Device measurement required |
| Load time | 0.98 s hot Editor | < 3 s cold on mid-range | Measure cold start on device |
| Crash-free sessions | Unmeasured | 99.5%+ | Needs crash reporting |
| ANR rate | Unmeasured | Below Play bad-behavior threshold | Test long levels and low memory |
| D1 retention | Unmeasured | 30%+ | Needs analytics |
| D7 retention | Unmeasured | 10%+ | Daily/weekly loop |
| Tutorial completion | Unmeasured | 80%+ | Instrument the tutorial steps |
| Level 3 completion | Unmeasured | 60%+ | Instrument level end reasons |
| Rewarded opt-in | N/A | 20–30% of eligible sessions | After ads ship |
| Remove-ads conversion | N/A | 1–2% of active players | After billing ships |
| Privacy posture | Offline, no data | Ads disclosed + consent + privacy options | Must change in the ad release |
| Build reproducibility | Manual keystore password | Scripted/CI signed build | Add version/hash manifest |

---

## 8. Top five risks

| # | Risk | Likelihood | Impact | Mitigation |
| ---: | --- | --- | --- | --- |
| 1 | **Brand transition incomplete / residual trademark risk** | Medium | High | The consumer brand is now “Monkey Prank in the Zoo” and the publisher is “Monkey Prank Studio”. Keep the package ID to preserve store identity, but run a formal trademark/store search, regenerate screenshots and the feature graphic, and verify that no old “Zoo Chaos” wordmark survives in build artifacts or listing metadata. |
| 2 | **Child-directed ad non-compliance** | High | High | Ship policy, Data safety, content rating, ads declaration, store copy, and ad code in the same release. Set age treatment **CHILD** and max ad content rating **G**, remove `AD_ID`, use only Families self-certified SDK versions, serve no personalized ads, and keep rewarded ads optional and closeable after 5 seconds. Never ship test IDs or debug geography. |
| 3 | **Device performance and jank** | Medium | High | Set draw-call/GC/frame budgets; profile on 3 physical devices; fix batching and GC before adding levels; test thermal throttling and low-memory behavior. |
| 4 | **Release-process fragility** | High | Medium | Document the keystore/password procedure; rebuild the AAB from `HEAD`; add a version/hash manifest; automate validation; never upload a stale artifact. |
| 5 | **Scope creep into open world** | Medium | High | Freeze scope to authored levels + bounded Free Play. Say no to “massive open world” and “dozens of animals” until the core is profitable. |

**Additional watch item:** the audience decision is **child-directed**, so the game must meet Google Play Families policy from the next store submission onward. That means child-only age groups, non-personalized family-safe ads, no AAID/`AD_ID`, Families self-certified ad SDK versions, and a privacy policy that accurately describes any SDK data use. Do not opt into “Designed for Families” until its extra obligations are complete. A paid remove-ads IAP is deferred because it adds parental-consent and commercial-pressure questions in a child-directed product.

---

## 9. Immediate next steps (next 7 days, no feature code)

**Decided on 5 December 2026:** brand replaced with “Monkey Prank in the Zoo”; monetization is rewarded + capped interstitial; audience is child-directed.

Remaining:

1. **Approve this audit and the updated 12-week backlog.**
2. **Complete the brand transition.** Run a Play Store and trademark search for “Monkey Prank in the Zoo”; regenerate the feature graphic and all eight screenshots; confirm no old wordmark remains in build artifacts or listing metadata. Keep the package ID.
3. **Fix signing.** Provide the keystore alias/password for the release session or set up CI signing; rebuild the AAB from `HEAD` and record the hash.
4. **Enable GitHub Pages** for `docs/` and verify the privacy-policy URL over HTTPS.
5. **Run a 3-device smoke test** (low/mid/high Android) and record cold start, FPS, thermal behavior, crashes, and notch safe areas.
6. **Instrument the funnel before content scale-up.** Use a child-directed-safe analytics/crash setup, update the privacy policy first, and keep a safe offline default.

Then start **Phase 1 (visual/UX)**. Do not start ads or content expansion first. When ads begin, implement the child-directed constraints in section 1a and the planned-monetization notes in `PLAY_CONSOLE_ANSWERS.md` as release blockers, not follow-ups.

---

## 10. Appendix

### A. Test commands and results

```text
unity command test run --mode editor --project-path /home/hridoy/zoo-chaos-monkey
→ 208 passed, 0 failed

unity command test run --mode playmode --async-tests --project-path /home/hridoy/zoo-chaos-monkey
→ 32 passed, 0 failed, duration 47.38 s
```

The PlayMode suite includes boot flow, daily challenge, elite keeper, goat thief, Golden Banana, guided tour, HUD feedback, level smoke, mastery, movement feel, prank button, prank chain, results/guidance, settings, touch input, upgrade cooldown, and world variety.

### B. Build metadata

```text
Package:        com.zoochaos.monkeyprank
Version:        1.1.0 (version code 2)
Min / target:   API 26 / API 36
ABI:            arm64-v8a
Label:          Monkey Prank in the Zoo
APK:            36 MB, built 4 Dec 2026 00:55
AAB:            37 MB, built 2 Dec 2026 03:29
APK SHA-256:    c56b1c4662ffe205771c6d24cf0e6cb9078d9c2e8abd0104968fa32f8c0acd52
Permissions:    VIBRATE, DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION
No INTERNET permission in the audited APK.
```

**Fresh-build note:** `Tools > Monkey Prank > Validate Release Build` passed. `Tools > Monkey Prank > Build Android APK` then failed in `BuildPipeline` with:

```text
UnityException: Can not sign the application
Unable to sign the application; please provide passwords!
```

This is a process/secret-management gap, not a compile error. The existing APK/AAB are valid 1.1.0 artifacts, but they are not from the current `HEAD`.

### C. UI capture matrix

| Screen | 1280×720 | 1920×1080 | 2400×1080 | 1440×1080 |
| --- | --- | --- | --- | --- |
| Main menu | OK | OK | OK | OK |
| Settings | OK | — | — | OK |
| Level select | — | — | OK | OK |
| Shop | — | — | OK | OK |
| Gameplay HUD | OK | OK | OK | **Prompt pill overlaps `CrouchButton`** |
| Win card | OK | OK | OK | OK |
| Lose card | OK | — | OK | OK |

- **Safe area:** `SafeAreaFitter` is present on the menu and HUD, but `Screen.safeArea` is full-screen in the Editor. **Not validated on a notched/cutout device.**
- **Touch targets:** reference sizes are `PrankButton` 186, `JumpButton` 150, `ThrowButton` 128, `CrouchButton` 122 units. At 1280×720 (scale ≈ 0.667) that is approximately **124 / 100 / 85 / 81 px**. `CrouchButton` is the smallest and should be checked on low-DPI hardware.
- **Text size:** level-card star rules use 16 reference units, approximately **11 px at 1280×720** and **14 px at 1440×1080**. This is below a comfortable mobile reading size for important rules.
- **Level intro:** the white title over the bright scene is low-contrast during the first seconds of a level.

### D. Performance captures

```text
Editor, Mobile quality, Level 1, 1280×720, 180 frames:
  Draw calls:        median 1,027  (981–1,093)
  Triangles:         ~331.5k
  SetPass calls:     median 115    (67–187)
  CPU total frame:   median 16.3 ms, p95 23.6 ms, max 69.8 ms
  GC per frame:      median 20.8 KB, p95 31.0 KB
  GameObjects:       1,599

Editor, PC quality, same scene:
  Draw calls:        median 1,619
  Triangles:         ~553k
  CPU total frame:   median 17.7 ms
```

The Android “Mobile” quality level is the relevant profile; the PC profile is shown only to demonstrate the difference.

### E. Repository facts inspected

- 79 runtime C# files under `Assets/_Project/Scripts`.
- 43 test files under `Assets/_Project/Tests`.
- 16 scenes (Boot, MainMenu, 12 levels, 2 sandbox scenes).
- 12 authored levels across 6 zones: Entrance, Petting Zoo, Cafe, Reptile House, Aquarium, Safari.
- 10 prank types, 6 skins, 6 permanent upgrades, daily challenge, mastery, Golden Bananas.
- Services: `IAdService`, `ISaveService`, `IPurchaseService`, `IAnalyticsService`. Ads, purchases, and analytics are stubs/debug implementations in this release.
- Manifest: `allowBackup="false"`, `usesCleartextTraffic="false"`, `INTERNET` explicitly removed, only `VIBRATE` requested.
- Docs: `FEATURES.md`, `PROGRESS.md`, `PLAY_STORE_CHECKLIST.md`, `PLAY_CONSOLE_ANSWERS.md`, `PRIVACY_POLICY.md`, `RELEASE_BUILD.md`.

### F. Competitor source

- Google Play listing: `https://play.google.com/store/apps/details?id=com.pvg.monkey.zoo.prankster.game` (accessed 4 December 2026).
- Data safety, rating, review count, install band, ads/IAP declarations, and description were read directly from the listing. The Play page does not list a download size; do not use third-party size claims without verification.

### G. What this audit did not do

- No code, scene, package, or store-asset changes **during the audit itself**. The 5 December brand transition in section 1a did update player-facing strings, docs, and store art afterwards.
- No Play Console upload.
- No physical-device performance, thermal, battery, or notch test.
- No ad, billing, analytics, or crash-reporting integration.
- No content, level, or balance changes.
- No claim about device FPS, crash-free rate, retention, or revenue — those require instrumentation and a live build.
