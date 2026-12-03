---
name: corgi-engine-character-abilities
description: "Use this skill whenever the user wants to change what a Corgi Engine character can do or how it moves, or add a new move — e.g. 'make the jump higher', 'give my guy a triple jump', 'add a dash', 'let him wall jump', 'make running faster', 'unlock double jump when he picks up the boots', 'no dashing while crouching', 'add coyote time', 'write a ground pound ability', 'my custom ability doesn't run'. Covers adding, removing and tuning built-in abilities (jump, run, dash, wall cling and wall jump, ladder, jetpack, glide, crouch, roll and more), permitting and blocking abilities at runtime, ability nodes, and custom CharacterAbility classes. Do NOT use for creating the character (see corgi-engine-create-character), weapons and attacks (see corgi-engine-weapons) or AI behaviour (see corgi-engine-enemies-and-ai). When in doubt whether a movement or controls request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
metadata:
  asset: "Corgi Engine"
  publisher: "More Mountains"
  asset-version: "10.1"
  skill-version: "1.0.0"
  unity: "6000.5+"
  render-pipelines: "Built-in, URP, HDRP"
  category: "templates/systems"
  asset-store-url: "https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG"
  documentation-url: "https://corgi-engine-docs.moremountains.com/"
  support-url: "https://corgi-engine.moremountains.com/corgi-engine-contact"
  last-verified: "2026-10-22"
---

# Configure and Extend Character Abilities in the Corgi Engine

Everything a Corgi Engine character does — walking, jumping, dashing, climbing, shooting — is a separate component deriving from `MoreMountains.CorgiEngine.CharacterAbility`, added next to the `Character` component (or on child "ability nodes"). The `Character` initializes every ability and calls it each frame; each ability reads its own input, checks the character's state machines, and moves the `CorgiController`. This skill lets an agent add, remove and tune built-in abilities, lock and unlock them at runtime, and write new ones.

## When to use this skill

- "make the character jump higher / only once / three times"
- "add coyote time / a jump buffer"
- "add a dash / roll / run / glide / jetpack"
- "let my character climb walls and wall jump"
- "make movement snappier" / "less slippery in the air"
- "disable the dash until the player finds the dash upgrade"
- "you shouldn't be able to dash while crouching"
- "create a ground pound / double tap / custom move ability"

Not for:
- Building the character (collider, controller, model) → `corgi-engine-create-character`
- Attacks and weapons (`CharacterHandleWeapon` details) → `corgi-engine-weapons`
- Making enemies use abilities by themselves → `corgi-engine-enemies-and-ai`
- Fall damage values and health → `corgi-engine-health-and-damage`
- Environment that affects movement (jumpers, surfaces, ladders objects) → `corgi-engine-level-elements`

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher.
- Install check: `System.Type.GetType("MoreMountains.CorgiEngine.CharacterAbility, MoreMountains.CorgiEngine") != null`. If false, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG.
- A working character prefab (see `corgi-engine-create-character`). Edit the user's own prefab, not the engine's demo prefabs (duplicate a demo prefab first if needed).
- Abilities need an input manager in the scene for player characters (see `corgi-engine-create-level`).

## Quick start

Give the player a higher, triple jump with coyote time:

1. Load the prefab contents, edit `CharacterJump`, save:
   ```csharp
   using UnityEditor;
   using UnityEngine;
   using MoreMountains.CorgiEngine;

   string path = "Assets/Game/Prefabs/MyHero.prefab";
   GameObject root = PrefabUtility.LoadPrefabContents(path);
   CharacterJump jump = root.GetComponent<CharacterJump>() ?? root.AddComponent<CharacterJump>();
   jump.NumberOfJumps = 3;     // default 2
   jump.JumpHeight = 4.5f;     // default 3.025 units
   jump.CoyoteTime = 0.1f;     // default 0, seconds after leaving a ledge during which a jump is still allowed
   PrefabUtility.SaveAsPrefabAsset(root, path);
   PrefabUtility.UnloadPrefabContents(root);
   ```
2. Enter Play mode and press **Space** three times in a row.

Expected result: the prefab's `CharacterJump` has `NumberOfJumps == 3` and `JumpHeight == 4.5`; in Play mode the character performs three jumps before landing.

## Workflows

### Workflow: Add, remove and tune built-in abilities

**Goal:** the character has exactly the moves the design calls for.

**Steps:**
1. Add an ability with **Add Component > Corgi Engine > Character > Abilities > ...** on the object that holds the `Character` (or `AddComponent<T>()` on the prefab contents, as in Quick start). Abilities are picked up automatically on initialization; no registration is needed.
2. Remove an unwanted ability with `Object.DestroyImmediate(root.GetComponent<CharacterJetpack>())` on the loaded prefab contents. Prefer removing to disabling: a disabled component is still found by `FindAbility<T>()`.
3. Tune the fields that matter most:

| Ability | Key fields (defaults) | Default key |
|---|---|---|
| `CharacterHorizontalMovement` | `WalkSpeed` (6), `AirControl` (1), `InstantAcceleration` (false) | A / D |
| `CharacterJump` | `NumberOfJumps` (2), `JumpHeight` (3.025), `JumpIsProportionalToThePressTime` (true), `CoyoteTime` (0), `InputBufferDuration` (0), `JumpRestrictions` (`CanJumpAnywhere`), `CanJumpDownOneWayPlatforms` (true) | Space |
| `CharacterRun` | `RunSpeed` (16), `AutoRun` (false) | Left Shift |
| `CharacterDash` | `DashDistance` (3), `DashForce` (40), `DashCooldown` (1), `LimitedDashes` (false) | F |
| `CharacterWallClinging` | `WallClingingSlowFactor` (0.2; near 0 = slow slide), `WallClingingTolerance` (0.3) | hold toward wall |
| `CharacterWalljump` | `WallJumpForce` (10, 4), `LimitNumberOfWalljumps` (false), `MaximumNumberOfWalljumps` (3) | Space while clinging |
| `CharacterLadder` | `LadderClimbingSpeed` (2) | W / S on a ladder |
| `CharacterJetpack` | `JetpackForce` (2.5), `JetpackUnlimited` (false), `JetpackFuelDuration` (5) | 2 |
| `CharacterCrouch` | `CrawlAuthorized` (true), `CrawlSpeed` (4), `ResizeColliderWhenCrouched` (false) | S |

4. Global feel (gravity, acceleration) lives on the `CorgiController.DefaultParameters`: `Gravity` (-30), `SpeedAccelerationOnGround` (20), `SpeedAccelerationInAir` (5), `MaximumSlopeAngle` (30), `FallMultiplier` (1).
5. `CharacterWalljump` only works while wall clinging, so it needs `CharacterWallClinging` too.

**Expected result:** the prefab contains only the intended abilities with the requested values; the moves work in Play mode with the default keys.

Read `references/abilities-list.md` when the user asks for a move not in the table above (glide, roll, swim, fly, grip, ledge hang, push, stairs, fall damage, and so on) to find the matching built-in ability.

### Workflow: Lock and unlock abilities at runtime

**Goal:** abilities that become available later (upgrades) or are turned off temporarily.

**Steps:**
1. Start locked: set `AbilityPermitted = false` on the ability in the prefab.
2. Unlock from code:
   ```csharp
   using MoreMountains.CorgiEngine;

   Character player = LevelManager.Instance.Players[0];
   player.FindAbility<CharacterDash>().PermitAbility(true);
   ```
3. Unlock through a pickup without code: create a GameObject with a trigger `Collider2D` and **Corgi Engine > Items > Pickable Ability** (`PickableAbility`). Choose the ability type in its inspector dropdown and set `Method` to `Permit` (or `Forbid`). `OnlyPickableByPlayerCharacters` defaults to true. From code, the dropdown's value is the hidden string field `AbilityTypeAsString`, holding the ability's class name: `pickable.AbilityTypeAsString = nameof(CharacterDash);`.
4. To block all player input instead (cutscenes), set `InputManager.Instance.InputDetectionActive = false`, or call `Character.Freeze()` / `UnFreeze()`.

**Expected result:** before the unlock, pressing the key does nothing; after `PermitAbility(true)` or the pickup, the move works. `ability.AbilityPermitted` reflects the current state.

### Workflow: Prevent an ability in certain states

**Goal:** rules such as "no dashing while crouching" or "no jumping while attacking".

**Steps:**
1. On the ability to restrict, fill:
   - `BlockingMovementStates` (`CharacterStates.MovementStates`: `Idle`, `Walking`, `Falling`, `Running`, `Crouching`, `Crawling`, `Dashing`, `LookingUp`, `WallClinging`, `Jetpacking`, `Diving`, `Gripping`, `Dangling`, `Jumping`, `Pushing`, `DoubleJumping`, `WallJumping`, `LadderClimbing`, `SwimmingIdle`, `Gliding`, `Flying`, `FollowingPath`, `LedgeHanging`, `LedgeClimbing`, `Rolling`),
   - `BlockingConditionStates` (`CharacterStates.CharacterConditions`: `Normal`, `ControlledMovement`, `Frozen`, `Paused`, `Dead`, `Stunned`),
   - `BlockingWeaponStates` (`Weapon.WeaponStates`, for example `WeaponUse`).
2. Example:
   ```csharp
   var dash = root.GetComponent<MoreMountains.CorgiEngine.CharacterDash>();
   dash.BlockingMovementStates = new[] {
       MoreMountains.CorgiEngine.CharacterStates.MovementStates.Crouching,
       MoreMountains.CorgiEngine.CharacterStates.MovementStates.Crawling };
   ```

**Expected result:** the ability's `AbilityAuthorized` property is false while the character is in a blocking state, so the input is ignored.

### Workflow: Organize abilities on child nodes

**Goal:** keep large characters readable, or swap whole ability sets.

**Steps:**
1. Create empty children under the character (for example `Abilities/Movement`, `Abilities/Combat`) and move ability components onto them.
2. Add each child to `Character.AdditionalAbilityNodes`. Abilities on those nodes are registered on initialization like the ones on the root.
3. To swap between ability sets at the press of a button, use `CharacterAbilityNodeSwap` (see the `spine-brobro` character in the `Brobro` demo).

**Expected result:** `character.FindAbility<CharacterJump>()` still finds the jump after it is moved to a node.

### Workflow: Write a custom ability

**Goal:** a new move, processed like the built-in ones.

**Steps:**
1. Create a script in the user's folder (for example `Assets/Game/Scripts/CharacterGroundPound.cs`). Don't put it inside `Assets/CorgiEngine/`.
2. Inherit from `CharacterAbility`; always call the base method first in overrides:

```csharp
using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.CorgiEngine;

[AddComponentMenu("Corgi Engine/Character/Abilities/Character Ground Pound")]
public class CharacterGroundPound : CharacterAbility
{
    public override string HelpBoxText() { return "Press down while airborne to slam into the ground."; }

    [Header("Ground Pound")]
    [Tooltip("the downward speed applied when the ground pound starts")]
    public float PoundSpeed = 25f;

    protected bool _pounding;
    protected const string _poundingAnimationParameterName = "GroundPounding";
    protected int _poundingAnimationParameter;

    protected override void Initialization()
    {
        base.Initialization();
        _pounding = false;
    }

    // called by the Character every frame for player characters, before ProcessAbility
    protected override void HandleInput()
    {
        if (_inputManager.PrimaryMovement.y < -_inputManager.Threshold.y)
        {
            StartPound();
        }
    }

    protected virtual void StartPound()
    {
        if (!AbilityAuthorized
            || _pounding
            || _controller.State.IsGrounded
            || _condition.CurrentState != CharacterStates.CharacterConditions.Normal)
        {
            return;
        }
        _pounding = true;
        _controller.SetVerticalForce(-PoundSpeed);
        PlayAbilityStartFeedbacks();
    }

    public override void ProcessAbility()
    {
        base.ProcessAbility();
        if (_pounding && _controller.State.IsGrounded)
        {
            _pounding = false;
            PlayAbilityStopFeedbacks();
        }
    }

    protected override void InitializeAnimatorParameters()
    {
        RegisterAnimatorParameter(_poundingAnimationParameterName, AnimatorControllerParameterType.Bool, out _poundingAnimationParameter);
    }

    public override void UpdateAnimator()
    {
        MMAnimatorExtensions.UpdateAnimatorBool(_animator, _poundingAnimationParameter, _pounding,
            _character._animatorParameters, _character.PerformAnimatorSanityChecks);
    }

    public override void ResetAbility()
    {
        base.ResetAbility();
        _pounding = false;
    }
}
```

3. Useful protected members inherited from `CharacterAbility`: `_character`, `_controller` (`CorgiController`), `_inputManager`, `_movement` (movement state machine; `_movement.ChangeState(...)`), `_condition` (condition state machine), `_health`, `_animator`, `_characterHorizontalMovement`. Input buttons are on `_inputManager` (`JumpButton`, `DashButton`, `RunButton`, `ShootButton`, `InteractButton`, …); test them with `_inputManager.DashButton.State.CurrentState == MMInput.ButtonStates.ButtonDown`.
4. Add the component to the character (it is processed automatically).
5. New movement states would require editing the engine's `CharacterStates.cs`; prefer tracking custom state in the ability itself (as `_pounding` above), so engine updates don't overwrite your change.
6. To change a built-in ability's behaviour, inherit from it (for example `public class MyJump : CharacterJump`) and override its `virtual` methods, then replace the original component with yours.

**Expected result:** the script compiles; with the component on the player, pressing **S** in mid-air slams the character down; the Console has no errors.

## Verification

- On the prefab: `root.GetComponent<T>() != null` for each requested ability, and each field holds the requested value (read back after `PrefabUtility.LoadPrefabContents`).
- In Play mode on the spawned player:
  - `LevelManager.Instance.Players[0].FindAbility<T>().AbilityPermitted` matches the intended lock state.
  - After triggering the move, `Players[0].MovementState.CurrentState` equals the matching state (for example `Dashing` during a dash, `WallClinging` against a wall).
  - For jumps: count the jumps performed before landing (`CharacterJump.NumberOfJumpsLeft` goes from `NumberOfJumps` down to 0).
- The Console shows no errors and, for custom abilities, no compile errors.

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `CharacterAbility` | Base class | `AbilityPermitted`, `BlockingMovementStates`, `BlockingConditionStates`, `BlockingWeaponStates`, `AbilityStartFeedbacks`, `AbilityStopFeedbacks` |
| `CharacterAbility.PermitAbility(bool)` | Method | Locks or unlocks the ability |
| `CharacterAbility.AbilityAuthorized` | Property | True if permitted and not blocked by the current states |
| `HandleInput()` / `ProcessAbility()` / `UpdateAnimator()` / `ResetAbility()` | Overridable | Per-frame input, logic, animation, reset on death |
| `RegisterAnimatorParameter(name, type, out int)` | Method | Registers an animator parameter (skipped if absent from the controller) |
| `Character.FindAbility<T>()` / `AdditionalAbilityNodes` | Method / field | Find abilities; extra nodes holding abilities |
| `CorgiController.SetForce` / `SetHorizontalForce` / `SetVerticalForce` / `AddForce` | Methods | Move the character from an ability |
| `PickableAbility` | Component | Pickup that permits or forbids an ability |
| `InputManager` buttons | `MMInput.IMButton` | `JumpButton`, `DashButton`, `RunButton`, `ShootButton`, `InteractButton`, … with `.State.CurrentState` |

## Common issues

- **Change has no effect in Play mode** → The scene instance overrides the prefab, or the `LevelManager` spawns a different prefab → Check `LevelManager.PlayerPrefabs`; edit that prefab.
- **Double jump doesn't work** → `NumberOfJumps` is 1, or `JumpRestrictions` is `CanJumpOnGround` → Set `NumberOfJumps >= 2` and `JumpRestrictions = CanJumpAnywhere`.
- **Wall jump never triggers** → `CharacterWallClinging` missing, or the wall isn't on a platform layer → Add wall clinging; put walls on `Platforms`.
- **Ability ignores input** → `AbilityPermitted` is false, a blocking state is active, or the character is `AI` → Check permissions, blocking lists, and `CharacterType`.
- **Custom ability never runs** → It is on a child object not listed in `AdditionalAbilityNodes`, or a base call is missing in `Initialization` → Move it to the root or register the node; call `base.Initialization()`.
- **Animator parameter for a custom ability never changes** → The name doesn't exist in the Animator Controller (registration silently skips it) → Add the parameter with the exact same name.
- **Edits to engine ability scripts lost after update** → Engine files were edited → Inherit instead.

## Boundaries

- Abilities assume the `CorgiController`; they don't drive Rigidbody2D characters.
- Push and pull (`CharacterPushCorgiController`) don't support modified gravity. Some features (sticking to slopes, push) are normal-gravity specific, per the engine docs.
- Input rebinding is done in the Input System actions asset (see `corgi-engine-setup-and-overview`), not on the abilities.
- Adding new values to `CharacterStates` enums means editing an engine file, which an engine update overwrites.
