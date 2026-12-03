---
name: corgi-engine-enemies-and-ai
description: "Use this skill whenever the user wants enemies, NPCs or other AI-controlled characters in a Corgi Engine game, or wants to change how they behave — e.g. 'add an enemy that walks back and forth', 'make a goomba', 'enemy should not fall off ledges', 'the guard should shoot at me when I get close', 'chase the player', 'enemies should come back when I die', 'write my own AI action', 'my enemy just stands there'. Covers legacy AI components (AIWalk, AIShootOnSight, AIFollow), the AI Brain with states, actions, decisions and transitions (inspector or C#), custom actions and decisions, and AutoRespawn. Do NOT use for the base character (see corgi-engine-create-character), the enemy's weapon (see corgi-engine-weapons) or contact damage, stomping and health (see corgi-engine-health-and-damage). When in doubt whether a enemy or NPC request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Create Enemies and AI with the Corgi Engine

Corgi Engine enemies are regular characters (`Character` with `CharacterType = AI`, a `CorgiController`, abilities, usually `Health`) driven by AI components instead of player input. There are two systems — use one or the other on a given character, never both: the **legacy AI** components (`AIWalk`, `AIShootOnSight`, `AIFollow`) for simple patrol-and-shoot enemies, and the **advanced AI** (`AIBrain` with states made of `AIAction`s and `AITransition`s evaluating `AIDecision`s) for anything with phases or conditions. This skill lets an agent build both, write new actions and decisions, and make enemies respawn.

## When to use this skill

- "add a simple enemy that patrols"
- "the enemy should turn around at ledges instead of falling"
- "make an enemy that shoots when it sees the player"
- "enemy that chases the player" / "runs away from the player"
- "patrol until the player is close, attack for 2 seconds, then patrol again"
- "flying enemy that follows the player" / "a boss with two phases"
- "killed enemies should come back when the player respawns"
- "create a custom AI action / decision"

Not for:
- Creating the enemy character and its art → `corgi-engine-create-character`
- The weapon prefab an enemy fires → `corgi-engine-weapons`
- Hurting the player on contact, stomp-to-kill, enemy health → `corgi-engine-health-and-damage`
- Moving hazards that just follow a path (no character) → `corgi-engine-level-elements` (moving platforms) or `PathedProjectile`

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher.
- Install check: `System.Type.GetType("MoreMountains.Tools.AIBrain, MoreMountains.Tools") != null` and `System.Type.GetType("MoreMountains.CorgiEngine.AIActionPatrol, MoreMountains.CorgiEngine") != null`. If false, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG.
- An AI character: `Character.CharacterType = AI`, layer `Enemies`, with `CharacterHorizontalMovement` (for walking) and any abilities the AI should use (`CharacterJump`, `CharacterHandleWeapon` with a weapon, `CharacterDash`, `CharacterFly`, …). The fastest way is **AutoBuild AI Character** (see `corgi-engine-create-character`).
- A scene with a `LevelManager` and a player (see `corgi-engine-create-level`) so targets exist.

## Quick start

A patrolling enemy that hurts the player on contact:

1. Create the character with Autobuild in AI mode (see the `CorgiCharacterFactory.Create` helper in `corgi-engine-create-character`, called with `Character.CharacterTypes.AI`), or by hand: empty GameObject + sprite child, add `Character`, press **AutoBuild AI Character**.
2. Autobuild AI adds an `AIWalk` (legacy patrol) and a `DamageOnTouch` targeting the `Player` layer. Make it avoid ledges:
   ```csharp
   var walk = enemy.GetComponent<MoreMountains.CorgiEngine.AIWalk>();
   walk.WalkBehaviour = MoreMountains.CorgiEngine.AIWalk.WalkBehaviours.Patrol;
   walk.ChangeDirectionOnWall = true;   // default
   walk.AvoidFalling = true;            // default false
   ```
3. Set `Character.CharacterModel` to the sprite child, size the `BoxCollider2D` to the art, place the enemy on a platform, and save it as a prefab in `Assets/Game/Prefabs/`.
4. Enter Play mode.

Expected result: the enemy walks, turns at walls and at platform edges, and touching it knocks the player back and reduces the player's `Health.CurrentHealth` (`DamageOnTouch.MinDamageCaused`, default 10).

## Workflows

### Workflow: Legacy AI components (simple enemies)

**Goal:** basic behaviours with one component each.

- **`AIWalk`** (**Corgi Engine > Character > AI > Legacy > AI Walk**, requires `CharacterHorizontalMovement`): `WalkBehaviour` `Patrol` (walk, turn at walls, optionally at holes via `AvoidFalling`) or `MoveOnSight` (move toward objects on `MoveOnSightLayer`, default Player, within `ViewDistance` 10, stop at `StopDistance` 1).
- **`AIShootOnSight`** (**… > Legacy > AI Shoot on Sight**, requires `CharacterHandleWeapon` with a weapon): raycasts left and right up to `ShootDistance` (10) on `TargetLayerMask` (default Player) and shoots when hit.
- **`AIFollow`** (**… > Legacy > AI Follow**): follows the player; uses `CharacterRun`, `CharacterJump` and `CharacterJetpack` if present to keep up.
- Combine them on one character (for example `AIWalk` + `AIShootOnSight`).

**Expected result:** the enemy patrols and shoots when the player crosses its line of sight.

### Workflow: Advanced AI brain (states, actions, decisions)

**Goal:** a behaviour such as "patrol until the player is within 4 units, attack, after 2 seconds go back to patrolling".

**Steps:**
1. Start from an AI character **without** legacy AI components (remove `AIWalk` / `AIShootOnSight` / `AIFollow` if Autobuild added them). Give it a weapon (`CharacterHandleWeapon.InitialWeapon`, see `corgi-engine-weapons`); a melee weapon works with `AIActionShoot` too.
2. Add the brain and its building blocks to the character (or to child nodes):
   - `AIBrain` (**More Mountains > Tools > AI > AI Brain**, namespace `MoreMountains.Tools`).
   - Actions from **Corgi Engine > Character > AI > Actions** and decisions from **Corgi Engine > Character > AI > Decisions** (namespace `MoreMountains.CorgiEngine`).
3. Build the states. In the inspector: add states with the "+" button, name them, drag actions into each state's Actions and decisions into its Transitions, and type the destination state names. Or from C#:

```csharp
using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.CorgiEngine;

public static class PatrolAndAttackBrain
{
    public static void Build(GameObject enemy)
    {
        var patrol = enemy.AddComponent<AIActionPatrol>();
        patrol.ChangeDirectionOnWall = true;
        patrol.AvoidFalling = true;

        var shoot = enemy.AddComponent<AIActionShoot>();
        shoot.FaceTarget = true;

        var inRange = enemy.AddComponent<AIDecisionDetectTargetRadius>();
        inRange.Radius = 4f;
        inRange.TargetLayer = LayerMask.GetMask("Player");

        var timeUp = enemy.AddComponent<AIDecisionTimeInState>();
        timeUp.AfterTimeMin = 2f;
        timeUp.AfterTimeMax = 2f;

        var brain = enemy.AddComponent<AIBrain>();
        brain.States = new System.Collections.Generic.List<AIState>
        {
            MakeState("Patrolling", patrol, new AITransition { Decision = inRange, TrueState = "Attacking" }),
            MakeState("Attacking", shoot, new AITransition { Decision = timeUp, TrueState = "Patrolling" }),
        };
        enemy.GetComponent<Character>().CharacterBrain = brain;
    }

    static AIState MakeState(string name, AIAction action, AITransition transition)
    {
        var state = new AIState { StateName = name, Actions = new AIActionsList(), Transitions = new AITransitionsList() };
        state.Actions.Add(action);
        state.Transitions.Add(transition);
        return state;
    }
}
```

4. How it runs: the brain starts in the **first** state (`ResetBrainOnStart`, default true), performs that state's actions every `ActionsFrequency` seconds (0 = every frame), evaluates its transitions every `DecisionFrequency` seconds, and moves to `TrueState` (or `FalseState`, if set) by name. Empty state names mean "stay".
5. Detection decisions (`AIDecisionDetectTargetRadius`, `AIDecisionDetectTargetLine`) set `AIBrain.Target`; actions such as `AIActionShoot`, `AIActionMoveTowardsTarget` use that target.

**Expected result:** in Play mode, `brain.CurrentState.StateName` is `"Patrolling"`; when the player comes within 4 units it becomes `"Attacking"` and the enemy fires; 2 seconds later it returns to `"Patrolling"`.

Read `references/ai-actions-and-decisions.md` for the full list of built-in actions and decisions with their key fields.

### Workflow: Write a custom action or decision

**Goal:** behaviour the built-in blocks don't cover.

**Steps:**
1. Create scripts in the user's folder. Actions inherit `MoreMountains.Tools.AIAction` and implement `PerformAction()`; decisions inherit `MoreMountains.Tools.AIDecision` and implement `bool Decide()`. `Initialization()`, `OnEnterState()` and `OnExitState()` are `public virtual` and can be overridden (call the base).

```csharp
using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.CorgiEngine;

[AddComponentMenu("Corgi Engine/Character/AI/Actions/AI Action Jump Toward Target")]
public class AIActionJumpTowardTarget : AIAction
{
    protected CharacterJump _jump;
    protected CharacterHorizontalMovement _movement;
    protected bool _jumped;

    public override void Initialization()
    {
        base.Initialization();
        _jump = this.gameObject.GetComponentInParent<Character>()?.FindAbility<CharacterJump>();
        _movement = this.gameObject.GetComponentInParent<Character>()?.FindAbility<CharacterHorizontalMovement>();
    }

    public override void PerformAction()
    {
        if (_brain.Target == null || _jump == null || _movement == null) { return; }
        float direction = Mathf.Sign(_brain.Target.position.x - this.transform.position.x);
        _movement.SetHorizontalMove(direction);
        if (!_jumped) { _jump.JumpStart(); _jumped = true; }
    }

    public override void OnEnterState()
    {
        base.OnEnterState();
        _jumped = false;
    }

    public override void OnExitState()
    {
        base.OnExitState();
        _movement?.SetHorizontalMove(0f);
    }
}

public class AIDecisionTargetAbove : AIDecision
{
    public float MinimumHeight = 2f;

    public override bool Decide()
    {
        return _brain.Target != null && (_brain.Target.position.y - this.transform.position.y) > MinimumHeight;
    }
}
```

2. Add them to the character and wire them into the brain like the built-in ones.

**Expected result:** the scripts compile; the custom action runs while its state is active.

### Workflow: Respawn enemies when the player respawns

**Goal:** enemies killed before a checkpoint come back after the player dies.

**Steps:**
1. Add **Corgi Engine > Spawn > Auto Respawn** (`AutoRespawn`) to the enemy.
2. Defaults: `RespawnOnPlayerRespawn = true`, `IgnoreCheckpointsAlwaysRespawn = true` (respawns whatever checkpoint the player uses), `DisableModelOnKill = true`. Set `IgnoreCheckpointsAlwaysRespawn = false` and fill `AssociatedCheckpoints` to tie it to specific checkpoints; set `AutoRespawnDuration` > 0 to also respawn on a timer, limited by `AutoRespawnAmount` (3).
3. Keep `Health.DestroyOnDeath` in mind: an enemy that is destroyed can't respawn; `AutoRespawn` handles disabling instead.

**Expected result:** kill the enemy, let the player die; after the `LevelManager.RespawnDelay`, the enemy is active again at its spawn.

## Verification

- Character: `Character.CharacterType == AI`, layer `Enemies`, has `CharacterHorizontalMovement`.
- Not both systems: a character with an `AIBrain` has no `AIWalk`, `AIShootOnSight` or `AIFollow`.
- Brain: `brain.States.Count >= 1`; every `AITransition.TrueState`/`FalseState` that is not empty equals some state's `StateName`; every action/decision referenced is not null and is on the character or its children.
- Play mode:
  - Legacy patrol: the enemy's `transform.position.x` changes over 2 seconds, and its `Character.MovementState.CurrentState` is `Walking`.
  - Brain: `brain.CurrentState.StateName` changes as expected when the player is moved into range (for example via `LevelManager.Instance.Players[0].transform.position = ...`).
- The Console has no errors (for example no `NullReferenceException` from an action whose ability is missing).

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `MoreMountains.Tools.AIBrain` | Component | `States`, `CurrentState`, `Target`, `BrainActive`, `ActionsFrequency`, `DecisionFrequency`, `TransitionToState(string)`, `ResetBrain()` |
| `MoreMountains.Tools.AIState` | Serializable class | `StateName`, `Actions` (`AIActionsList`), `Transitions` (`AITransitionsList`) |
| `MoreMountains.Tools.AITransition` | Serializable class | `Decision`, `TrueState`, `FalseState` |
| `MoreMountains.Tools.AIAction` / `AIDecision` | Base classes | `PerformAction()` / `Decide()`, `Initialization()`, `OnEnterState()`, `OnExitState()`, protected `_brain` |
| `AIActionPatrol`, `AIActionShoot`, `AIActionMoveTowardsTarget`, `AIActionJump`, … | Components | Built-in actions (see reference) |
| `AIDecisionDetectTargetRadius`, `AIDecisionDetectTargetLine`, `AIDecisionTimeInState`, `AIDecisionHit`, … | Components | Built-in decisions (see reference) |
| `AIWalk`, `AIShootOnSight`, `AIFollow` | Components | Legacy single-purpose AI |
| `Character.CharacterBrain` | Field | The brain driving this character (auto-found on the same object) |
| `AutoRespawn` | Component | Respawn on player respawn or on a timer |

## Common issues

- **Enemy stands still** → `CharacterHorizontalMovement` missing, the character's `CharacterType` is `Player`, or the brain's first state has no movement action → Fix the character type and abilities; check the first state.
- **Enemy walks off ledges** → `AvoidFalling` false (default) → Set it true on `AIWalk` or `AIActionPatrol`.
- **Enemy never attacks** → No weapon equipped, `TargetLayer` doesn't include `Player`, or detection radius too small → Equip a weapon via `InitialWeapon`; fix the mask; increase `Radius`.
- **Behaviour is erratic** → Legacy AI and an `AIBrain` both on the character → Keep only one system.
- **Brain never leaves its first state** → `TrueState` name typo (names are case-sensitive strings) or decision not assigned → Fix names and references.
- **Brain on a child node is ignored** → The `Character` only auto-finds a brain on its own GameObject → Assign `Character.CharacterBrain`.
- **Enemy doesn't come back after the player dies** → No `AutoRespawn`, or `IgnoreCheckpointsAlwaysRespawn` is false with no associated checkpoints → Add/configure `AutoRespawn`.

## Boundaries

- No pathfinding or navmesh: AI moves with platformer abilities (walk, jump, fly, ladders via `AIActionClimbLadder`). Complex navigation needs your own actions.
- Advanced AI is more costly than the legacy components; for hundreds of enemies, consider legacy AI or the `ProximityManager` approach shown in `MinimalPerf`.
- Enemy spawning waves are only demonstrated (`TimedSpawner`, `MinimalSpawners` demo), not covered here.
- Damage and death settings are in `corgi-engine-health-and-damage`.
