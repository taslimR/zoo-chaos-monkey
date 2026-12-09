# Google Play Console declarations

Copy these answers into Play Console for **Monkey Prank in the Zoo**
(`com.zoochaos.monkeyprank`).

Everything here matches the **ad-enabled** release configuration: Google AdMob
rewarded and interstitial ads behind consent, no billing SDK, no account, and
local-only save data.

> **1.2.0 status — ads are disabled.** This build ships with empty ad unit IDs and
> resolves `StubAdService`, so no ad request is made and AdMob is never
> initialized. Two upload paths are possible:
>
> 1. **Recommended:** keep 1.2.0 off the production track until the ads/privacy
>    review is signed off, then upload the ad-enabled build with the answers below.
> 2. If 1.2.0 is uploaded as a no-ad build, answer **Ads = No** and **Data safety =
>    no data collected** *and* expect the bundled `AD_ID`/AdServices permissions to
>    trigger a policy question. Do not mix the no-ad answers with production ad
>    unit IDs.


## App content

| Play Console item | Answer |
| --- | --- |
| App access | **All functionality is available without special access.** No login, invitation, or location-gated content. |
| Ads | **Yes, the app contains ads.** Google AdMob serves an optional rewarded ad on the win card (`DOUBLE COINS`) and a capped interstitial between levels (every 3 completed levels, at least 180 seconds apart, never at launch or during gameplay). |
| In-app purchases | **No.** The release UI has no purchase offers, and no billing SDK is bundled. |
| Content rating | Complete the questionnaire with the answers below. |
| Target audience | **General audience (13+).** Select the 13+ age band. Do not select child age groups, and do not opt in to **Designed for Families**. Google Play’s Families policy does not apply. |
| News app | **No.** |
| Data safety | **Yes — data is processed by the Google Mobile Ads SDK.** Declare device or other IDs, app activity (ad interactions), diagnostics, and approximate location, shared with Google for advertising, analytics, and fraud prevention. No account data is collected by the game. See the section below. |
| Government app | **No.** |
| Financial features | **No.** |
| Health features | **No.** |
| Privacy policy | `https://taslimr.github.io/zoo-chaos-monkey/privacy-policy.html` |
| Support email | `rahamantaslimur0@gmail.com` |
| Category | **Games > Casual** (Action is also defensible; pick one and keep it consistent). |
| Tags | Stealth, comedy, offline, single player, casual. |

## Data safety

### Collection and sharing

| Question | Answer |
| --- | --- |
| Does your app collect or share any of the required user data types? | **Yes — through the Google Mobile Ads SDK.** |
| Data types collected | **Device or other IDs**, **App activity** (ad interactions), **Diagnostics**, and **Approximate location** (derived from IP). Declare only what the AdMob SDK configuration actually reports. |
| Data types shared | The same types are shared with **Google** for advertising, analytics, and fraud prevention. |
| Is all collected user data encrypted in transit? | **Yes.** The SDK uses HTTPS. |
| Do you provide a way for users to request data deletion? | Local progress is deleted by clearing app storage or uninstalling. Ad data is managed through Google’s privacy controls; the game holds no server-side profile. |
| Has the app been independently validated against a security standard? | **No.** |
| Families policy / Designed for Families | **Not applicable.** The app targets a general audience (13+) and is not designed for families, so do not opt in to Designed for Families. |

The game itself still stores no account, purchase, or analytics profile. The
Data safety declaration must match the AdMob SDK’s current disclosures before
submission.

### Why this is accurate

- `Assets/Plugins/Android/AndroidManifest.xml` keeps Android’s `INTERNET`
  permission so AdMob and the consent form can load.
- The game requests `VIBRATE` and `INTERNET`; it does not request location,
  camera, microphone, contacts, or storage.
- Coins, stars, settings, daily-challenge state, and tutorial progress are written
  to local storage only.
- Android cloud backup is disabled for the app.
- `IAdService` is implemented by `AdMobAdService` on device; the editor and tests
  keep `StubAdService`.
- UMP consent runs before the SDK initializes, and ads fail closed when consent
  is missing or the network is unavailable.

## Ad integration (implemented)

- **Rewarded ads** are optional, clearly labelled, and never required to finish a
  level. One placement exists on the win card (`DOUBLE COINS`). The reward is
  granted once per win, only after the SDK reports an earned reward. The player
  can close the ad after 5 seconds; closing early or a failed load pays nothing.
- **Interstitials** appear only when the player taps `NEXT LEVEL`, every third
  completed level, with a 180-second cooldown. They never appear at launch, on the
  win/lose card, or during gameplay, and are disabled by Remove Ads.
- **No banners**, and no second ad placement on a page that already shows a
  rewarded or interstitial offer.
- **General-audience configuration.** AdMob child-directed treatment stays off.
  The code requests `AgeRestrictedTreatment.Unspecified`, and the maximum ad
  content rating is **G** to match the Everyone / PEGI 3 listing. Set the AdMob
  console maximum ad content rating to **G** as well. UMP handles consent where
  required; there is no Designed for Families enrolment.
- **Ad unit IDs** are never committed. The tracked
  `Assets/_Project/Resources/ZooChaos/AdMobConfig.asset` keeps every ID empty;
  debug builds resolve Google’s test units automatically. For a production build,
  create the untracked `Assets/_Project/Resources/ZooChaos/AdMobConfigLocal.asset`
  from the same script and fill in the production IDs, then set the production
  Android app ID in **Google Mobile Ads > Settings** for that build only.
- **Device check:** install a development build on a physical device and verify
  the UMP form, a test rewarded ad, the 5-second close, and a test interstitial
  while offline/no-fill keeps gameplay uninterrupted.
- **Update all store surfaces together:** ads declaration, Data safety, content
  rating, privacy policy, and store copy.

## Content rating questionnaire

Use the **Game** category. Answer honestly; the IARC issues the final rating.

| Topic | Answer |
| --- | --- |
| Violence | **Yes — mild cartoon slapstick only.** Keepers chase and catch the monkey; pranks can make characters slip or get startled. There is no blood, no weapons, no injury detail, and no death. |
| Sexuality / nudity | **No.** |
| Profanity | **No.** |
| Controlled substances | **No.** |
| Gambling | **No.** Coins are earned in-game and are never wagered or bought. |
| User interaction / communication | **No.** Single-player only; no chat, comments, or user-generated content. |
| Shares location | **No.** |
| Purchases | **No.** |
| Ads | **Yes — optional rewarded ads and capped between-level interstitials.** Disclose that the app contains ads. |
| Unrestricted web access | **No.** There is no in-app browser or open web view; network access is limited to the ad and consent SDKs. |
| Personal information | **No.** |
| Horror / fear | **No.** |
| Crude humor | **No.** |

**Expected outcome:** ESRB **Everyone**, PEGI **3**, USK **0**, IARC **3+**.
If IARC returns a higher age band because it treats the chase/slapstick as
cartoon violence, accept the issued rating rather than changing answers to force a
lower one.

## Store listing

The full listing copy — name, short description, full description, and release
notes — is in [`PLAY_STORE_CHECKLIST.md`](PLAY_STORE_CHECKLIST.md). The copy is
final and matches the 30/80/4000-character limits.

## Graphics and screenshots

| Asset | File | Requirement |
| --- | --- | --- |
| App icon | `StoreAssets/StoreIcon_512.png` | 512×512, 32-bit PNG |
| Feature graphic | `StoreAssets/FeatureGraphic_1024x500.png` | 1024×500, PNG/JPEG |
| Phone screenshots | `StoreAssets/Screenshots/01_main_menu.png` … `08_reptile_swamp.png` | 8 images, 1920×1080, 16:9 |

Upload the screenshots in this order:

1. `01_main_menu.png` — title, daily challenge, and main menu
2. `02_entrance_plaza.png` — Entrance Plaza
3. `03_carnival_gate.png` — Carnival Gate
4. `04_goat_canyon.png` — Goat Canyon
5. `05_rooftop_bistro.png` — Rooftop Bistro
6. `06_coral_reef.png` — Coral Reef
7. `07_savannah.png` — Savannah
8. `08_reptile_swamp.png` — Reptile Swamp

All eight are landscape 1920×1080, inside Play’s 320–3840 px side limit and 16:9–9:16
aspect-ratio range. The seven gameplay shots show the final mission card, help
button, and icon-first action controls. The menu shot shows the `MASTERED X/12`
header line. The gameplay HUD also supports keeper awareness rings/edge arrows
and the late-run Golden Banana compass; those cues appear contextually and may
not be visible in every still. Tablet screenshots are optional and not prepared.

## App bundle

Upload `Builds/Android/ZooChaos.aab` (signed with the upload key) to **Internal
testing** first. The bundle reports version `1.2.0`, version code `3`, target SDK
`36`, minimum SDK `26`, and ARM64 IL2CPP libraries.
