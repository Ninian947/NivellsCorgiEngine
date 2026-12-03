# Built-in AI actions and decisions (Corgi Engine 10.1)

Classes are in `MoreMountains.CorgiEngine`, in `Assets/CorgiEngine/Common/Scripts/Agents/AI/Advanced/`. Add actions from **Add Component > Corgi Engine > Character > AI > Actions** and decisions from **… > AI > Decisions**. Read this list to pick existing building blocks before writing custom ones. Defaults are shown in parentheses.

## Actions

| Action | What it does | Key fields / requirements |
|---|---|---|
| `AIActionPatrol` | Walks, turning at walls and optionally at holes | `ChangeDirectionOnWall` (true), `AvoidFalling` (false), `HoleDetectionOffset`, `ObstaclesLayermask`; needs `CharacterHorizontalMovement` |
| `AIActionPatrolAndJump` | Patrols and jumps each time it lands | Needs `CharacterJump` |
| `AIActionPatrolWithinBounds` | Patrols between left/right limits | `BoundsMethod` (`BasedOnOriginPosition`), `BoundsExtentsLeft`, `BoundsExtentsRight` |
| `AIActionMoveTowardsTarget` | Walks toward the brain's `Target` | `MinimumDistance` (1) |
| `AIActionMoveAwayFromTarget` | Walks away from the `Target` | |
| `AIActionFaceTarget` | Turns to face the `Target` | `OnlyRunOnce` (false) |
| `AIActionShoot` | Uses the equipped weapon (melee too); `Auto` weapons fire until the state exits | `FaceTarget` (true), `AimAtTarget` (false; needs a `WeaponAim` in `Script` mode), `TargetOffset`, `TargetHandleWeapon` |
| `AIActionReload` | Requests a reload | `OnlyReloadOnceInThisState` (true) |
| `AIActionChangeWeapon` | Equips another weapon | `NewWeapon` (prefab) |
| `AIActionJump` | Performs a number of jumps on entering the state | `NumberOfJumps` (1); needs `CharacterJump` |
| `AIActionDash` | Performs one dash | `DashTowardsTarget` (false); needs `CharacterDash` |
| `AIActionRunStart` / `AIActionRunStop` | Starts / stops running | Needs `CharacterRun` |
| `AIActionCrouchStart` / `AIActionCrouchStop` | Starts / stops crouching | Needs `CharacterCrouch` |
| `AIActionClimbLadder` | Climbs ladders | `Mode` (`ClimbAny`), `CooldownBetweenClimbsDuration` (1); needs `CharacterLadder` |
| `AIActionTakeStairsTowardsTarget` | Takes stairs toward the target | Needs `CharacterStairs`; see `MinimalStairs` |
| `AIActionFlyPatrol` | Flying patrol | `ChangeDirectionOnObstacle` (true); needs `CharacterFly` |
| `AIActionFlyTowardsTarget` | Flies toward the target | `MinimumDistance` (1); needs `CharacterFly` |
| `AIActionSetPlayerAsTarget` | Sets the `LevelManager` player as `Target` | `OnlyRunOnce` (true) |
| `AIActionSetTransformAsTarget` | Sets a given transform as `Target` | `TargetTransform`, `OnlyRunOnce` (true) |
| `AIActionSetLastKnownPositionAsTarget` | Targets the last known position of the target | |
| `AIActionResetTarget` | Clears `Target` | |
| `AIActionSwapBrain` | Replaces the character's brain (boss phases) | `NewAIBrain`, `KeepTarget` (false) |
| `AIActionSelfDestruct` | Kills the character | `OnlyRunOnce` (true) |
| `AIActionMMFeedbacks` | Plays feedbacks | `TargetFeedbacks`, `OnlyPlayWhenEnteringState` (true) |
| `AIActionUnityEvents` | Invokes a UnityEvent | `TargetEvent`, `OnlyPlayWhenEnteringState` (true) |
| `AIActionDoNothing` | Idles | |

## Decisions

| Decision | Returns true when | Key fields |
|---|---|---|
| `AIDecisionDetectTargetRadius` | An object on `TargetLayer` is within `Radius`; sets `Target` | `Radius` (3), `DetectionOriginOffset`, `TargetLayer` (Player) |
| `AIDecisionDetectTargetLine` | An object on `TargetLayer` is in the line of sight; sets `Target` | `DetectMethod` (`Ray`), `DetectionDirection` (`Front`), `DetectionDistance` (10), `RayWidth` (1), `TargetLayer` (Player) |
| `AIDecisionDistanceToTarget` | Distance to `Target` compares to `Distance` | `ComparisonMode` (`GreatherThan`, spelled as in code), `Distance` |
| `AIDecisionLineOfSightToTarget` | Nothing on `ObstacleLayerMask` blocks the line to `Target` | `ObstacleLayerMask` (obstacles), `LineOfSightOffset` |
| `AIDecisionTimeInState` | Time in the current state exceeds a random value between min and max | `AfterTimeMin` (2), `AfterTimeMax` (2) |
| `AIDecisionTimeSinceStart` | Time since level start exceeds `AfterTime` | `AfterTime` |
| `AIDecisionHit` | The character was hit `NumberOfHits` times | `NumberOfHits` (1) |
| `AIDecisionHealth` | Health compares to `HealthValue` | `TrueIfHealthIs`, `HealthValue`, `OnlyOnce` (true) |
| `AIDecisionGrounded` | The character is grounded | `GroundedBufferDelay` (0.2) |
| `AIDecisionRandom` | A roll out of `TotalChance` is within `Odds` | `TotalChance` (10), `Odds` (4) |
| `AIDecisionNextFrame` | On the frame after entering the state | |
| `AIDecisionReloadNeeded` | The weapon needs a reload | |
| `AIDecisionTargetIsAlive` | The target is alive | |
| `AIDecisionTargetIsNull` | The target is null | |
| `AIDecisionTargetFacingAI` | The target faces this character (ghost-style behaviour) | |

## Example characters

`Assets/CorgiEngine/Demos/Retro/Prefabs/Enemies/` holds working brains: `RetroSwordsman` (patrol + attack in range), `RetroBlobWithAGun`, `RetroBlobPatrolAndJump`, `RetroBlobDash`, `RetroBlobFlying`, `RetroBlobClimbLadders`, `RetroBlobWithAGunBrainSwap` (brains on child nodes, brain swap). See them in action in the `RetroAI` demo scene.
