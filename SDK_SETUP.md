# SDK Wiring (AdMob + Firebase)

This project includes compile-time adapters for AdMob and Firebase.

## AdMob
- Script: `Assets/Scripts/Ads/AdMobAdService.cs`
- Define symbol: `ADMOB_ENABLED`
- Unity Package: Google Mobile Ads SDK

**Steps**
1. Import Google Mobile Ads Unity package.
2. Set scripting define `ADMOB_ENABLED` in Project Settings -> Player -> Scripting Define Symbols.
3. Add `AdMobAdService` to a GameObject and set ad unit IDs.
4. Assign that component to `AdPlacementPolicy.adService`.

## Firebase Analytics
- Script: `Assets/Scripts/Analytics/FirebaseAnalyticsService.cs`
- Define symbol: `FIREBASE_ENABLED`
- Unity Package: Firebase Analytics

**Steps**
1. Import Firebase SDK (Analytics).
2. Set scripting define `FIREBASE_ENABLED`.
3. Add `FirebaseAnalyticsService` to a GameObject and assign it as Analytics in `OneLineGameController`.

## Recommended Production Defaults
- Interstitial: every 3 level completes.
- Rewarded: for hints, skip, 2x coins, undo, solution preview.

These hooks are already wired via `AdPlacementPolicy`.
