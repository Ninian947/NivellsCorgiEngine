---
name: corgi-engine-setup-and-overview
description: "Use this skill whenever the user asks what the Corgi Engine is, whether it is installed or set up right, or where things live in it — e.g. 'is corgi engine installed', 'how do I start a platformer with corgi', 'I imported the asset and nothing works', 'which demo shows wall jumps', 'use the built-in render pipeline', 'change the jump key', 'extend a corgi class safely'. Covers install checks, setup, render pipelines, input, folders, demos, menus, extension rules, and an index of the other Corgi Engine skills. Do NOT use for building levels (see corgi-engine-create-level), characters (see corgi-engine-create-character), abilities (see corgi-engine-character-abilities), weapons (see corgi-engine-weapons), enemies (see corgi-engine-enemies-and-ai), damage (see corgi-engine-health-and-damage) or props (see corgi-engine-level-elements). When in doubt whether a platformer request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Corgi Engine Setup and Overview

The Corgi Engine is a 2D and 2.5D platformer framework for Unity by More Mountains. It replaces Unity physics for characters with its own raycast-based controller (`CorgiController`), and builds characters out of a central `Character` component plus optional ability components (`CharacterJump`, `CharacterDash`, `CharacterHandleWeapon`, and so on). Levels are driven by a `LevelManager` that spawns the player, handles checkpoints and respawn. This skill lets an agent confirm the engine is installed and correctly set up, find its files and demos, and route any platformer task to the right Corgi Engine skill.

## When to use this skill

- "is the corgi engine installed in this project?"
- "I imported corgi and the demos are pink / have errors / the character doesn't move"
- "what's in the corgi engine folder, where are the prefabs?"
- "which demo shows ladders / moving platforms / AI / weapons?"
- "I want to use the old built-in render pipeline with the demos"
- "how do I use the new input system with corgi?" / "rebind the jump key"
- "how should I organize my own scripts so updating corgi doesn't wipe them?"
- "start a new platformer with the corgi engine"

Not for:
- Creating a playable scene → `corgi-engine-create-level`
- Creating a player or enemy character → `corgi-engine-create-character`
- Tuning or writing abilities → `corgi-engine-character-abilities`
- Weapons and projectiles → `corgi-engine-weapons`
- Enemy behaviour and AI brains → `corgi-engine-enemies-and-ai`
- Health, damage, hazards, health bars → `corgi-engine-health-and-damage`
- Moving platforms, ladders, jumpers, doors, pickups → `corgi-engine-level-elements`

## Prerequisites

- Corgi Engine 10.1, which requires Unity 6000.5.0f1 or higher. Each engine version requires a specific Unity version; on an older editor the Asset Store serves an older engine version.
- Package dependencies (installed automatically on import, listed in `Packages/manifest.json`): Input System, Cinemachine 3, URP, 2D Sprite, 2D Tilemap, 2D Tilemap Extras, uGUI.
- The engine ships as a complete project: it must be imported into an **empty project** so its Project Settings (layers, tags, input, build settings) are imported. The engine relies on named layers such as `Platforms`; without them characters fall through the floor.

Install check — run this as an Editor script (for example from a temporary `Editor` folder) or evaluate it with your Editor-scripting tool:

```csharp
using UnityEngine;
using UnityEditor;

public static class CorgiInstallCheck
{
    [MenuItem("Tools/Corgi Install Check")]
    public static void Check()
    {
        bool typeFound = System.Type.GetType("MoreMountains.CorgiEngine.Character, MoreMountains.CorgiEngine") != null;
        bool folderFound = AssetDatabase.IsValidFolder("Assets/CorgiEngine");
        bool layersFound = LayerMask.NameToLayer("Platforms") != -1
                           && LayerMask.NameToLayer("Player") != -1
                           && LayerMask.NameToLayer("OneWayPlatforms") != -1;
        Debug.Log($"Corgi Engine type: {typeFound}, folder: {folderFound}, layers: {layersFound}");
    }
}
```

- If `typeFound` is false: the Corgi Engine is not installed. Tell the user to get it from the Asset Store (https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG) and import it into an empty project via **Window > Package Manager > My Assets**.
- If the type exists but `layersFound` is false: the project settings were not imported (the asset was added to an existing project). Tell the user to re-import into an empty project, or to recreate the engine's layers by hand (see Common issues).
- The menu **Tools > More Mountains > Welcome to the Corgi Engine** also exists when the engine is installed.

## Quick start

Verify the installation and see the engine running:

1. Run the install check above. Expected: `Corgi Engine type: True, folder: True, layers: True`.
2. Open `Assets/CorgiEngine/Demos/Minimal/FeaturesPlatforms.unity`:
   ```csharp
   UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/CorgiEngine/Demos/Minimal/FeaturesPlatforms.unity");
   ```
3. Enter Play mode. Move with **A/D**, jump with **Space**.
4. Expected result: the Console has no errors, the Hierarchy contains a spawned `Rectangle` character (instantiated at runtime by the `LevelManager`), and the character walks and jumps.

## Workflows

### Workflow: Fresh install in a new project

**Goal:** a clean project where every demo plays.

**Steps:**
1. Create a new empty project in Unity 6000.5.0f1 or higher, using the Universal 2D or 3D template.
2. Open **Window > Package Manager**, select **My Assets**, find Corgi Engine, download and import it. Accept the project settings overwrite, press **Install/Upgrade** on the package dependencies prompt, then **Import** with everything selected. Do not deselect files.
3. When import finishes, close the Package Manager and restart Unity. If prompted to enable input backends, answer **No** (the project is already configured).
4. Run the install check, then open the `FeaturesPlatforms` demo and press Play.

**Expected result:** no compile errors; layers `Platforms`, `Player`, `Enemies`, `OneWayPlatforms`, `MovingPlatforms`, `Ladders`, `Stairs` exist under **Edit > Project Settings > Tags and Layers**.

### Workflow: Choose a render pipeline

**Goal:** demos that render correctly in the user's pipeline.

The engine's code does no rendering, so gameplay works in any pipeline. Only demo materials depend on the pipeline.

- **URP (default):** demos are set up for URP out of the box. URP settings assets live in `Assets/CorgiEngine/Demos/URP_Settings/`.
- **Built-in:** double-click `Assets/CorgiEngine/Demos/CorgiEngineDemosBiRP.unitypackage` and import it to get Built-in versions of the demo content, then remove the render pipeline asset from **Edit > Project Settings > Graphics** and from each level in **Edit > Project Settings > Quality**.
- **HDRP:** the engine scripts work unchanged; demo materials are not authored for HDRP, so use your own HDRP materials and lighting. HDRP post-processing feedbacks are available in `ThirdParty/MoreMountains/MMFeedbacks/MMFeedbacksForThirdParty/HDRP/`.

**Expected result:** demo scenes render without magenta materials.

### Workflow: Understand and change input

**Goal:** know where input comes from, and rebind it.

- Every playable scene needs an input manager. Since 10.0, the `UICamera` prefab (`Assets/CorgiEngine/Common/Prefabs/GUI/UICamera.prefab`) carries an `InputSystemManager` (namespace `MoreMountains.CorgiEngine`, extends `InputManager`) that reads the Input System actions asset `Assets/CorgiEngine/Common/ScriptsInputSystem/InputActions/CorgiEngineInputActions.inputactions`.
- Default keyboard bindings for Player1: move **WASD**, jump **Space**, shoot **E** or left mouse, run **Left Shift**, dash **F**, roll **G**, jetpack **2**, fly **V**, push **3**, reload **R**, switch weapon **T**, switch character **P**, time control **K**, pause **Escape**. Players 2–4 use `CorgiEngineInputActions_Player2/3/4.inputactions`.
- To rebind, edit the bindings in the `.inputactions` asset (or a copy of it assigned to your own manager). Do not modify the engine's copy if you plan to update the engine; duplicate it into your game folder instead.
- The input manager's `PlayerID` (default `"Player1"`) must match the `PlayerID` of the characters it drives. With `LevelManager.AutoAttributePlayerIDs` on (the default), spawned players get `Player1`, `Player2`, and so on automatically.
- To disable all input: set `InputManager.Instance.InputDetectionActive = false`. To disable one ability: call `PermitAbility(false)` on it.

**Expected result:** the user knows which asset to edit and the character responds to the new binding in Play mode.

### Workflow: Find the right demo

**Goal:** point the user at a working example before building from scratch.

All scenes are under `Assets/CorgiEngine/Demos/`:

| Need | Scene |
|---|---|
| Smallest working single-player level | `Minimal/MinimalLevel` |
| Local multiplayer setup | `Minimal/Minimal4Players` |
| Platform types, one-ways, moving platforms | `Minimal/FeaturesPlatforms`, `Minimal/MinimalMovingPlatforms` |
| Weapons, ammo, pickups | `Minimal/FeaturesWeapons` |
| Keys, doors, chests | `Minimal/FeaturesKeys` |
| Inventory | `Minimal/FeaturesInventory` |
| Gravity zones and points | `Minimal/FeaturesGravity` |
| Damage types and resistances | `Minimal/MinimalDamageTypes` |
| Rooms, scene-to-scene entry points | `Minimal/MinimalRooms1`, `Minimal/MinimalRooms2`, `Retro/RetroVania` |
| Advanced AI (patrol, shoot, fly, boss) | `Retro/RetroAI` |
| Linked levels with saved progress | `RetroAdventure/` |
| 2.5D / 3D | `Corgi3D/NewCorgi3D` |

**Expected result:** the user opens the scene and sees the feature working.

### Workflow: Extend the engine safely

**Goal:** add game-specific code without editing engine files.

**Steps:**
1. Keep your own content outside `Assets/CorgiEngine/` (for example `Assets/Game/`), because updating the engine can mean deleting and re-importing its folder.
2. To change behaviour, create a class that inherits from the engine class and overrides its `virtual` methods (almost all engine methods are `public virtual` or `protected virtual`). Example:
   ```csharp
   using MoreMountains.CorgiEngine;

   public class MyJump : CharacterJump
   {
       public override void JumpStart()
       {
           base.JumpStart();
           // game-specific additions
       }
   }
   ```
3. When extending `InputManager`, `CorgiController`, `Character`, `SurfaceModifier` or `Pushable`, give your class the same Script Execution Order as the base class (**Edit > Project Settings > Script Execution Order**).
4. Engine code lives in the `MoreMountains.CorgiEngine` assembly definition (auto-referenced), so scripts in the default `Assembly-CSharp` assembly can use it, but engine scripts cannot see your scripts. That is why extending beats editing.

**Expected result:** custom behaviour works and engine files are unmodified.

## Verification

- `System.Type.GetType("MoreMountains.CorgiEngine.Character, MoreMountains.CorgiEngine") != null`.
- `AssetDatabase.IsValidFolder("Assets/CorgiEngine/Common/Scripts")` is true.
- `LayerMask.NameToLayer("Platforms")`, `"Player"`, `"Enemies"`, `"OneWayPlatforms"`, `"MovingPlatforms"`, `"Ladders"` all return a value other than -1.
- The menu item **Tools > More Mountains > Welcome to the Corgi Engine** exists.
- In Play mode in `Minimal/MinimalLevel`, `MoreMountains.CorgiEngine.LevelManager.Instance.Players.Count == 1` and the Console has no errors.

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `MoreMountains.CorgiEngine.Character` | Component | Central agent component; links controller, abilities, animator, health |
| `MoreMountains.CorgiEngine.CorgiController` | Component | Raycast collision and movement controller used instead of Rigidbody physics |
| `MoreMountains.CorgiEngine.CharacterAbility` | Base class | Base of every ability (`CharacterJump`, `CharacterDash`, …) |
| `MoreMountains.CorgiEngine.LevelManager.Instance` | Singleton | Spawns players, checkpoints, respawn, level bounds; `Players` lists spawned characters |
| `MoreMountains.CorgiEngine.GameManager.Instance` | Singleton | Points, lives, pause, persistent characters |
| `MoreMountains.CorgiEngine.InputManager.Instance` | Singleton | Input for one `PlayerID`; `InputSystemManager` is the Input System variant |
| `MoreMountains.CorgiEngine.LayerManager` | Static class | Layer indices and masks (`PlatformsLayerMask`, `PlayerLayerMask`, `EnemiesLayerMask`, `ObstaclesLayerMask`) |
| **Tools > More Mountains > Documentation** | Menu | Opens the online documentation |
| **Tools > More Mountains > API Documentation** | Menu | Opens the API reference |
| **Tools > More Mountains > Enable/Disable Debug Draws** | Menu | Toggles debug drawing of raycasts and gizmos |
| **Tools > More Mountains > Enable/Disable Help in Inspectors** | Menu | Toggles the help boxes in engine inspectors |

## Common issues

- **Character falls through the floor in a new scene** → Platforms are not on the `Platforms` layer, or the project lacks the engine's layers → Put platform colliders on the `Platforms` layer; if the layer does not exist, the project settings were not imported (re-import into an empty project).
- **Character doesn't move** → No input manager in the scene, or its `PlayerID` doesn't match the character's → Add the `UICamera` prefab (it carries the `InputSystemManager`) and keep both IDs at `Player1`. See `corgi-engine-create-level`.
- **Magenta materials in demos** → Demo materials don't match the active pipeline → Use URP (default), or import `CorgiEngineDemosBiRP.unitypackage` for Built-in.
- **Many errors after import into an existing project** → Conflicting older Corgi folder or missing settings → Delete the old `CorgiEngine` folder first, or import into an empty project.
- **Tile palettes show missing tiles** → Some Retro demo palettes rely on 2D Tilemap Extras → Keep the `com.unity.2d.tilemap.extras` package installed.
- **"Assets downloaded but files missing / old version"** → Unity editor older than the engine requires → Update to Unity 6000.5.0f1 or higher, then re-download.
- **Custom changes lost after updating the engine** → Engine files were edited directly → Move changes into subclasses in your own folder.

## Boundaries

- The engine is not a physics engine. Characters use the `CorgiController`, which is not compatible with Rigidbody-driven character physics; physics objects (crates, grenades) still work around them.
- It targets side-view platformers (2D, or 2.5D/3D with movement on a plane). For top-down games, use a different framework (More Mountains' TopDown Engine is the sibling product).
- Inventory comes from the bundled Inventory Engine (`ThirdParty/MoreMountains/InventoryEngine`), and game-feel effects from the bundled MMFeedbacks; neither is covered by these skills beyond pointers.
- Rendering, lighting and art are the user's responsibility; the engine provides gameplay logic only.
- Online multiplayer is not provided; multiplayer support is local (up to 4 players in the demos).
