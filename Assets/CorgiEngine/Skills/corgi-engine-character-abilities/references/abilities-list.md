# Corgi Engine 10.1 built-in abilities

All classes are in the `MoreMountains.CorgiEngine` namespace, inherit from `CharacterAbility`, and live in `Assets/CorgiEngine/Common/Scripts/Agents/CharacterAbilities/`. Add them from **Add Component > Corgi Engine > Character > Abilities**. Read this list to match a user's request to an existing ability before writing a custom one.

| Ability | What it does | Notes / example demo |
|---|---|---|
| `CharacterHorizontalMovement` | Left/right movement, walk speed, air control, ground-hit feedback | Needed by almost every character and by most AI actions |
| `CharacterJump` | Jumps, multi-jumps, coyote time, input buffer, jump down one-way platforms | |
| `CharacterRun` | Faster movement while the run button is held, or `AutoRun` | |
| `CharacterCrouch` | Crouch and crawl, optional collider resize for tunnels | |
| `CharacterDash` | Directional dash with distance, force, cooldown, limited dashes | |
| `CharacterDamageDash` | Dash that damages targets on a layer | |
| `CharacterRoll` | Roll along surfaces (follows slopes), optionally through enemies | |
| `CharacterDive` | Dive down (dash + down in the air) | |
| `CharacterSimpleDive` | Dive with only the down input; also a small example of extending an ability | |
| `CharacterDangling` | Dangling stance when facing a hole | |
| `CharacterLookUp` | Look up when pressing up while grounded (camera offset set on the camera) | |
| `CharacterWallClinging` | Slow slide while pressing against a wall | Required by `CharacterWalljump` |
| `CharacterWalljump` | Jump off a wall while clinging | |
| `CharacterLadder` | Climb objects with a `Ladder` component | See `corgi-engine-level-elements` |
| `CharacterStairs` | Take stairs (objects on the `Stairs` layer) | `MinimalStairs` |
| `CharacterGrip` | Hang on objects with a `Grip` component | |
| `CharacterLedgeHang` | Hang from and climb `Ledge` objects | `RetroPush` |
| `CharacterGlide` | Slow falling | |
| `CharacterJetpack` | Fuel-based jetpack | |
| `CharacterFly` | Free flight, permanent or on command | `MinimalFlight`, `RetroCopter` |
| `CharacterSwim` | Swim in `Water` zones | |
| `CharacterBounce` | Bounce every time the character hits the ground | |
| `CharacterAutoMovement` | Moves on its own (auto-runner); steered by `AutoMovementControlZone` | `MinimalAutoMovement` |
| `CharacterFollowPath` | Follows a path of nodes (mostly for AI) | |
| `CharacterGravity` | Custom gravity direction, gravity zones and points | `FeaturesGravity` |
| `CharacterGroundNormalGravity` | Experimental: gravity follows the slope normal (walk on walls) | `MinimalDynamicGravity` |
| `CharacterSlopeOrientation` | Rotates the model to match the slope | `MinimalSlopes` |
| `CharacterPush` | Push animation and settings when pushing `Pushable` objects | |
| `CharacterPushCorgiController` | Push and pull blocks that have a `Pushable` and a `CorgiController` | `RetroPush` |
| `CharacterGrabCarryAndThrow` | Grab, carry and throw `GrabCarryAndThrowObject` objects | `RetroPush` |
| `CharacterButtonActivation` | Interact with `ButtonActivated` zones (doors, dialogue, level exits) | Needed for most interactive zones |
| `CharacterHandleWeapon` | Equip and use a weapon | See `corgi-engine-weapons` |
| `CharacterHandleSecondaryWeapon` | A second weapon on separate inputs | See `corgi-engine-weapons` |
| `CharacterInventory` | Links the character to Inventory Engine inventories | `FeaturesInventory` |
| `CharacterFallDamage` | Damage when falling from high enough | `MinimalFallDamage` |
| `CharacterCrushDetection` | Detects being crushed and reacts (damage, death) | `RetroVania` |
| `CharacterStun` | Stunned state when touching a `StunZone` | `RetroPush` |
| `CharacterPause` | Pause button (needs a `GameManager` and time manager in the scene) | |
| `CharacterTimeControl` | Slow down time while a button is held (needs a time manager) | |
| `CharacterRestartLevel` | Restart the level, or teleport to a checkpoint, on a button | |
| `CharacterPersistence` | Keeps the character and its state across scene changes | |
| `CharacterSwap` | Switch control between several characters in the scene | `MinimalCharacterSwap` |
| `CharacterSwitchModel` | Swap the model at the press of a button | `MinimalModelSwitch` |
| `CharacterAbilityNodeSwap` | Swap whole sets of ability nodes | `Brobro` |
| `CharacterParticles` | Play particle systems in given states | |
| `CharacterSurfaceFeedbacks` | Footstep feedbacks per surface | |
| `CharacterSpeed` | Speed modifiers per state | |
| `CharacterSpeedAnalysis` | Exposes runtime speed metrics | |
