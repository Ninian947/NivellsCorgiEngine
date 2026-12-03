---
name: corgi-engine-create-level
description: "Use this skill whenever the user wants a new playable scene or level in a Corgi Engine project, or one that won't play — e.g. 'make me a new level', 'set up a blank platformer scene I can play', 'my character doesn't spawn', 'the player dies as soon as he falls a bit', 'add a checkpoint before the boss', 'when I reach the door go to level 2', 'spawn at the left door when coming back from the cave'. Covers minimal scene requirements (GameManagers, UICamera input, LevelManager, camera rig, Platforms layer), level bounds, spawn, checkpoints and respawn, finishing a level and linking scenes with entry points. Do NOT use for the player character itself (see corgi-engine-create-character), enemies (see corgi-engine-enemies-and-ai) or moving platforms, ladders and props (see corgi-engine-level-elements). When in doubt whether a level or scene request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Create a Level with the Corgi Engine

A Corgi Engine level is a Unity scene containing a few required objects: a `LevelManager` (spawns the player, owns level bounds, checkpoints and respawn), an input manager (on the `UICamera` prefab), a camera, and colliders on the `Platforms` layer to stand on. A `GameManagers` object adds points, lives, pause and time control. This skill lets an agent create such a scene from a template or from scratch, size its bounds, add checkpoints, and connect levels together.

## When to use this skill

- "create a new level / scene for my platformer"
- "give me an empty test level with just a floor and my character"
- "the player doesn't appear when I press play"
- "my character dies instantly when falling off a small ledge" (level bounds)
- "add checkpoints so the player respawns there"
- "make the respawn faster"
- "when the player reaches the flag, load Level2"
- "coming back from Level2, spawn at the right-hand door"

Not for:
- Creating or editing the playable character → `corgi-engine-create-character`
- Enemies and AI → `corgi-engine-enemies-and-ai`
- Moving platforms, one-way platforms, ladders, doors, pickups → `corgi-engine-level-elements`
- Local multiplayer setups beyond pointing at `Minimal4Players` → out of scope here
- Rooms and Cinemachine zones within one scene → see the `MinimalRooms1` and `RetroVania` demos and the online Rooms documentation

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher, imported into an empty project so its layers exist.
- Install check: `System.Type.GetType("MoreMountains.CorgiEngine.LevelManager, MoreMountains.CorgiEngine") != null` and `LayerMask.NameToLayer("Platforms") != -1`. If the type is missing, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG. If the layer is missing, see `corgi-engine-setup-and-overview`.
- A playable Character prefab. The demo `Assets/CorgiEngine/Demos/Minimal/Prefabs/PlayableCharacters/Rectangle.prefab` works for prototyping; to make your own, see `corgi-engine-create-character`.
- Put new scenes in the user's own folder (for example `Assets/Game/Scenes/`), never inside `Assets/CorgiEngine/`, so engine updates can't overwrite them.

## Quick start

Create a playable level by copying the engine's minimal template:

1. Copy and open the template scene:
   ```csharp
   using UnityEditor;
   using UnityEditor.SceneManagement;

   if (!AssetDatabase.IsValidFolder("Assets/Game")) AssetDatabase.CreateFolder("Assets", "Game");
   if (!AssetDatabase.IsValidFolder("Assets/Game/Scenes")) AssetDatabase.CreateFolder("Assets/Game", "Scenes");
   AssetDatabase.CopyAsset("Assets/CorgiEngine/Demos/Minimal/MinimalLevel.unity", "Assets/Game/Scenes/MyLevel.unity");
   EditorSceneManager.OpenScene("Assets/Game/Scenes/MyLevel.unity");
   ```
2. The scene already contains `LevelManager` (with the `Rectangle` prefab in `PlayerPrefabs`), `GameManagers`, `UICamera`, `MinimalCameraRig`, a `LevelStart` checkpoint, an `MMSoundManager`, and platforms under `Level`.
3. To use your own character, set `LevelManager.PlayerPrefabs` to it (see Workflow: Set the player character).
4. Enter Play mode.

Expected result: the Console is clean, the character is instantiated at the `LevelStart` checkpoint, moves with **A/D**, jumps with **Space**, and the camera follows it.

## Workflows

### Workflow: Build a minimal level from scratch

**Goal:** a new scene with only the required objects, without copying a demo scene.

**Steps:** run this Editor code (it only creates objects in the active scene and saves it to the given path):

```csharp
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using MoreMountains.CorgiEngine;

public static class CorgiLevelBuilder
{
    [MenuItem("Tools/Build Minimal Corgi Level")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // required managers and camera, all from the engine
        Instantiate("Assets/CorgiEngine/Common/Prefabs/LevelManagers/GameManagers.prefab");
        Instantiate("Assets/CorgiEngine/Common/Prefabs/LevelManagers/MMSoundManager.prefab");
        Instantiate("Assets/CorgiEngine/Common/Prefabs/GUI/UICamera.prefab"); // carries the InputSystemManager
        Instantiate("Assets/CorgiEngine/Demos/Minimal/Prefabs/Camera/MinimalCameraRig.prefab");
        GameObject start = Instantiate("Assets/CorgiEngine/Common/Prefabs/LevelManagers/LevelStart.prefab"); // a CheckPoint
        start.transform.position = new Vector3(-8f, 0f, 0f);

        // the level manager
        var levelManagerGO = new GameObject("LevelManager");
        var levelManager = levelManagerGO.AddComponent<LevelManager>();
        var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CorgiEngine/Demos/Minimal/Prefabs/PlayableCharacters/Rectangle.prefab");
        levelManager.PlayerPrefabs = new Character[] { player.GetComponent<Character>() };
        levelManager.LevelBounds = new Bounds(Vector3.zero, new Vector3(40f, 20f, 10f));

        // a floor: any Collider2D on the Platforms layer
        var floor = new GameObject("Floor");
        floor.layer = LayerMask.NameToLayer("Platforms");
        floor.transform.position = new Vector3(0f, -3f, 0f);
        floor.AddComponent<BoxCollider2D>().size = new Vector2(36f, 1f);

        EditorSceneManager.SaveScene(scene, "Assets/Game/Scenes/MyScratchLevel.unity");
    }

    static GameObject Instantiate(string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        return (GameObject)PrefabUtility.InstantiatePrefab(prefab);
    }
}
```

The `Assets/Game/Scenes` folder must exist first (see Quick start step 1). Add a visible sprite to the floor, or instantiate a platform prefab such as `Assets/CorgiEngine/Demos/Minimal/Prefabs/Platforms/Platform1000x100.prefab` instead of the bare collider.

**What each object is for:**
- `LevelManager` — mandatory in any scene with characters. Spawns `PlayerPrefabs` at runtime.
- `UICamera` — mandatory for player control: its `InputSystemManager` feeds input to characters whose `PlayerID` matches (`Player1`). It also holds the HUD canvas and fader.
- `GameManagers` — `GameManager`, `AchievementRules`, `MMTimeManager`. Optional for the game to start, but pause, points and time effects need it.
- `MinimalCameraRig` — a Cinemachine camera with `CinemachineCameraController` that follows the player and is confined to the level bounds. Any camera works; this one is ready to use.
- `LevelStart` — a `CheckPoint`; the player spawns at the first checkpoint.

**Expected result:** the saved scene plays; a character named `Rectangle` is instantiated at x = -8 and lands on the floor.

### Workflow: Set the player character

**Goal:** choose which character the level spawns.

**Steps:**
1. Select the `LevelManager` and set `PlayerPrefabs` (array of `Character`) to your character prefab. Its `Character.CharacterType` must be `Player`; otherwise the engine logs a warning and the character won't respond to input.
2. Keep `AutoAttributePlayerIDs` on (default `true`) so the spawned character gets `PlayerID = "Player1"`.
3. Alternative: place a character in the scene and add it to `SceneCharacters`. When `SceneCharacters` is not empty, `PlayerPrefabs` is ignored.

```csharp
var lm = Object.FindAnyObjectByType<MoreMountains.CorgiEngine.LevelManager>();
var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/MyHero.prefab");
lm.PlayerPrefabs = new MoreMountains.CorgiEngine.Character[] { prefab.GetComponent<MoreMountains.CorgiEngine.Character>() };
UnityEditor.EditorUtility.SetDirty(lm);
UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(lm.gameObject.scene);
```

**Expected result:** in Play mode, `LevelManager.Instance.Players[0].name` equals the prefab's name.

### Workflow: Size the level bounds

**Goal:** the camera stops at the level edges and the player only dies when falling out of the level.

**Why it matters:** characters with `CharacterLevelBounds` (added by Autobuild) are constrained on the top, left and right bounds and **killed** when crossing the bottom bound. The default `LevelBounds` is a 10×10 box centred on the origin, so a larger level built without changing it kills the player just 5 units below the origin.

**Steps:**
1. Select the `LevelManager`. Set `LevelBounds` (a `Bounds`: center and extents) to enclose the whole playable area, with the bottom edge a little below the lowest floor.
2. Keep `BoundsMode` at `TwoD` for 2D levels; use `ThreeD` for 2.5D/3D levels.
3. The camera rig's `CinemachineCameraController.ConfineCameraToLevelBounds` (default `true`) uses these bounds as the camera confiner.
4. At runtime, change bounds with `LevelManager.Instance.SetNewLevelBounds(bounds)`, `SetNewMinLevelBounds(min)`, `SetNewMaxLevelBounds(max)`, and restore with `ResetLevelBoundsToOriginalBounds()`.
5. To change what happens at an edge for one character, edit its `CharacterLevelBounds` `Top`, `Bottom`, `Left`, `Right` fields.

**Expected result:** the bounds gizmo encloses all platforms; walking off the lowest platform kills the player only below the bottom edge.

### Workflow: Add checkpoints and tune respawn

**Goal:** the player respawns at the last checkpoint reached.

**Steps:**
1. Create an empty GameObject, add **Add Component > Corgi Engine > Spawn > Checkpoint** (`CheckPoint`, which requires a `BoxCollider2D`). Set the `BoxCollider2D` to `isTrigger = true` and make it tall enough (for example size 1×10) that the player can't miss it. Or instantiate `Assets/CorgiEngine/Common/Prefabs/LevelManagers/CheckPoint.prefab`.
2. Set `CheckPoint.FacingDirection` (direction on respawn). `ForceAssignation = true` makes it the active checkpoint even if reached out of order.
3. On the `LevelManager`, set `CheckpointAttributionAxis` (`x` for horizontal levels, `y` for vertical ones, `CheckpointOrder` to use each checkpoint's `CheckPointOrder`) and `CheckpointAttributionDirection`.
4. Set `LevelManager.RespawnDelay` (seconds between death and respawn, default `2`).
5. To have killed enemies or objects come back when the player respawns, add **Corgi Engine > Spawn > Auto Respawn** to them (see `corgi-engine-enemies-and-ai`).

**Expected result:** in Play mode, after passing the checkpoint and dying, `LevelManager.Instance.CurrentCheckPoint` is that checkpoint and the player reappears there after `RespawnDelay` seconds.

### Workflow: Finish a level and link scenes

**Goal:** reaching a trigger loads another scene.

**Steps:**
1. Add the target scene (and, when using the default loading mode, `Assets/CorgiEngine/ThirdParty/MoreMountains/MMTools/Core/MMSceneLoading/LoadingScreens/LoadingScreen.unity`) to **File > Build Profiles** scene list. Unity can only load scenes that are in the build list.
2. Create a GameObject with a `BoxCollider2D` (`isTrigger = true`) and add **Corgi Engine > Spawn > Finish Level** (`FinishLevel`). Set `LevelName` to the target scene's name. Or drop in `Assets/CorgiEngine/Demos/Minimal/Prefabs/Props/GateToNextLevel.prefab` and set its `LevelName`.
3. `FinishLevel` is a `ButtonActivated` zone: set `AutoActivation = true` to trigger on contact, or leave it off to require the interact button (Space). By default (`RequiresPlayerType` and `RequiresButtonActivationAbility` both `true`) only a `Player` character with the `CharacterButtonActivation` ability can trigger it, in either mode. Autobuild adds that ability.
4. The loading method is the `LevelManager.LoadingSceneMode`: `MMSceneLoadingManager` (default, shows `LoadingSceneName`, default `"LoadingScreen"`), `UnityNative`, or `MMAdditiveSceneLoadingManager`.
5. From code: `LevelManager.Instance.GotoLevel("Level2");`

**Expected result:** entering the trigger fades out and loads the target scene.

### Workflow: Arrive at a specific entry point

**Goal:** when coming from another scene, spawn at a chosen spot (for example the door you came through).

**Steps:**
1. In the destination scene's `LevelManager`, fill `PointsOfEntry` (each has a `Name` and a `Position` transform). Index 0 is the first entry.
2. In the origin scene, use **Corgi Engine > Spawn > Go to level entry point** (`GoToLevelEntryPoint`, extends `FinishLevel`) instead of `FinishLevel`. Set `LevelName`, `PointOfEntryIndex`, and `FacingDirection`.
3. The `GameManager` stores the chosen entry per level; when the destination loads, the player spawns at that entry instead of the first checkpoint.

**Expected result:** going through the trigger loads the destination with the player at `PointsOfEntry[PointOfEntryIndex].Position`. See the `MinimalRooms1` / `MinimalRooms2` demos for a working pair.

## Verification

Edit mode:
- Exactly one `MoreMountains.CorgiEngine.LevelManager` in the scene, with `PlayerPrefabs.Length >= 1` (or `SceneCharacters.Count >= 1`) and each referenced character's `CharacterType == Character.CharacterTypes.Player`.
- One `MoreMountains.CorgiEngine.InputManager` (or subclass such as `InputSystemManager`) in the scene: `Object.FindObjectsByType<InputManager>(FindObjectsSortMode.None).Length == 1` for single player.
- At least one `CheckPoint`, and every floor collider on layer `Platforms` (or another platform layer).
- `LevelManager.LevelBounds` contains every platform's collider bounds.

Play mode:
- `LevelManager.Instance.Players.Count == 1` and `Players[0].ConditionState.CurrentState == CharacterStates.CharacterConditions.Normal`.
- After 1 second, `Players[0].GetComponent<CorgiController>().State.IsGrounded` is true.
- The Console has no errors.

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `LevelManager` | Component / singleton | `PlayerPrefabs`, `SceneCharacters`, `AutoAttributePlayerIDs`, `DebugSpawn`, `CheckpointAttributionAxis`, `RespawnDelay`, `LevelBounds`, `PointsOfEntry`, `LoadingSceneMode` |
| `LevelManager.Instance.Players` | `List<Character>` | Spawned playable characters |
| `LevelManager.Instance.GotoLevel(string levelName, bool fadeOut = true, bool save = true)` | Method | Loads another level |
| `LevelManager.Instance.SetNewLevelBounds(Bounds)` | Method | Changes bounds at runtime |
| `CheckPoint` | Component | Spawn / respawn point; `FacingDirection`, `ForceAssignation`, `CheckPointOrder`, `OnCheckpointReached` |
| `FinishLevel` / `GoToLevelEntryPoint` | Component | Trigger zones that load `LevelName` (optionally at an entry point) |
| `GameManager.Instance` | Singleton | `Points`, `AddPoints(int)`, `Pause()`, `UnPause()`, lives |
| `CharacterLevelBounds` | Component on characters | Per-edge behaviour when crossing level bounds (default bottom: `Kill`) |
| `Assets/CorgiEngine/Common/Prefabs/` | Folder | `GUI/UICamera`, `LevelManagers/GameManagers`, `LevelManagers/LevelStart`, `LevelManagers/CheckPoint`, `LevelManagers/MMSoundManager` |

## Common issues

- **No character appears** → `PlayerPrefabs` is empty, or there is no `LevelManager` → Assign a Character prefab to `PlayerPrefabs`.
- **Character appears but doesn't respond** → No input manager in the scene, or prefab `CharacterType` is `AI`, or `PlayerID` mismatch → Add the `UICamera` prefab; set the prefab's `CharacterType` to `Player`; keep `AutoAttributePlayerIDs` on.
- **Character spawns at the origin instead of the start** → No `CheckPoint` in the scene → Add `LevelStart.prefab` or a `CheckPoint`; the first checkpoint along the attribution axis is the spawn.
- **Character dies as soon as it falls a little** → Default `LevelBounds` (10×10 around the origin) is too small → Enlarge `LevelBounds`.
- **Character falls through the floor** → Floor collider is not on the `Platforms` layer, or has no `Collider2D` → Set the layer; use a 2D collider.
- **Two characters move at once** → A Character placed in the scene plus the same prefab spawned by `PlayerPrefabs` → Remove the scene copy, or add it to `SceneCharacters`.
- **"Scene couldn't be loaded" when finishing a level** → Target scene or `LoadingScreen` not in the build list → Add both in **File > Build Profiles**.
- **Pause key does nothing** → No `GameManager`/`MMTimeManager` (the `GameManagers` prefab) in the scene → Add it.

## Boundaries

- Level art, tilemaps and lighting are regular Unity work; the engine only needs colliders on the right layers.
- The `LevelManager` handles one level's lifecycle. Saving progress across a campaign (unlocked levels, stars, lives) is shown by the `RetroAdventure` demos and its `RetroAdventureProgressManager`; build your own progress manager for your game.
- Local multiplayer uses `MultiplayerLevelManager` plus one input manager per player; start from `Minimal/Minimal4Players` rather than this skill's single-player template.
- Procedural levels are demonstrated in `Retro/RetroProcedural` and are not covered here.
