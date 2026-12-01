# Google Play upload checklist

Current build: **1.1.0 (version code 2)**, package
`com.zoochaos.monkeyprank`, target API **36**, minimum API **26**, ARM64,
IL2CPP, landscape, offline.

## 1. Build the signed AAB

- [ ] Open the project in Unity `6000.0.85f2` with Android Build Support.
- [ ] Run **Tools > Zoo Chaos > Build All** (refreshes assets, scenes, player
      settings, and launcher icons).
- [ ] Run **Tools > Zoo Chaos > Validate Release Build**; the Console should say
      validation passed.
- [ ] Confirm **Project Settings > Player > Publishing Settings** has the upload
      keystore, alias, and passwords for this Editor session.
- [ ] Run **Tools > Zoo Chaos > Build Android AAB** and confirm
      `Builds/Android/ZooChaos.aab` was produced.
- [ ] Verify the AAB reports version `1.1.0`, code `2`, target SDK `36`, and
      package `com.zoochaos.monkeyprank`:

```bash
~/Android/Sdk/build-tools/36.0.0/aapt2 dump badging Builds/Android/ZooChaos.aab
```

## 2. Store listing text

**App name (30 characters max)**

```text
Zoo Chaos: Monkey Prank 3D
```

**Short description (80 characters max)**

```text
Sneak, prank, and cause chaos across 12 wild zoo worlds. Offline fun!
```

**Full description (4000 characters max)**

```text
Zoo Chaos: Monkey Prank Game 3D is a light-hearted offline stealth comedy.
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
The release is fully offline. Progress is stored on your device, and the game
requests only the vibration permission for optional haptics.

Play at your own pace, find every Golden Banana, and earn three stars on all
twelve levels without getting caught.
```

## 3. Store graphics

- [ ] `StoreAssets/StoreIcon_512.png` — 512×512 Play listing icon.
- [ ] `StoreAssets/FeatureGraphic_1024x500.png` — 1024×500 feature graphic.
- [ ] Phone screenshots — at least 2, ideally 6–8. Capture the best worlds
      (Entrance Plaza, Carnival Gate, Rooftop Bistro, Coral Reef, Volcano
      Basin), the HUD, and the win screen.
- [ ] Optional tablet screenshots if you want tablet featuring.

The launcher icons in `Assets/_Project/StoreIcons/` are applied by
**Tools > Zoo Chaos > Apply Store Icons**; do not upload those small files as the
listing icon. Use the 512×512 store asset.

## 4. App content declarations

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

Complete the questionnaire honestly. The game contains cartoon mischief and
slapstick pranks, no blood, no realistic violence, no gambling, no user
interaction, no purchases, and no ads. A general “Everyone” / PEGI 3-style rating
is expected.

### Target audience

Choose **13+ / general audience** unless you intend to opt into Google Play’s
Families programme. The game is child-friendly, but selecting a child audience
adds Families policy obligations. Do not opt into “Designed for Families” unless
you have completed those requirements.

### Privacy policy

Host `docs/PRIVACY_POLICY.md` at a public URL, replace the bracketed support
email, and paste the URL into the Play Console. The policy must be live before
you submit the AAB.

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
