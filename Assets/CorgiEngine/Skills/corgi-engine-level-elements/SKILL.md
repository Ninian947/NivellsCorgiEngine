---
name: corgi-engine-level-elements
description: "Use this skill whenever the user wants interactive platformer pieces in a Corgi Engine level — e.g. 'add a moving platform going left and right', 'elevator that goes up when I stand on it', 'platforms I can jump through from below', 'add a ladder', 'bounce pad', 'platform that falls when I step on it', 'ice floor', 'conveyor belt', 'a door that opens when I press a button', 'put some coins in the level', 'my character falls through the moving platform'. Covers MovingPlatform paths and activation, one-way platforms, ladders, Jumper, FallingPlatform, SurfaceModifier, button- and key-operated doors, coins and pickups, and the layers each needs. Do NOT use for level managers, bounds and checkpoints (see corgi-engine-create-level), hazards (see corgi-engine-health-and-damage) or weapon pickups (see corgi-engine-weapons). When in doubt whether a platform or level prop request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Add Level Elements with the Corgi Engine

The Corgi Engine's characters don't use Unity physics; their `CorgiController` decides what is solid by **layer**. So most level elements are "a collider on the right layer, plus one component": `MovingPlatform` on `MovingPlatforms`, one-way platforms on `OneWayPlatforms`, ladders (`Ladder`) on `Ladders`, and trigger-based props like `Jumper`, `FallingPlatform`, `SurfaceModifier`, `KeyOperatedZone` and `Coin`. This skill lets an agent place and configure these, preferably by duplicating the engine's ready-made prefabs in `Assets/CorgiEngine/Demos/Minimal/Prefabs/`.

## When to use this skill

- "add a moving platform / elevator / platform loop"
- "platform that only moves when the player stands on it"
- "jump-through platforms" / "drop down through a platform"
- "add a ladder" / "the character can't climb the ladder"
- "trampoline / spring / bounce pad"
- "crumbling platform that falls after a second"
- "slippery ice", "conveyor belt", "bouncy floor"
- "a lever or button that opens a door", "a door that needs a key"
- "scatter coins that give points"

Not for:
- Level managers, bounds, checkpoints, level exits → `corgi-engine-create-level`
- Spikes, lava, kill zones → `corgi-engine-health-and-damage`
- Weapon pickups → `corgi-engine-weapons`
- Ability pickups → `corgi-engine-character-abilities`
- Inventory keys and chests in depth → the `FeaturesKeys` demo (Inventory Engine)

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher, with the engine's layers (`Platforms`, `OneWayPlatforms`, `MovingPlatforms`, `MovingOneWayPlatforms`, `MidHeightOneWayPlatforms`, `Ladders`, `Stairs`).
- Install check: `System.Type.GetType("MoreMountains.CorgiEngine.MovingPlatform, MoreMountains.CorgiEngine") != null` and `LayerMask.NameToLayer("MovingPlatforms") != -1`. If the type is missing, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG.
- Characters using the default `CorgiController` masks (Autobuild sets them). Ladders need the `CharacterLadder` ability; doors and buttons need `CharacterButtonActivation`.
- A playable scene (see `corgi-engine-create-level`).

## Quick start

A platform moving 6 units right and back:

1. Instantiate the engine's moving platform prefab and give it a path:
   ```csharp
   using System.Collections.Generic;
   using UnityEditor;
   using UnityEngine;
   using MoreMountains.Tools;
   using MoreMountains.CorgiEngine;

   var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CorgiEngine/Demos/Minimal/Prefabs/MovingPlatforms/MovingPlatform.prefab");
   var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
   go.transform.position = new Vector3(0f, 0f, 0f);
   var platform = go.GetComponent<MovingPlatform>();
   platform.CycleOption = MMPathMovement.CycleOptions.BackAndForth;
   platform.MovementSpeed = 3f;
   platform.PathElements = new List<MMPathMovementElement>
   {
       new MMPathMovementElement { PathElementPosition = Vector3.zero, Delay = 0.5f },
       new MMPathMovementElement { PathElementPosition = new Vector3(6f, 0f, 0f), Delay = 0.5f },
   };
   EditorUtility.SetDirty(platform);
   ```
2. Enter Play mode, jump on the platform.

Expected result: the platform (layer `MovingPlatforms`, `BoxCollider2D`, kinematic `Rigidbody2D`, `MovingPlatform`) travels between x = 0 and x = 6, pausing 0.5 s at each end, and carries the character standing on it.

## Workflows

### Workflow: Moving platforms

**Goal:** platforms that follow a path.

**Steps:**
1. Build one from scratch: a sprite, layer `MovingPlatforms` (or `MovingOneWayPlatforms` for jump-through), a non-trigger `BoxCollider2D`, a `Rigidbody2D` with `bodyType = Kinematic`, and **Corgi Engine > Environment > Moving Platform**. Or duplicate `MovingPlatform.prefab` / `OneWayMovingPlatform.prefab` from `Assets/CorgiEngine/Demos/Minimal/Prefabs/MovingPlatforms/`.
2. Path: `PathElements` positions are **relative to the platform's position when play starts**; each has a `Delay` (seconds to wait there). Handles in the Scene view let you drag points.
3. `CycleOption`: `BackAndForth` (1>2>3>2>1), `Loop` (1>2>3>1), `OnlyOnce`, `StopAtBounds`, `Random`. `LoopInitialMovementDirection`: `Ascending` / `Descending`.
4. Speed: `MovementSpeed` (default 1), `AccelerationType` (`ConstantSpeed`, `EaseOut`, `AnimationCurve`).
5. Activation: `OnlyMovesWhenPlayerIsColliding`, `OnlyMovesWhenCharacterIsColliding`, `StartMovingWhenPlayerIsColliding` (elevators), `ResetPositionWhenPlayerRespawns`, `ScriptActivated` (waits for `AuthorizeMovement()`; doors). Runtime control: `AuthorizeMovement()`, `ForbidMovement()`, `ToggleMovementAuthorization()`, `MoveTowardsStart()`, `MoveTowardsEnd()`.
6. To make any object a platform moved by your own script, animation or physics, use `MovingPlatformFree` on a `MovingPlatforms`-layer object with a `Collider2D`.
7. Moving platforms carry characters standing on them but don't push them sideways; for that, add a `Pusher` child (see the `MinimalMovingPlatforms` demo).

**Expected result:** the platform moves along its path; a character standing on it moves with it.

### Workflow: One-way and mid-height platforms

**Goal:** platforms you can jump through from below and drop down from.

**Steps:**
1. Duplicate one of `Assets/CorgiEngine/Demos/Minimal/Prefabs/OneWayPlatforms/OneWayPlatform{200,300,400,500}x25.prefab` (sprite + `EdgeCollider2D` on layer `OneWayPlatforms`), or build one: layer `OneWayPlatforms` and an `EdgeCollider2D` along the top surface. The engine documentation recommends edge colliders for one-way platforms.
2. Dropping down: with `CharacterJump.CanJumpDownOneWayPlatforms = true` (default), press down + jump.
3. Use layer `MidHeightOneWayPlatforms` for low ledges the character walks through but can hop onto.
4. Use layer `MovingOneWayPlatforms` with a `MovingPlatform` for moving jump-through platforms.

**Expected result:** jumping from below passes through; landing from above stands on it.

### Workflow: Ladders

**Goal:** a climbable ladder.

**Steps:**
1. Duplicate `Assets/CorgiEngine/Demos/Minimal/Prefabs/Props/Ladder.prefab` (or `LadderBiDirectional.prefab`), or build one: a sprite, a `BoxCollider2D` with `isTrigger = true` sized to the ladder (for example 0.3 × 5), layer `Ladders`, and **Corgi Engine > Environment > Ladder**.
2. Optional top platform: a child on layer `OneWayPlatforms` assigned to `Ladder.LadderPlatform` (as in the prefab) so the character can stand on top and climb down.
3. `LadderType`: `Simple` (up/down) or `BiDirectional` (also left/right). `CenterCharacterOnLadder` (true).
4. The character needs `CharacterLadder` (`LadderClimbingSpeed` default 2). Climb with **W/S**.

**Expected result:** standing in front of the ladder and pressing up puts the character in `LadderClimbing` state.

### Workflow: Jumpers, falling platforms and surfaces

**Goal:** bounce pads, crumbling platforms, ice and conveyors.

- **Jumper** (bounce pad): a trigger `BoxCollider2D` plus **Corgi Engine > Environment > Jumper**. `JumpPlatformBoost` (default 40) sets the launch strength; `CanBeActivatedFromBelow` (false). Ready prefab: `Props/Jumper.prefab`. A Jumper can be a child of a moving platform.
- **FallingPlatform**: duplicate `Props/FallingPlatform.prefab` (layer `Platforms`, `FallingPlatform` + `AutoRespawn`). `TimeBeforeFall` (2 s), `FallSpeed` (2), `RequiresCharacterAbove` (true). `AutoRespawn` brings it back when the player respawns.
- **SurfaceModifier** (**Corgi Engine > Environment > Surface Modifier**) on a platform: `Friction` (close to 0 = ice, close to 1 = grippy), `AddedForce` (x for conveyors, negative = left; y for trampolines), `ForceApplicationMode` (`AddForce` / `SetForce`).

**Expected result:** jumping on the pad launches the character; the falling platform drops `TimeBeforeFall` seconds after being stood on; ice makes the character slide.

### Workflow: Doors operated by a button or a key

**Goal:** a door that opens when the player interacts with a zone.

**Steps:**
1. The door: a `MovingPlatform` (see above) with `ScriptActivated = true`, `CycleOption = OnlyOnce`, and a path from closed to open (for example `(0,0,0)` then `(0,4,0)` to slide up). Ready example: `Assets/CorgiEngine/Demos/Minimal/Prefabs/ItemPickers/minimalYellowDoor.prefab` (a `MovingPlatform` door with a child `KeyOperatedZone` already wired; set the zone's `RequiresKey = false` on your copy for a key-free door).
2. The zone: an empty GameObject with a trigger `BoxCollider2D` placed in front of the door, and **Corgi Engine > Environment > Key Operated Zone** (`KeyOperatedZone`, a `ButtonActivated`).
3. Without a key: `RequiresKey = false`. With a key: `RequiresKey = true` and `KeyID` = the key item's ID; the player then needs a `CharacterInventory` holding that key (Inventory Engine; see the `FeaturesKeys` demo).
4. Activation: `AutoActivation = true` to open on contact, or false to require the interact button (Space). The zone also shows a button prompt (`UseVisualPrompt`).
5. Wire the zone's `KeyAction` UnityEvent to the door's `AuthorizeMovement`:
   ```csharp
   var zone = zoneGO.GetComponent<MoreMountains.CorgiEngine.KeyOperatedZone>();
   var door = doorGO.GetComponent<MoreMountains.CorgiEngine.MovingPlatform>();
   zone.RequiresKey = false;
   UnityEditor.Events.UnityEventTools.AddPersistentListener(zone.KeyAction, door.AuthorizeMovement);
   UnityEditor.EditorUtility.SetDirty(zone);
   ```

**Expected result:** entering the zone (and pressing Space, unless auto-activated) makes the door slide open once.

### Workflow: Coins and simple pickups

**Goal:** collectibles that add points.

**Steps:**
1. Duplicate `Assets/CorgiEngine/Demos/Corgi2D/Prefabs/Items/coin.prefab`, or build one: a sprite, a trigger `Collider2D` and **Corgi Engine > Items > Coin** (`PointsToAdd`, default 10).
2. Points go to the `GameManager` (the `GameManagers` prefab must be in the scene); read them with `GameManager.Instance.Points`.
3. Every pickup derives from `PickableItem`: `PickFeedbacks`, `DisableObjectOnPick` (true). Other ready pickups: `Stimpack` (health), `PickableOneUp` (life), `PickableJetpack`, `PickableAbility`, `PickableWeapon`.

**Expected result:** walking through a coin hides it and raises `GameManager.Instance.Points` by `PointsToAdd`.

## Verification

- Moving platforms: layer is `MovingPlatforms` or `MovingOneWayPlatforms`; has `MovingPlatform` (or `MovingPlatformFree`), a non-trigger `Collider2D`, and a kinematic `Rigidbody2D`; `PathElements.Count >= 2` for path movement. In Play mode, its `transform.position` changes over 2 seconds (unless activation is conditional).
- One-way platforms: layer `OneWayPlatforms` (or `MidHeightOneWayPlatforms`), with a `Collider2D`.
- Ladders: layer `Ladders`, `Ladder` component, `BoxCollider2D.isTrigger == true`; the player prefab has `CharacterLadder`.
- Jumpers / zones / pickups: trigger `Collider2D` present.
- Doors: `MovingPlatform.ScriptActivated == true`, and the zone's `KeyAction.GetPersistentEventCount() >= 1` targeting the door.
- Play mode coin test: `GameManager.Instance.Points` increases after the player overlaps the coin.
- The Console has no errors.

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `MovingPlatform` (extends `MoreMountains.Tools.MMPathMovement`) | Component | `PathElements`, `CycleOption`, `MovementSpeed`, `AccelerationType`, activation flags, `AuthorizeMovement()`, `ForbidMovement()`, `MoveTowardsStart()`, `MoveTowardsEnd()` |
| `MMPathMovementElement` | Class | `PathElementPosition` (relative), `Delay` |
| `MovingPlatformFree` | Component | Platform moved by anything else |
| `Ladder` | Component | `LadderType`, `CenterCharacterOnLadder`, `LadderPlatform` |
| `Jumper` | Component | `JumpPlatformBoost`, `CanBeActivatedFromBelow` |
| `FallingPlatform` | Component | `TimeBeforeFall`, `FallSpeed`, `RequiresCharacterAbove` |
| `SurfaceModifier` | Component | `Friction`, `AddedForce`, `ForceApplicationMode` |
| `KeyOperatedZone` / `ButtonActivated` | Components | Interaction zones; `RequiresKey`, `KeyID`, `KeyAction`, `AutoActivation`, prompts |
| `Coin`, `PickableItem` | Components | Collectibles |
| `Assets/CorgiEngine/Demos/Minimal/Prefabs/` | Folder | `MovingPlatforms/`, `OneWayPlatforms/`, `Platforms/`, `Props/` (Ladder, Jumper, FallingPlatform, …), `ItemPickers/` |

## Common issues

- **Character falls through a moving platform** → Wrong layer (`Platforms` instead of `MovingPlatforms`), or no kinematic `Rigidbody2D` → Fix the layer and add the rigidbody.
- **Platform doesn't move** → `ScriptActivated` true, or an "only moves when colliding" option is on, or fewer than 2 path points → Check activation flags and the path.
- **Path points are in the wrong place** → Positions were entered as world coordinates → They are offsets from the platform's start position.
- **Can't jump through a one-way platform** → It's on `Platforms` → Use `OneWayPlatforms`.
- **Ladder can't be climbed** → Missing `CharacterLadder`, collider not a trigger, or not on `Ladders` → Fix each.
- **Door zone does nothing** → `KeyAction` not wired, `RequiresKey` true without an inventory key, or the player lacks `CharacterButtonActivation` → Wire the event, set `RequiresKey = false`, check the ability.
- **Coins don't add points** → No `GameManager` in the scene → Add the `GameManagers` prefab.

## Boundaries

- Moving platforms carry but don't push characters (use a `Pusher`), and characters don't interact with rotating physics platforms like Rigidbody characters would.
- Keys, chests and inventories require the bundled Inventory Engine; only the key-free door is fully covered here.
- Other props exist and are shown in demos but not covered: gravity zones (`FeaturesGravity`), water and swimming, ziplines, teleporters, pushable and grabbable blocks (`RetroPush`), stairs (`MinimalStairs`), time zones.
- Tilemaps work as regular colliders on platform layers; tile authoring is standard Unity.
