# One Line Draw - Complete Game Expansion

## Core Gameplay Rules
- Objective: connect all dots with one continuous line.
- Constraints: no lifting, no self-crossing, visit each required dot once.
- Dot types:
  - Regular: pass through once.
  - Start/End: must start or end here.
  - Junction: allowed entry/exit directions only.
  - Bonus: optional for extra points.
  - Locked: must be visited in sequence.

## Difficulty Progression
- World 1 (Tutorial Garden) 1-20: 3-5 dots, simple shapes.
- World 2 (Forest Path) 21-50: 6-8 dots, obstacles, fixed start/end.
- World 3 (Mountain Peak) 51-100: 9-12 dots, junctions, multiple solutions.
- World 4 (Ancient Ruins) 101-150: 12-15 dots, locked sequence, optional time.
- World 5 (Space Station) 151-200+: 15+ dots, moving dots, portals.

## Monetization (Ad placements)
- Every 3 levels completed: interstitial (5-30 sec).
- After using hint: rewarded ad for extra hints.
- Daily puzzle completion: interstitial.
- 3+ failures: offer rewarded ad for solution preview.

## Rewarded Ads
- 3 hints
- Skip level
- Unlock world early
- 2x coins for level
- Undo last 3 moves

## Stars & Scoring
- 1 star: complete.
- 2 stars: no hints.
- 3 stars: minimum moves.

## Unlockables
- Line colors: rainbow, neon, galaxy.
- Dot skins: gems, flowers, emojis.
- Backgrounds: beach, space, cyberpunk.
- Trail effects: sparkles, glow, particles.

## Achievements
- Perfect Start: 10 levels with 3 stars.
- No Hints Needed: 20 levels without hints.
- Speed Demon: 5 levels under 2 minutes.
- World Master: 3-star all levels in a world.

## Data Pipeline
- JSON per level stored in `Assets/Resources/Levels/`.
- Each level defines dots and optional solution path.
- Validator enforces constraints and assigns stars.

## SDK Integration Hooks
- Ads: `IAdService` interface (LevelPlay/AdMob ready).
- Analytics: `AnalyticsService` abstract class (Firebase/Unity Analytics ready).
