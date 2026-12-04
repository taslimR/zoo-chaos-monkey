# Google Play Console declarations

Copy these answers into Play Console for **Monkey Prank in the Zoo**
(`com.zoochaos.monkeyprank`, version `1.1.0`, version code `2`).

Everything here matches the release build: no `INTERNET` permission, no ad or
billing SDK, no account, and local-only save data.

## App content

| Play Console item | Answer |
| --- | --- |
| App access | **All functionality is available without special access.** No login, invitation, or location-gated content. |
| Ads | **No, the app does not contain ads.** The release UI has no ad offers, and no ad SDK is bundled. |
| In-app purchases | **No.** The release UI has no purchase offers, and no billing SDK is bundled. |
| Content rating | Complete the questionnaire with the answers below. |
| Target audience | **Child-directed.** Select child age groups only (proposed: **Ages 6–8** and **Ages 9–12**; confirm the final bands). Do not select 13+ or a mixed audience. Comply with Google Play’s Families policy. Decide separately whether to opt in to **Designed for Families** for discovery. |
| News app | **No.** |
| Data safety | **No data collected and no data shared.** See the section below. |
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
| Does your app collect or share any of the required user data types? | **No.** |
| Data types collected | **None.** |
| Data types shared | **None.** |
| Is all collected user data encrypted in transit? | Not applicable — no data leaves the device. |
| Do you provide a way for users to request data deletion? | Not applicable — no server-side data exists. Local progress is deleted by clearing app storage or uninstalling. |
| Has the app been independently validated against a security standard? | **No.** |
| Families policy / Designed for Families | **Child-directed, so Families policy applies.** This release collects no data and has no ads or IAP, so it meets the current data requirements. Designed for Families opt-in is a separate discovery decision; complete its obligations before opting in. |

The Data safety summary should read **“No data collected”** and **“No data
shared.”**

### Why this is accurate

- `Assets/Plugins/Android/AndroidManifest.xml` explicitly removes Android’s
  default `INTERNET` permission.
- The only requested permission is `android.permission.VIBRATE`.
- Coins, stars, settings, daily-challenge state, and tutorial progress are written
  to local storage only.
- Android cloud backup is disabled for the app.
- No advertising, analytics, crash-reporting, billing, social, or account SDK is
  bundled.
- `IAdService` and `IPurchaseService` are code stubs; no provider is configured
  and no UI exposes them in this release.

## Planned monetization (next release, not in 1.1.0)

The product decision is **rewarded ads + capped interstitials** for a
**child-directed** audience. That combination is allowed only under the Families
ads rules, so the ad release must ship all of the following together:

- **Rewarded ads** are optional, clearly labelled, and never required to finish a
  level. Offer one reward placement on the win card only (for example, bonus
  coins). The ad must be closeable after 5 seconds, even if that forfeits the
  reward.
- **Interstitials** are capped and appear only **between levels**, never at app
  launch, never on the win/lose card, and never more than once per page. Use a
  conservative cap (for example, one per 3 completed levels and not more than one
  every 2 minutes) and suppress them for the first session.
- **No banners** in gameplay, and no second ad placement on any page that already
  shows a rewarded or interstitial offer.
- **Non-personalized, family-safe ads only.** Set AdMob age treatment to
  **CHILD** and maximum ad content rating to **G** on every request. Do not
  transmit the Android advertising ID or other persistent identifiers; remove
  the `AD_ID` permission from the merged manifest.
- **Use only Google Play Families self-certified ad SDK versions.** AdMob is
  self-certified; any mediation source must also be certified.
- **No remove-ads IAP in the child-directed launch.** A paid remove-ads product
  aimed at children needs legal and parental-consent review; defer it unless that
  review is complete.
- **Update all store surfaces in the same release:** ads declaration, Data safety,
  content rating, privacy policy, store copy, and the in-app privacy/support
  entry. The current “NO ADS” copy is accurate for 1.1.0 only.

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
| Ads | **No.** |
| Unrestricted web access | **No.** The app has no network permission and no in-app browser. |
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
| Phone screenshots | `StoreAssets/Screenshots/01_main_menu.png` … `08_reptile_swamp.png` | 8 images, 1280×720, 16:9 |

Upload the screenshots in this order:

1. `01_main_menu.png` — title, daily challenge, and main menu
2. `02_entrance_plaza.png` — Entrance Plaza
3. `03_carnival_gate.png` — Carnival Gate
4. `04_goat_canyon.png` — Goat Canyon
5. `05_rooftop_bistro.png` — Rooftop Bistro
6. `06_coral_reef.png` — Coral Reef
7. `07_savannah.png` — Savannah
8. `08_reptile_swamp.png` — Reptile Swamp

All eight are landscape 1280×720, inside Play’s 320–3840 px side limit and 16:9–9:16
aspect-ratio range. The seven gameplay shots show the final mission card, help
button, and icon-first action controls. The menu shot shows the `MASTERED X/12`
header line. The gameplay HUD also supports keeper awareness rings/edge arrows
and the late-run Golden Banana compass; those cues appear contextually and may
not be visible in every still. Tablet screenshots are optional and not prepared.

## App bundle

Upload `Builds/Android/ZooChaos.aab` (signed with the upload key) to **Internal
testing** first. The bundle reports version `1.1.0`, version code `2`, target SDK
`36`, minimum SDK `26`, and ARM64 IL2CPP libraries.
