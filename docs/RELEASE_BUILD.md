# Monkey Prank in the Zoo — Release Build Guide (Android)

Target: Unity 6 LTS `6000.0.85f2`, URP, Android 8.0+ (minimum API 26, target API
36), ARM64, IL2CPP, landscape. Package: `com.zoochaos.monkeyprank`.
Current store build: **1.2.0 (version code 3)**.

## Why the previous release showed a blank brown screen

The game creates every material at runtime, so no serialized material in the build
referenced `Universal Render Pipeline/Lit` or `Universal Render Pipeline/Unlit`.
Unity stripped both shaders from the player. In the Editor `Shader.Find` still
worked, but on device it returned `null`, `new Material(null)` failed, and the menu
stopped building before it created any UI — leaving the default camera clear colour
(the brown frame).

The fix:

- `Resources/ZooChaos/ShaderReferences.asset` keeps serialized references to the
  four shaders the game needs.
- `Resources/ZooChaos/ShaderTemplates/*.mat` are template materials. Materials in
  Resources guarantee the shaders **and the variants the game actually uses**
  survive stripping, without putting the shaders in Always Included Shaders (which
  would compile the whole variant space and make builds dramatically slower).
- `MaterialLibrary` clones the templates, falls back to `Shader.Find`, then to the
  always-present internal error shader. It logs an error instead of throwing.
- `MenuController` catches construction errors and shows a readable fallback screen
  instead of a blank camera.
- `ReleaseBuildGuard` validates every Android build (menu items and Build Profiles)
  and stops it with a clear message if scenes, shaders, templates, signing, or
  architecture settings are wrong.

## One-time setup

1. Install Unity `6000.0.85f2` with **Android Build Support** (SDK, NDK, OpenJDK).
2. Open the project and run **Tools > Monkey Prank > Build All**. This regenerates
   input actions, data assets, shader references/templates, scenes, player settings,
   launcher icons, and the build scene list.
3. Run **Tools > Monkey Prank > Validate Release Build** and fix anything it reports.
4. Confirm the launcher art in `Assets/_Project/StoreIcons/` and the
   Play listing art in `StoreAssets/` are the versions you want to ship.

## Signing

Open **Project Settings > Player > Publishing Settings**:

- **Custom Keystore**: enabled.
- **Keystore**: `/home/hridoy/user.keystore` (back this file up; losing it blocks
  updates to an already-published app).
- **Project Key Alias**: `taslim`.
- Enter the keystore and alias passwords. Unity does not keep them across Editor
  restarts, so the first build in a new session asks for them again.

For a command-line build you can pass the passwords without committing them to
the repository. The CI entry points read `ZOOCHAOS_KEYSTORE_PASSWORD`, apply it to
the keystore and alias, and then build:

```bash
export ZOOCHAOS_KEYSTORE_PASSWORD='<keystore-password>'
unity command script run ZooChaos.EditorTools.BuildTools.CiBuildAndroidAppBundle
# or, from a batch-mode Editor:
unity projects open --batchmode --args \
  "-executeMethod ZooChaos.EditorTools.BuildTools.CiBuildAndroidAppBundle"
```

`CiBuildAndroidApk` builds the release APK and `CiBuildQaApk` builds a
debuggable QA APK signed with the same key. The QA APK is for device save setup
only and must never be uploaded.

## Versioning

`Assets/_Project/Scripts/Core/ReleaseInfo.cs` is the single source of truth:

- `ReleaseInfo.Version` (currently `1.2.0`) is the user-visible version.
- `ReleaseInfo.AndroidVersionCode` (currently `3`) **must increase** for every
  uploaded AAB. The first store build used code 1 and the visual release used
  code 2, so this upload cannot reuse either.
- `ReleaseInfo.AndroidTargetSdk` (currently `36`) must stay at or above the
  current Google Play requirement. In 2026 that is Android 16 / API 36.
- `ReleaseInfo.AndroidPackageName` is `com.zoochaos.monkeyprank`.

Bump `Version` and `AndroidVersionCode` together, then run
**Tools > Monkey Prank > Build All** so `PlayerSettings`, `GameConfig`, and the menu
version label all follow. The release guard fails the build if the project
settings drift from `ReleaseInfo`.

## Build

Use the menu items:

| Command | Output | Use |
| --- | --- | --- |
| **Tools > Monkey Prank > Build Android APK** | `Builds/Android/ZooChaos.apk` | Device testing |
| **Tools > Monkey Prank > Build Android AAB** | `Builds/Android/ZooChaos.aab` | Google Play upload |

Both run the release validation first. The APK is a non-development release build;
the AAB is the store artifact. The AAB is signed with the keystore above.

### 1.2.0 artifacts (built 9 December 2026)

| Artifact | Size | SHA-256 |
| --- | --- | --- |
| `Builds/Android/ZooChaos.aab` | 43,842,159 bytes (41.8 MB) | `1b86dc188e35609ed97b583072a320cd825a7b8ccb4116e42c2110b904c291a2` |
| `Builds/Android/ZooChaos.apk` | 41,219,823 bytes (39.3 MB) | `7769f69de717cae59c2590c575d6be4cac12df5899caeb91ec7bca24059e031a` |

Both resolve `package = com.zoochaos.monkeyprank`, `versionName = 1.2.0`,
`versionCode = 3`, `targetSdk = 36`, `minSdk = 26`, `arm64-v8a`. The APK
certificate is `CN=taslim, O=Zoo Chaos Studio` (SHA-256
`58b8206c86e7e70227ef5b27ad440cb481702a2c95de77e29265c6614fc7558e`), matching the
upload key. `jarsigner -verify` reports `jar verified` for the AAB; the APK was
verified with `apksigner`. No `ZOO CHAOS` string remains in either artifact.

Validation now checks the version name/code, explicit target API, product name,
package, ARM64/IL2CPP, keystore/alias, scenes, shaders, and every legacy/round/
adaptive launcher icon slot. `ReleaseBuildGuard` runs the same check for Build
Profile builds.

For a quick local test when you do not want to enter the keystore password, an
Editor script can set `BuildTools.AllowUnsignedTestBuilds = true` and
`PlayerSettings.Android.useCustomKeystore = false` for that session. That produces a
debug-signed APK which is fine for device smoke tests but **must never be uploaded**.
Restore `useCustomKeystore = true` afterwards.

If you build from the **Build Profiles** window instead, the same guard runs. Keep
the profile's scene override in sync with the 14 scenes (Boot, MainMenu, 12 levels).

## Verify on a device

```bash
adb install -r Builds/Android/ZooChaos.apk
adb shell am start -n com.zoochaos.monkeyprank/com.unity3d.player.appui.AppUIGameActivity
adb logcat -s Unity | grep -i "ZooChaos\|Exception\|Shader"
```

A healthy launch shows the menu diorama and UI, and no `ZooChaos:` error lines.
If you see `one or more art shaders are missing`, the build was made without the
Resources shader assets — run **Build All** and rebuild.

Also check: landscape orientation, touch movement, one prank in level 1, pause,
settings toggles, and audio. Capture a logcat while playing to catch device-only
exceptions.

## Google Play checklist

See `docs/PLAY_STORE_CHECKLIST.md` for the copy-and-paste listing text and the
Data safety answers. The short version:

- AAB signed with the upload key; keep the keystore and passwords in a safe place.
- Package `com.zoochaos.monkeyprank`, version **1.2.0 (code 3)** or newer.
- Target API 36, minimum API 26, ARM64 only.
- Launcher icons are applied; `StoreAssets/StoreIcon_512.png` and
  `StoreAssets/FeatureGraphic_1024x500.png` are ready for the listing. Add phone
  screenshots before publishing.
- Content rating questionnaire and Data safety form. Because 1.2.0 bundles
  AdMob/AdServices and requests `INTERNET`, `ACCESS_NETWORK_STATE`, and `AD_ID`,
  the old "no data collected, no ads" answers no longer apply. Complete the ads
  and device-identifier answers before enabling any ad unit ID.
- Privacy policy URL (host `docs/PRIVACY_POLICY.md`). The game saves progress
  locally, uses no account and no IAP; the network permission exists only for the
  general-audience AdMob/UMP SDKs, which stay disabled in this release.
- AdMob production IDs come from the untracked
  `Assets/_Project/Resources/ZooChaos/AdMobConfigLocal.asset` and a locally set
  production app ID; the committed `AdMobConfig.asset` and settings asset keep
  test/empty values. Never commit production IDs.
- Test on an internal testing track before a production rollout.
- Follow `docs/STAGED_ROLLOUT_1.2.0.md` for the 5% → 20% → 100% rollout and the
  monitoring gates.

## Troubleshooting

| Symptom | Cause | Fix |
| --- | --- | --- |
| Brown/blank screen on device | URP shaders or templates absent from the build | Run **Build All**, then rebuild; confirm validation passes |
| Pink props | Shader variants stripped | Regenerate templates with **Build All**; do not delete `Resources/ZooChaos/ShaderTemplates` |
| Build stops with "release validation failed" | Missing scene, shader asset, keystore, ARM64/IL2CPP, version, target API, product name, or icon | Read the list in the Console and fix each item |
| Validation says launcher icons are incomplete | The generated PNGs were deleted or never imported | Run **Tools > Monkey Prank > Apply Store Icons**, then validate again |
| Validation says target API/version is stale | `ReleaseInfo` and `ProjectSettings` drifted apart | Run **Tools > Monkey Prank > Build All**, then rebuild |
| Play rejects the upload because the version code was already used | `AndroidVersionCode` was not increased | Raise `ReleaseInfo.AndroidVersionCode` (and usually `Version`) and rebuild |
| "Unable to sign the application" | Keystore/alias passwords not entered in this Editor session | Enter them in Publishing Settings and rebuild |
| Menu shows "The menu could not be built" | A construction exception was caught | Check the preceding `Exception` in logcat; report it with the device model |
