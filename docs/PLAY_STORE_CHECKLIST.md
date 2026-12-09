# Google Play upload checklist

Current build: **1.2.0 (version code 3)**, package
`com.zoochaos.monkeyprank`, target API **36**, minimum API **26**, ARM64,
IL2CPP, landscape, offline gameplay with optional general-audience AdMob.

## 0. What is ready

- [x] Signed AAB: `Builds/Android/ZooChaos.aab` (upload key, `jar verified`).
- [x] Signed APK for device checks: `Builds/Android/ZooChaos.apk`.
- [x] Listing copy, 512×512 icon, 1024×500 feature graphic.
- [x] Eight 1920×1080 captioned screenshots in `StoreAssets/Screenshots/`.
- [x] `tools/compose_store_screenshots.py` for reproducible crops and caption bands.
- [x] Privacy policy in Markdown and as a hostable HTML page.
- [x] Data safety and content-rating answers in
      [`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md).
- [x] General-audience AdMob adapter behind `IAdService` (UMP consent, optional
      win-card reward, capped between-level interstitial, no banners).
- [ ] Point the release build at production AdMob IDs through the untracked
      local config.
- [ ] Verify test ads, the UMP form, and the offline/no-fill path on a physical
      device.
- [x] GitHub Pages is enabled for `main` / `docs`; the 1.2.0 privacy page
      deploys with the `main` merge.
- [ ] Upload the AAB, fill in the declarations, and run internal testing.

## 1. Build the signed AAB

- [ ] Open the project in Unity `6000.0.85f2` with Android Build Support.
- [ ] Run **Tools > Monkey Prank > Build All** (refreshes assets, scenes, player
      settings, and launcher icons).
- [ ] Run **Tools > Monkey Prank > Validate Release Build**; the Console should say
      validation passed.
- [ ] Confirm **Project Settings > Player > Publishing Settings** has the upload
      keystore, alias, and passwords for this Editor session.
- [ ] Run **Tools > Monkey Prank > Build Android AAB** and confirm
      `Builds/Android/ZooChaos.aab` was produced.
- [ ] Verify the AAB reports version `1.2.0`, code `3`, target SDK `36`, and
      package `com.zoochaos.monkeyprank`:

```bash
~/Android/Sdk/build-tools/36.0.0/aapt2 dump badging Builds/Android/ZooChaos.aab
```

## 2. Store listing text

**App name (30 characters max)**

```text
Monkey Prank in the Zoo
```

**Short description (80 characters max)**

```text
Sneak, prank, and cause chaos across 12 wild zoo worlds. Offline fun!
```

**Full description (4000 characters max)**

```text
Monkey Prank in the Zoo is a light-hearted offline stealth comedy.
You are a mischievous monkey loose in a zoo full of props, keepers, and
visitors. Sneak through each world, pull off ridiculous pranks, chain combos,
and fill the chaos meter before the keepers catch you.

TWELVE DISTINCT WORLDS
Every level is its own place: the entrance plaza, a carnival gate, a sunny
farmyard, goat canyon, a garden cafe, a rooftop bistro, a reptile swamp, a
serpent temple, a coral reef, sunken ruins, the savannah, and a volcano basin.
Each has its own palette, paths, landmark, centrepiece, lighting, and fog.

TEN PRANK TYPES
Swap signs, drop banana peels, tip food carts, plant fake snakes, splash
fountains, honk speakers, and more. Chain pranks for a combo multiplier and
watch the chaos meter climb.

SNEAK, CLIMB, HIDE
Keepers patrol with vision cones and hearing. Crouch, climb, swing, and hide
to break line of sight. Elite Head Keepers guard the zone finales with a
flashlight, a whistle, and a much longer memory.

DAILY CHALLENGE
A deterministic offline challenge every day, with modifiers such as a shorter
timer, extra keepers, double coins, or focus-pranks-only. Build a streak.

UPGRADES AND SKINS
Spend coins on permanent upgrades and unlock Classic, Banana, Party, Ninja,
Royal, and Robot monkey skins.

NO PURCHASES. NO ACCOUNT.
Optional rewarded ads and capped between-level ads are served by Google AdMob
under a general-audience consent flow.
Progress is stored on your device, and the game requests vibration and internet
permissions.

Play at your own pace, find every Golden Banana, and earn three stars on all
twelve levels without getting caught.
```

## 3. Store graphics

All store art is 24-bit PNG with no alpha and uses the Toy Diorama palette from
[`VISUAL_UPGRADE_PLAN.md`](VISUAL_UPGRADE_PLAN.md) section 3.

| Asset | Dimensions | Format | Notes |
| --- | --- | --- | --- |
| `StoreAssets/StoreIcon_512.png` | 512×512 | PNG, RGB | Chunky monkey face + banana, thick ink outline, warm background, no text. Checked at 48×48 and 192×192. |
| `StoreAssets/FeatureGraphic_1024x500.png` | 1024×500 | PNG, RGB | Painted loading-screen key art + wordmark. The centre play-button overlay area stays clear of text. |
| `StoreAssets/Screenshots/*.png` | 1920×1080 | PNG, RGB | Eight 16:9 gameplay frames with UI-kit caption plaques. |

### Screenshot captions

| # | File | Caption | Band |
| ---: | --- | --- | --- |
| 1 | `01_main_menu.png` | PRANK THE ZOO | top 15% |
| 2 | `02_entrance_plaza.png` | SNEAK PAST KEEPERS | bottom 15% |
| 3 | `03_carnival_gate.png` | DAILY CHALLENGES | bottom 15% |
| 4 | `04_goat_canyon.png` | UNLOCK SKINS | bottom 15% |
| 5 | `05_rooftop_bistro.png` | MASTER EVERY LEVEL | bottom 15% |
| 6 | `06_coral_reef.png` | MEET THE ANIMALS | bottom 15% |
| 7 | `07_savannah.png` | CHAOS COMBOS | bottom 15% |
| 8 | `08_reptile_swamp.png` | PLAY OFFLINE | bottom 15% |

Captions use Liberation Sans Bold (the UI kit font) and the UI kit colours:
ink `#2A241C`, banana `#FFC93C`, and cream `#FFF6E5`. Gameplay plaques sit in
the bottom 15% of the frame between the joystick and the action cluster; the
main-menu plaque sits in the top 15% between the logo card and the currency
pill. No plaque covers a HUD element.

`python3 tools/compose_store_screenshots.py --thumbs` crops or pads raw captures
to 1920×1080, draws the plaques, verifies the safe bands with Pillow, and writes
320×180 previews to `StoreAssets/Screenshots/thumbnails/` for legibility checks.

### Ad-supported listing note

The AdMob adapter is implemented on this branch. It stays dormant unless the
build resolves non-empty IDs:

- The tracked `Assets/_Project/Resources/ZooChaos/AdMobConfig.asset` keeps all
  app and unit IDs **empty**, so a release built from a clean checkout falls back
  to `StubAdService`, hides the reward button, and serves no ads.
- Debug/development builds resolve Google’s test units automatically. Test ads
  do not earn revenue and are safe to use for device checks.
- For a real ad release, create the untracked
  `Assets/_Project/Resources/ZooChaos/AdMobConfigLocal.asset` (same script, same
  folder), fill in the production IDs, and set the production Android app ID in
  **Google Mobile Ads > Settings** for that build only. Both files are ignored by
  `.gitignore`; never commit production IDs.
- Use the ads copy already in section 2 and the declarations in
  [`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md). Do not reuse ad-free copy
  for a build that serves ads, and do not mix ad-supported captures into an
  ad-free listing.
- If the 1.2.0 visual release ships **without** ads, keep the committed empty
  config and answer the ads question as **No ads**. If ads ship with 1.2.0 or a
  later 1.3.0, update the ads declaration, Data safety, content rating, privacy
  policy, and description in the same release.

### Ad policy checks

- [ ] AdMob app: **child-directed treatment off**, **age restriction
      unspecified**, and **maximum ad content rating G** to match the Everyone /
      PEGI 3 listing. Do not enrol in Designed for Families.
- [ ] UMP: publish the consent message in AdMob, test the form in a debug build,
      and confirm `CanRequestAds` gates `MobileAds.Initialize`.
- [ ] Rewarded: one `DOUBLE COINS` offer on the win card, closeable after 5
      seconds, no reward on early close, no fill, or Remove Ads.
- [ ] Interstitial: only after a completed level, every third level, 180-second
      minimum gap, never at launch or during gameplay, no banners.
- [ ] Offline/no fill: reward button hidden, level flow and win card still work.
- [ ] Store/console: ads answer, Data safety, content rating, privacy policy,
      and listing copy all match the build that is uploaded.
- [ ] Privacy URL: redeploy `docs/` and confirm the live page describes AdMob, UMP
      consent, and general-audience ads. The earlier published page still said
      "no ads", "no INTERNET", and "child-directed", so it must not be reused.

The launcher icons in `Assets/_Project/StoreIcons/` are applied by
**Tools > Monkey Prank > Apply Store Icons**; do not upload those small files as the
listing icon. Use the 512×512 store asset. Running
`python3 tools/generate_store_icons.py` without `--store-only` refreshes those
launcher icons with the same mascot artwork.

- [ ] Optional tablet screenshots if you want tablet featuring.

## 4. App content declarations

Use [`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md) for the exact Data
safety, content-rating, target-audience, ads, and app-access answers.

### Data safety

- **Does your app collect or share any of the required user data types?** Yes —
  through the Google Mobile Ads SDK.
- **Is all user data encrypted in transit?** Yes; the SDK uses HTTPS.
- **Do you provide a way for users to request data deletion?** Progress is local
  only; uninstalling the app deletes it. Ad data is managed through Google’s
  privacy controls.
- **Data collected:** device or other IDs, app activity (ad interactions),
  diagnostics, and approximate location derived from IP.
- **Data shared:** the same types, shared with Google for advertising, analytics,
  and fraud prevention.
- **Security practices:** no account; AdMob and UMP consent are the only
  third-party SDKs.

### Content rating

Complete the questionnaire honestly. The game contains mild cartoon slapstick
(chases, slips, and startles), no blood, no realistic violence, no weapons, no
gambling, no user interaction, no purchases, and optional ads. Disclose the
slapstick as mild cartoon violence and the ads as present and expect **Everyone /
PEGI 3**; accept whatever IARC issues.

### Target audience

The product decision is **general audience (13+)**. Select the 13+ age band, not
child age groups, and do not opt in to **Designed for Families**. Google Play’s
Families policy therefore does not apply.

Because the app shows ads, keep the ad plan appropriate for a general-audience
casual game: do not set child-directed ad treatment, leave age restriction
unspecified, set the maximum ad content rating to **G**, use the UMP consent flow
where required, and ship the ads declaration, Data safety, content rating,
privacy policy, and store copy updates together. See the ad integration section in
[`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md).

### Privacy policy

The policy is live-ready at
`https://taslimr.github.io/zoo-chaos-monkey/privacy-policy.html` once GitHub Pages
is enabled. To publish it:

1. Push this repo to GitHub (the HTML is under `docs/`).
2. Open **GitHub repo → Settings → Pages**.
3. Set **Source** to **Deploy from a branch**, branch **main**, folder **/docs**.
4. Save and wait for the Pages deployment notice.
5. Open the URL above, confirm it loads over HTTPS, then paste it into Play
   Console.

Support contact: `rahamantaslimur0@gmail.com`. Update it in
`docs/PRIVACY_POLICY.md`, `docs/privacy-policy.html`, and
`docs/PLAY_CONSOLE_ANSWERS.md` if it changes.

## 5. Release track

- [ ] Create the app in Play Console with package `com.zoochaos.monkeyprank`.
- [ ] Upload the signed AAB to **Internal testing** first.
- [ ] Add testers and install from the Play link on a physical device.
- [ ] Verify: landscape lock, touch movement, one prank, pause/resume, settings,
      audio, haptics, daily challenge, and a full level win.
- [ ] Check `adb logcat -s Unity` for `ZooChaos:` errors or missing shaders.
- [ ] Promote to Closed/Open testing, then Production when the internal build is
      clean.

## 6. Release notes (1.2.0)

```text
• Twelve distinct worlds, one per level — new palettes, paths, landmarks, and lighting
• Daily challenge with modifiers, streaks, and best-score tracking
• Elite Head Keeper guards the Cafe and Safari finales
• Petting Zoo goat thief can steal coins unless you hide
• Golden Bananas, permanent upgrades, and six monkey skins
• New accessibility settings: larger text and color-blind-safe cues
• Optional one-time store review prompt after you clear level 3 with 3 stars
• No purchases, no account
```

## 7. 1.2.0 acceptance evidence

- [x] Signed AAB and APK built from HEAD on 9 December 2026; sizes and SHA-256
      hashes recorded in `docs/RELEASE_BUILD.md`.
- [x] `aapt2` confirms `1.2.0` / code `3`, package unchanged, no `ZOO CHAOS`
      string in either artifact.
- [x] EditMode **288/288** and PlayMode **42/42** green.
- [x] Emulator functional pass (menu, settings, large text, color-blind toggle,
      tutorial, level 1, pause, catch/lose, return to menu) documented in
      `docs/DEVICE_SMOKE_REPORT.md`.
- [ ] Three physical devices (low / mid / high) — **BLOCKED**: no hardware
      attached. The emulator run is *not* a substitute for thermal, battery,
      notch, or real-GPU checks.
- [ ] Live privacy URL over HTTPS on `main` — pending push (local page updated).
- [ ] Play Console staged rollout — **BLOCKED**: no Console access.
- [ ] Release-owner sign-off — **PENDING**.
