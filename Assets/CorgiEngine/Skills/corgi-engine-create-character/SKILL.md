---
name: corgi-engine-create-character
description: "Use this skill whenever the user wants to create, duplicate, re-skin or wire up a character in a Corgi Engine project — e.g. 'make a player character from my sprite', 'turn this knight sprite into something I can control', 'copy the rectangle guy with my art', 'create a basic enemy character', 'my character's animations don't play', 'get the player from a script', 'use my 3D model as the player'. Covers Autobuild (player and AI), duplicating demo characters, building component by component, the logic/model hierarchy, animator binding and parameters, PlayerID, and accessing characters from code. Do NOT use for tuning or writing abilities (see corgi-engine-character-abilities), weapons (see corgi-engine-weapons), AI behaviour (see corgi-engine-enemies-and-ai) or health settings (see corgi-engine-health-and-damage). When in doubt whether a character request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Create a Character with the Corgi Engine

In the Corgi Engine, every agent — player, enemy or NPC — is a GameObject with a `BoxCollider2D`, a `CorgiController` (raycast collisions and movement), a `Character` (the hub that drives abilities and the animator), usually a `Health`, and any number of `CharacterAbility` components that make it do things. Visuals live on a nested child (the model). This skill lets an agent create such a character with the inspector's Autobuild, by copying a demo prefab, or component by component, then hook up its art and animator and make it the level's player.

## When to use this skill

- "create a player character from this sprite"
- "make my own version of the Rectangle / RetroCorgi character"
- "set up a 3D model as a platformer character"
- "make a basic enemy that walks back and forth" (creation only; behaviour is in `corgi-engine-enemies-and-ai`)
- "my character's animations never change"
- "my character is huge / tiny / flips weirdly"
- "get a reference to the player from my script"

Not for:
- Tuning jump height, dash, wall jump, adding or writing abilities → `corgi-engine-character-abilities`
- Weapons → `corgi-engine-weapons`
- Enemy brains, patrol and attack behaviours → `corgi-engine-enemies-and-ai`
- Health values, invulnerability, health bars → `corgi-engine-health-and-damage`
- Getting the character into a scene's `LevelManager` → covered briefly here, fully in `corgi-engine-create-level`

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher, with the engine's layers imported (`Player`, `Enemies`, `Platforms`, …).
- Install check: `System.Type.GetType("MoreMountains.CorgiEngine.Character, MoreMountains.CorgiEngine") != null`. If false, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG.
- A scene that meets the minimal requirements (see `corgi-engine-create-level`) to test the character.
- Save new prefabs in the user's own folder (for example `Assets/Game/Prefabs/`), not inside `Assets/CorgiEngine/`, and never edit the demo prefabs in place: duplicate them first.

## Quick start

Create a controllable player character from a sprite with Autobuild:

1. Create the logic object and its model child, then run Autobuild. Autobuild lives in the `Character` inspector (`MoreMountains.CorgiEngine.CharacterInspector.GenerateCharacter`, a protected method), so call it through the editor:
   ```csharp
   using System.Reflection;
   using UnityEngine;
   using UnityEditor;
   using MoreMountains.CorgiEngine;

   public static class CorgiCharacterFactory
   {
       public static GameObject Create(string name, Sprite sprite, Character.CharacterTypes type)
       {
           var root = new GameObject(name);
           var model = new GameObject("Model");
           model.transform.SetParent(root.transform, false);
           model.AddComponent<SpriteRenderer>().sprite = sprite;

           var character = root.AddComponent<Character>();
           var editor = Editor.CreateEditor(character); // a CharacterInspector
           editor.GetType()
                 .GetMethod("GenerateCharacter", BindingFlags.Instance | BindingFlags.NonPublic)
                 .Invoke(editor, new object[] { type });
           Object.DestroyImmediate(editor);

           character.CharacterModel = model;
           if (sprite != null)
           {
               root.GetComponent<BoxCollider2D>().size = sprite.bounds.size; // match the art
           }
           return root;
       }
   }
   ```
   Equivalent by hand: add **Add Component > Corgi Engine > Character > Core > Character**, then press **AutoBuild Player Character** at the bottom of its inspector.
2. Call `CorgiCharacterFactory.Create("MyHero", mySprite, Character.CharacterTypes.Player)`, then save it as a prefab:
   ```csharp
   if (!AssetDatabase.IsValidFolder("Assets/Game")) AssetDatabase.CreateFolder("Assets", "Game");
   if (!AssetDatabase.IsValidFolder("Assets/Game/Prefabs")) AssetDatabase.CreateFolder("Assets/Game", "Prefabs");
   PrefabUtility.SaveAsPrefabAssetAndConnect(hero, "Assets/Game/Prefabs/MyHero.prefab", InteractionMode.AutomatedAction);
   ```
3. Assign the prefab to the scene's `LevelManager.PlayerPrefabs` and delete the scene instance (the `LevelManager` spawns it; see `corgi-engine-create-level`).
4. Enter Play mode.

Expected result: the Console logs `MyHero : Character Autobuild Start` then `... Complete`; the prefab root is on layer `Player`, tagged `Player`, with `Character.PlayerID == "Player1"`, a kinematic `Rigidbody2D`, a trigger `BoxCollider2D`, `CorgiController`, `Health`, `CharacterLevelBounds` and the standard abilities. In Play mode it walks with **A/D**, jumps with **Space**, dashes with **F**, runs with **Left Shift**.

## Workflows

### Workflow: What Autobuild adds

**Goal:** know what you get, and what to remove.

**Player** (`CharacterTypes.Player`): sets layer `Player`, tag `Player`, `PlayerID = "Player1"`. Adds `Rigidbody2D` (kinematic, gravity scale 1), `BoxCollider2D` (`isTrigger = true`), `CorgiController` with the masks `Platforms`, `MovingPlatforms`, `OneWayPlatforms`, `MovingOneWayPlatforms`, `MidHeightOneWayPlatforms`, `Stairs`, then `Health`, `CharacterLevelBounds` and these abilities: `CharacterHorizontalMovement`, `CharacterCrouch`, `CharacterDash`, `CharacterDive`, `CharacterDangling`, `CharacterJump`, `CharacterRun`, `CharacterJetpack`, `CharacterLookUp`, `CharacterGrip`, `CharacterWallClinging`, `CharacterWalljump`, `CharacterLadder`, `CharacterPause`, `CharacterButtonActivation`, `CharacterHandleWeapon`.

**AI** (`CharacterTypes.AI`): sets layer `Enemies`, the same physics components and abilities, plus a `DamageOnTouch` targeting the `Player` layer and a legacy `AIWalk` (patrols, turns at walls).

**Steps after Autobuild:**
1. Remove abilities the design doesn't need (for example `CharacterJetpack`, `CharacterDive`) with `Object.DestroyImmediate(component, true)` on the prefab contents, or from the inspector.
2. Autobuild **resets** settings it touches: never run it on a character you've already tuned.

**Expected result:** a lean character with only the intended abilities.

### Workflow: Duplicate a demo character

**Goal:** start from a fully tuned, animated character.

**Steps:**
1. Pick a source prefab, for example `Assets/CorgiEngine/Demos/Minimal/Prefabs/PlayableCharacters/Rectangle.prefab` (simple, has every common ability) or one of the Retro or Corgi2D characters.
2. Copy it into your folder:
   ```csharp
   UnityEditor.AssetDatabase.CopyAsset(
       "Assets/CorgiEngine/Demos/Minimal/Prefabs/PlayableCharacters/Rectangle.prefab",
       "Assets/Game/Prefabs/MyHero.prefab");
   ```
3. Edit the copy: replace the sprite or model under its model child, adjust the `BoxCollider2D` size, remove unwanted abilities.

**Expected result:** `Assets/Game/Prefabs/MyHero.prefab` exists, behaves like the original, and the original prefab is unchanged.

### Workflow: Build a character component by component

**Goal:** full control, no Autobuild reset.

**Steps:**
1. Create an empty root. Keep its scale at **(1,1,1)**; scale the model child instead. Set its layer (`Player` for players, `Enemies` for enemies) and, for players, tag `Player`.
2. Add a `BoxCollider2D` sized to the art, with **x offset 0** and as vertically centred on the art as possible. The `CorgiController` casts its rays from this box.
3. Add **Corgi Engine > Character > Core > Corgi Controller**. Set its masks: `PlatformMask`, `MovingPlatformMask`, `OneWayPlatformMask`, `MovingOneWayPlatformMask`, `MidHeightOneWayPlatformMask`, `StairsMask` (defaults come from `LayerManager` and match the engine layers).
4. Add **Corgi Engine > Character > Core > Character**. Set `CharacterType` (`Player` or `AI`), `PlayerID` for players (`Player1`), `CharacterModel` (the model child) and `CharacterAnimator`.
5. Add abilities from **Add Component > Corgi Engine > Character > Abilities** (at least `CharacterHorizontalMovement` and `CharacterJump` for a platformer hero).
6. Optional: `Rigidbody2D` (kinematic) for interactions with Unity physics objects, **Corgi Engine > Character > Core > Health**, **Corgi Engine > Character > Core > Character Level Bounds**.

**Expected result:** the same runtime behaviour as an autobuilt character, with your own settings.

### Workflow: Model, flipping and animator

**Goal:** visuals follow the character, face the right way, and animate.

**Steps:**
1. Keep logic (collider, controller, `Character`, abilities) on the root and visuals on a child. Assign the child to `Character.CharacterModel`.
2. Flipping: by default `FlipModelOnDirectionChange = true` multiplies the model's scale by `ModelFlipValue` (`-1,1,1`). For 3D models, set `FlipModelOnDirectionChange = false` and `RotateModelOnDirectionChange = true` (uses `ModelRotationValue`, default `0,180,0`). Set `InitialFacingDirection` to match how the art is drawn.
3. Animator: if the `Animator` is on the model child, drag it into `Character.CharacterAnimator`. The `Character` only finds an Animator automatically when it is on the **same** GameObject as the `Character`.
4. Animator parameters: the engine drives parameters by fixed names (`Grounded`, `xSpeed`, `ySpeed`, `Idle`, `Jumping`, `Dashing`, `Running`, `Crouching`, `Alive`, `Damage`, `Death`, …), and silently skips names that don't exist in the controller. To add all of them at once, add a `CharacterAnimationParametersInitializer` component to the GameObject that holds the `Animator` (it needs an Animator with an Animator Controller on that same object) and press its **Add Animation Parameters** button. It removes itself afterwards by default.
5. Build transitions in the Animator Controller as in any Unity project. Prefer explicit transitions over the "Any State" pattern some demo characters use.

**Expected result:** in Play mode, selecting the Animator shows parameters such as `xSpeed` and `Grounded` changing as the character moves.

### Workflow: Use the character from code

**Goal:** find and drive the player at runtime.

```csharp
using MoreMountains.CorgiEngine;
using MoreMountains.Tools;

Character player = LevelManager.Instance.Players[0];
player.Freeze();                                            // stop it
player.UnFreeze();
player.FindAbility<CharacterDash>().StartDash();            // force a dash
player.gameObject.MMGetComponentNoAlloc<Health>().MaximumHealth = 50;
bool grounded = player.GetComponent<CorgiController>().State.IsGrounded;
CharacterStates.MovementStates state = player.MovementState.CurrentState;
```

- `Character.FindAbility<T>()` returns the first ability of that type (abilities on `AdditionalAbilityNodes` children included).
- `Character.MovementState` (walking, jumping, dashing, …) and `Character.ConditionState` (normal, dead, frozen, …) are the character's two state machines.

**Expected result:** calls take effect in Play mode with no null references (only call this after the `LevelManager` has spawned the player, for example from `Start` or later).

## Verification

On the prefab (Edit mode):
- Root has `BoxCollider2D`, `MoreMountains.CorgiEngine.CorgiController`, `MoreMountains.CorgiEngine.Character`, and at least `CharacterHorizontalMovement`.
- Root `transform.localScale == Vector3.one`; `BoxCollider2D.offset.x == 0`.
- For players: `Character.CharacterType == Character.CharacterTypes.Player`, `PlayerID == "Player1"`, `gameObject.layer == LayerMask.NameToLayer("Player")`.
- For enemies: `CharacterType == AI`, layer `Enemies`.
- `Character.CharacterModel` is set; if an Animator exists on a child, `Character.CharacterAnimator` references it.

In Play mode:
- `LevelManager.Instance.Players[0]` is the character; after landing, `GetComponent<CorgiController>().State.IsGrounded` is true.
- Feeding input moves it: after holding right, `transform.position.x` has increased.
- The Console has no errors or `LevelManager : The Character you've set in the LevelManager isn't a Player` warning.

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `Character` | Component | `CharacterType`, `PlayerID`, `CharacterModel`, `CharacterAnimator`, `InitialFacingDirection`, flip settings, `CharacterHealth`, `AdditionalAbilityNodes` |
| `Character.FindAbility<T>()` / `FindAbilities<T>()` | Method | Gets abilities by type |
| `Character.Freeze()` / `UnFreeze()` / `Face(FacingDirections)` / `Flip()` | Methods | Common runtime control |
| `Character.MovementState`, `Character.ConditionState` | `MMStateMachine` | Current movement / condition state |
| `CorgiController` | Component | Collision masks, `DefaultParameters` (gravity, speeds, slope limit), `State.IsGrounded`, ray counts |
| **AutoBuild Player Character** / **AutoBuild AI Character** | Inspector buttons | Add every standard component (see workflow) |
| `CharacterAnimationParametersInitializer.AddAnimationParameters()` | Method / inspector button | Adds all engine animator parameters to the controller |
| `LevelManager.Instance.Players` | `List<Character>` | Spawned players |

## Common issues

- **Character falls through platforms** → Wrong `CorgiController` masks, or platforms not on the `Platforms` layer → Re-run the masks step; check the platform layer.
- **Character doesn't respond to input** → `CharacterType` is `AI`, or `PlayerID` doesn't match the input manager (`Player1`) → Set `Player` / `Player1`.
- **Animations never change** → The Animator is on a child but `CharacterAnimator` is empty, or parameter names differ from the engine's → Bind `CharacterAnimator`; run the parameters initializer.
- **Character stuck in the floor or jittering** → `BoxCollider2D` x offset isn't 0, or the collider is much bigger than the art → Centre the collider, offset x = 0.
- **Weird scale after flipping** → Root scale isn't (1,1,1) → Reset the root scale and scale the model child.
- **3D model mirrors inside-out when turning** → Scale flipping on a 3D mesh → Use `RotateModelOnDirectionChange` instead.
- **Settings reset unexpectedly** → Autobuild was pressed on a tuned character → Re-apply your settings; Autobuild is for new characters only.
- **Two player characters appear** → The character is both in the scene and in `PlayerPrefabs` → Keep only one source.

## Boundaries

- Characters don't use Rigidbody physics for movement; `CorgiController` handles it. A kinematic `Rigidbody2D` only enables trigger/physics interactions.
- The engine doesn't create animations or art. It drives Animator parameters; Spine and other animation systems are supported only through your own bridging (set `UseDefaultMecanim = false` to drive animations yourself).
- Character selection screens and persistence across scenes exist (`CharacterSelector`, `CharacterPersistence`, see the `RetroAdventureCharacterSelection` demo) but are not covered by this skill.
