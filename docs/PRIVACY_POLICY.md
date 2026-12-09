# Privacy Policy — Monkey Prank in the Zoo

**Effective date:** 9 December 2026

Monkey Prank in the Zoo (`com.zoochaos.monkeyprank`) is a single-player game
published by Monkey Prank Studio.

A hosted copy of this policy is published at
<https://taslimr.github.io/zoo-chaos-monkey/privacy-policy.html>. That is the URL
to enter in Google Play Console. Deploy the updated `docs/` folder before
submitting; the live page must match this version.

## What the game collects

The game does not require an account, login, cloud save, or purchase. Your
progress and settings stay on your device.

Version 1.2.0 ships with ad delivery disabled: no ad unit IDs are configured and
the app does not initialize AdMob, so it makes no ad request. The release still
bundles **Google AdMob** and the **Google User Messaging Platform (UMP)** for a
future ad-enabled update. When that update enables ads and an ad is requested,
Google may collect device identifiers (including the advertising ID where
permitted), approximate location derived from the IP address, ad interactions,
and diagnostics as described in
[Google's privacy policy](https://policies.google.com/privacy). Where consent is
required, the game asks through the UMP form first; declining consent keeps ads
from loading.

Ads are always optional. No level, objective, skin, or upgrade requires watching
an ad. The only rewarded offer is the win-card `DOUBLE COINS` button, and the
between-level interstitial is capped to once every three completed levels with a
180-second minimum gap.

## Data stored on your device

The game stores the following locally on your device so it can remember your
progress:

- coins, XP, unlocked levels, stars, best scores, and Golden Bananas
- permanent upgrade tiers, selected skin, and owned skins
- sound, music, vibration, touch-layout, sensitivity, quality, and reduced-motion
  settings
- daily challenge streak/best and tutorial completion
- the legacy ad-removal flag, retained only so older save files load correctly

This information never leaves the device. Uninstalling the game deletes it. The
Android manifest disables cloud backup for the app.

## Permissions

The game requests `android.permission.VIBRATE` for optional haptic feedback and
`android.permission.INTERNET` because the bundled ad and consent SDKs declare it,
even though version 1.2.0 leaves ad delivery disabled. It does not request
location, camera, microphone, contacts, storage, or phone-state access, and it
does not read the advertising ID itself.

## Children

The game is a cartoon comedy with slapstick pranks intended for a **general
audience (13+)**. It is not directed to children, does not select child age
groups in Google Play, and is not part of Designed for Families. Ad requests are
not tagged as child-directed and do not use family content ratings.

## Your choices

Where your region requires a consent choice, the UMP form appears before any ad
loads. If the app exposes a privacy-options entry point, you can reopen it to
change or withdraw consent; withdrawing consent stops ad loading. You can erase
all local progress by clearing the app's storage in Android settings or by
uninstalling the game.

## Third-party services

The release bundles Google AdMob and the Google User Messaging Platform for
optional rewarded ads, capped between-level interstitials, and consent. Their
handling of data is governed by
[Google's privacy policy](https://policies.google.com/privacy). No billing,
analytics, crash-reporting, or social SDKs are bundled.

## Changes

If a future version adds another network service (for example purchases or
cloud saves), this policy will be updated before that version is published, and
the Data safety form will be revised.

## Contact

Questions about this policy or the game:

**Email:** `rahamantaslimur0@gmail.com`

The hosted HTML copy at
<https://taslimr.github.io/zoo-chaos-monkey/privacy-policy.html> is the canonical
public version. Keep the email monitored and update both copies together if the
policy changes.
