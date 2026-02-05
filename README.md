# One Line Draw - Complete Game Expansion (Android)

This repo contains a Unity (C#) game system for a full-featured One Line Draw puzzle game:
- Core puzzle validation
- Level data pipeline (JSON in Resources)
- Progression, stars, hints, cosmetics, and economy
- Ads and analytics abstraction (SDK-ready)

## Tech Stack (selected automatically)
- **Unity 2022 LTS** (Android)
- C# gameplay systems
- JSON level data in `Assets/Resources/Levels/`

## Project Structure
- `Assets/Scripts/Core/` core gameplay rules + validator
- `Assets/Scripts/Levels/` level data loader
- `Assets/Scripts/Progression/` stars/world unlocks
- `Assets/Scripts/Economy/` coins, hints, rewards
- `Assets/Scripts/Ads/` ad placements + stub service
- `Assets/Scripts/Analytics/` event hooks + stub service
- `Assets/Scripts/UI/` UI controllers
- `Assets/Resources/Levels/` sample level JSON files
- `Assets/Resources/Config/` game config

## Next Steps in Unity
1. Create a new Unity 2022 LTS project and copy `Assets/` into it.
2. Create a scene with a `GameController` (or any GameObject) and attach:
   - `LevelDatabase`
   - `ProgressionService`
   - `CurrencyService`
   - `HintService`
   - `AdPlacementPolicy`
   - `AnalyticsServiceStub`
   - `OneLineGameController`
3. Run and test using the sample levels.

## Ads/Analytics SDKs
Abstractions are provided to plug in:
- Ads: Unity LevelPlay or AdMob
- Analytics: Firebase or Unity Analytics

No SDKs are bundled; add them via Unity Package Manager as needed.
