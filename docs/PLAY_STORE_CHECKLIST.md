# Google Play upload checklist

Current build: **1.1.0 (version code 2)**, package
`com.zoochaos.monkeyprank`, target API **36**, minimum API **26**, ARM64,
IL2CPP, landscape, offline.

## 0. What is ready

- [x] Signed AAB: `Builds/Android/ZooChaos.aab` (upload key, `jar verified`).
- [x] Signed APK for device checks: `Builds/Android/ZooChaos.apk`.
- [x] Listing copy, 512×512 icon, 1024×500 feature graphic.
- [x] Eight phone screenshots in `StoreAssets/Screenshots/`.
- [x] Privacy policy in Markdown and as a hostable HTML page.
- [x] Data safety and content-rating answers in
      [`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md).
- [ ] Enable GitHub Pages for `main` / `docs` (one-time repo setting).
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
- [ ] Verify the AAB reports version `1.1.0`, code `2`, target SDK `36`, and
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

NO ADS. NO PURCHASES. NO ACCOUNT.
This copy is accurate for the 1.1.0 release only. Replace it in the same release
that adds ads; the planned model is rewarded ads plus capped interstitials under
the child-directed Families rules.
The release is fully offline. Progress is stored on your device, and the game
requests only the vibration permission for optional haptics.

Play at your own pace, find every Golden Banana, and earn three stars on all
twelve levels without getting caught.
```

## 3. Store graphics

- [x] `StoreAssets/StoreIcon_512.png` — 512×512 Play listing icon.
- [x] `StoreAssets/FeatureGraphic_1024x500.png` — 1024×500 feature graphic.
- [x] Phone screenshots — eight landscape 1280×720 captures in
      `StoreAssets/Screenshots/` (menu, Entrance Plaza, Carnival Gate, Goat
      Canyon, Rooftop Bistro, Coral Reef, Savannah, Reptile Swamp).
- [ ] Optional tablet screenshots if you want tablet featuring.

The launcher icons in `Assets/_Project/StoreIcons/` are applied by
**Tools > Monkey Prank > Apply Store Icons**; do not upload those small files as the
listing icon. Use the 512×512 store asset.

## 4. App content declarations

Use [`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md) for the exact Data
safety, content-rating, target-audience, ads, and app-access answers.

### Data safety

- **Does your app collect or share any of the required user data types?** No.
- **Is all user data encrypted in transit?** Not applicable — no data leaves the
  device.
- **Do you provide a way for users to request data deletion?** Progress is local
  only; uninstalling the app deletes it.
- **Data collected:** none.
- **Data shared:** none.
- **Security practices:** no account, no network permission, no third-party
  SDKs.

### Content rating

Complete the questionnaire honestly. The game contains mild cartoon slapstick
(chases, slips, and startles), no blood, no realistic violence, no weapons, no
gambling, no user interaction, no purchases, and no ads. Disclose the slapstick
as mild cartoon violence and expect **Everyone / PEGI 3**; accept whatever IARC
issues.

### Target audience

The product decision is **child-directed**. Select child age groups only
(proposed: **Ages 6–8** and **Ages 9–12**; confirm the final bands) and comply
with Google Play’s Families policy. Do not select 13+ or a mixed audience.

Because the app will show ads in a later release, it must use only Google Play
Families self-certified ad SDK versions, serve non-personalized family-safe ads
only, and avoid transmitting the Android advertising ID. See the planned
monetization section in [`PLAY_CONSOLE_ANSWERS.md`](PLAY_CONSOLE_ANSWERS.md).
Decide separately whether to opt in to **Designed for Families** for discovery;
complete its obligations before opting in.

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

## 6. Release notes (1.1.0)

```text
• Twelve distinct worlds, one per level — new palettes, paths, landmarks, and lighting
• Daily challenge with modifiers, streaks, and best-score tracking
• Elite Head Keeper guards the Cafe and Safari finales
• Petting Zoo goat thief can steal coins unless you hide
• Golden Bananas, permanent upgrades, and six monkey skins
• Offline release: no ads, no purchases, no account
```
