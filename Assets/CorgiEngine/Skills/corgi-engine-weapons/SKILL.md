---
name: corgi-engine-weapons
description: "Use this skill whenever the user wants a Corgi Engine character to attack, shoot, or use a weapon — e.g. 'give my player a gun', 'make a sword attack', 'my guy should punch', 'shotgun that shoots 3 bullets', 'aim with the mouse', 'start the level with a weapon', 'put a weapon pickup in the level', 'the gun doesn't shoot anything', 'bullets go through enemies'. Covers CharacterHandleWeapon, ProjectileWeapon with object poolers and projectiles, MeleeWeapon damage areas, timing, burst and spread, WeaponAim, PickableWeapon pickups, magazines and reload, and weapon animation parameters. Do NOT use for health and contact damage outside weapons (see corgi-engine-health-and-damage), enemies deciding when to shoot (see corgi-engine-enemies-and-ai) or dashes and other moves (see corgi-engine-character-abilities). When in doubt whether a combat request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Create and Equip Weapons with the Corgi Engine

A Corgi Engine weapon is a prefab with a component deriving from `MoreMountains.CorgiEngine.Weapon` — `ProjectileWeapon` (spawns pooled projectiles), `MeleeWeapon` (activates a damage area), `HitscanWeapon`, or your own subclass. A character uses weapons through the `CharacterHandleWeapon` ability, which instantiates the weapon prefab on a `WeaponAttachment` transform and forwards the shoot input to it. Damage itself is dealt by `DamageOnTouch` components (on projectiles or melee areas) against `Health` components. This skill lets an agent create weapon prefabs, equip them, place pickups, and tune firing.

## When to use this skill

- "give the player a machine gun / pistol / bow"
- "create a melee / sword / punch attack"
- "shotgun with spread", "burst fire", "charge shot", "combo sword"
- "make the gun aim where the mouse is"
- "the player should start the level holding a weapon"
- "add a gun pickup in my level"
- "add ammo / reload to my weapon"
- "my weapon fires but nothing appears" / "bullets don't hurt enemies"

Not for:
- Enemy AI deciding when to attack → `corgi-engine-enemies-and-ai` (it uses the same weapons)
- Health, invulnerability, contact damage outside weapons → `corgi-engine-health-and-damage`
- Inventory-based weapons and ammo items → see the `FeaturesWeapons` / `FeaturesInventory` demos (Inventory Engine)

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher.
- Install check: `System.Type.GetType("MoreMountains.CorgiEngine.ProjectileWeapon, MoreMountains.CorgiEngine") != null`. If false, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG.
- A character with a `CharacterHandleWeapon` ability (Autobuild adds it; see `corgi-engine-create-character`).
- Targets must have a `Health` component and be on a layer included in the damage's target layer mask.
- Save new weapon prefabs in the user's folder (for example `Assets/Game/Prefabs/Weapons/`).

## Quick start

Give the player the demo machine gun:

1. Set it as the character's initial weapon:
   ```csharp
   using UnityEditor;
   using UnityEngine;
   using MoreMountains.CorgiEngine;

   string characterPath = "Assets/Game/Prefabs/MyHero.prefab";
   Weapon gun = AssetDatabase.LoadAssetAtPath<GameObject>(
       "Assets/CorgiEngine/Demos/Minimal/Prefabs/Weapons/RegularWeapons/MinimalMachineGun.prefab").GetComponent<Weapon>();

   GameObject root = PrefabUtility.LoadPrefabContents(characterPath);
   var handleWeapon = root.GetComponent<CharacterHandleWeapon>() ?? root.AddComponent<CharacterHandleWeapon>();
   handleWeapon.InitialWeapon = gun;
   PrefabUtility.SaveAsPrefabAsset(root, characterPath);
   PrefabUtility.UnloadPrefabContents(root);
   ```
2. Make sure this character prefab is the one in the scene's `LevelManager.PlayerPrefabs`.
3. Enter Play mode, hold **E** (or the left mouse button).

Expected result: in Play mode the spawned player has a child `MinimalMachineGun` under its weapon attachment, `GetComponent<CharacterHandleWeapon>().CurrentWeapon` is not null, and holding **E** fires a stream of `MinimalMachineGunBullet` projectiles (the gun is `Auto`, `TimeBetweenUses` 0.2 s) that damage objects with `Health` on the `Enemies` layer.

## Workflows

### Workflow: Create a projectile weapon

**Goal:** a new gun prefab that shoots a projectile.

**Steps:**
1. Create a GameObject `MyBlaster` (optionally with a sprite child for visuals).
2. Add **Corgi Engine > Weapons > Projectile Weapon** (`ProjectileWeapon`).
3. Add an object pooler: `MMSimpleObjectPooler` (namespace `MoreMountains.Tools`). Set `GameObjectToPool` to a projectile prefab, `PoolSize` (default 20), `PoolCanExpand` (default true). Without a pooler the weapon shoots nothing. Use `MMMultipleObjectPooler` to fire several projectile types.
4. Set the firing settings on the weapon: `TriggerMode` (`SemiAuto` = one shot per press, `Auto` = fires while held; default `Auto`), `TimeBetweenUses` (default 1 s), `DelayBeforeUse` (0), `ProjectilesPerShot` (1), `Spread` (degrees per axis), `RandomSpread` (true), `UseBurstMode` / `BurstLength` / `BurstTimeBetweenShots`, `ProjectileSpawnOffset`.
5. Save as a prefab and assign it to a character's `CharacterHandleWeapon.InitialWeapon` (as in Quick start).

```csharp
using UnityEditor;
using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.CorgiEngine;

var go = new GameObject("MyBlaster");
var weapon = go.AddComponent<ProjectileWeapon>();
weapon.TriggerMode = Weapon.TriggerModes.SemiAuto;
weapon.TimeBetweenUses = 0.3f;
var pooler = go.AddComponent<MMSimpleObjectPooler>();
pooler.GameObjectToPool = AssetDatabase.LoadAssetAtPath<GameObject>(
    "Assets/CorgiEngine/Demos/Minimal/Prefabs/Weapons/Ammo/MinimalMachineGunBullet.prefab");
pooler.PoolSize = 10;
PrefabUtility.SaveAsPrefabAsset(go, "Assets/Game/Prefabs/Weapons/MyBlaster.prefab");
Object.DestroyImmediate(go);
```

For a shotgun: `ProjectilesPerShot = 3`, `Spread = new Vector3(0, 0, 15)`, `RandomSpread = false`, `TriggerMode = SemiAuto`. The demo `MinimalShotgun` is a ready example.

**Expected result:** the prefab exists with `ProjectileWeapon` and `MMSimpleObjectPooler` (`GameObjectToPool` set); in Play mode each press of **E** spawns one projectile.

### Workflow: Create a projectile

**Goal:** a bullet that flies and deals damage.

**Steps:**
1. Create a GameObject with a sprite and a `Collider2D` (for example `BoxCollider2D`).
2. Add **Corgi Engine > Weapons > Projectile** (`Projectile`). Key fields: `Speed` (200 by default; the demo bullet uses its own value), `Acceleration` (0), `Direction` (set by the weapon when `DirectionCanBeChangedBySpawner` is true), `LifeTime` (seconds before returning to the pool; 0 = never).
3. Add **Corgi Engine > Character > Damage > Damage On Touch** (`DamageOnTouch`). Set `TargetLayerMask` to what it should hurt (for example `Enemies` and `Platforms`), `MinDamageCaused` / `MaxDamageCaused`, and `DamageTakenEveryTime` or `DamageTakenDamageable` / `DamageTakenNonDamageable` so the bullet destroys itself on impact.
4. Add a `Health` to the projectile (low `InitialHealth`/`MaximumHealth`) so self-damage removes it; the demo bullet works this way. `DamageOnTouch` sets its collider to trigger automatically.
5. Use `BouncyProjectile` instead of `Projectile` for bouncing shots, or `ThrownObject` for gravity-affected grenades.

**Expected result:** shooting a target with `Health` on a target layer lowers its `CurrentHealth`; the bullet disappears on impact.

### Workflow: Create a melee weapon

**Goal:** a punch or sword swing that damages what's in front of the character.

**Steps:**
1. Create a GameObject `MyPunch`, add **Corgi Engine > Weapons > Melee Weapon** (`MeleeWeapon`).
2. Set: `TriggerMode = SemiAuto`, `MeleeDamageAreaMode = Generated`, `DamageAreaShape = Rectangle`, `AreaSize = (1,1)`, `AreaOffset = (1,0)` (in front of the character), `InitialDelay` (0) and `ActiveDuration` (default 1 s; 0.2 for a quick punch).
3. **Set `TargetLayerMask`** (it is empty by default, so nothing is hit): for example `Enemies` plus `Platforms` for destructible blocks.
   ```csharp
   var melee = go.AddComponent<MoreMountains.CorgiEngine.MeleeWeapon>();
   melee.TriggerMode = MoreMountains.CorgiEngine.Weapon.TriggerModes.SemiAuto;
   melee.ActiveDuration = 0.2f;
   melee.AreaOffset = new Vector2(1f, 0f);
   melee.TargetLayerMask = LayerMask.GetMask("Enemies", "Platforms");
   melee.MinDamageCaused = 10;
   ```
4. `MinDamageCaused` defaults to 10; `MaxDamageCaused` (default 0) is raised to `MinDamageCaused` if lower. `Knockback`, `KnockbackForce` (10, 2), `InvincibilityDuration` (0.5) control the hit reaction.
5. To use your own collider shape instead, set `MeleeDamageAreaMode = Existing` and assign a child `DamageOnTouch` to `ExistingDamageArea`.
6. Save as a prefab and set it as `InitialWeapon`.

**Expected result:** pressing **E** activates a damage area for `ActiveDuration` seconds; an enemy with `Health` inside it loses `MinDamageCaused` health.

### Workflow: Aim the weapon

**Goal:** shoot in directions other than straight ahead.

**Steps:**
1. Add **Corgi Engine > Weapons > Weapon Aim** (`WeaponAim`) to the weapon prefab, above the weapon component in the inspector (avoids a frame of wrong direction).
2. Set `AimControl`: `Off`, `PrimaryMovement` (aim with movement keys), `SecondaryMovement` (right stick; default), `Mouse`, or `Script` (call `SetCurrentAim(Vector3)` from code).
3. Set `RotationMode` (`Free`, `Strict4Directions`, `Strict8Directions`) and optionally `MinimumAngle` / `MaximumAngle`.
4. Weapon aim needs an orthographic camera for mouse aiming.

**Expected result:** with `AimControl = Mouse`, projectiles travel toward the mouse cursor.

### Workflow: Weapon pickups and switching

**Goal:** the player finds weapons in the level.

**Steps:**
1. Duplicate `Assets/CorgiEngine/Demos/Minimal/Prefabs/ItemPickers/RegularWeaponPickers/ItemMachineGun.prefab` into your folder, or build one: a GameObject with a trigger `Collider2D`, a sprite, and **Corgi Engine > Items > Pickable Weapon** (`PickableWeapon`).
2. Set `PickableWeapon.WeaponToGive` to the weapon prefab. `HandleWeaponID` (default 1) targets the primary `CharacterHandleWeapon`; 2 targets `CharacterHandleSecondaryWeapon`.
3. The character's `CharacterHandleWeapon.CanPickupWeapons` must be true (default).
4. From code, equip at any time: `character.FindAbility<CharacterHandleWeapon>().ChangeWeapon(weaponPrefab, weaponPrefab.name);` (pass `null` as the weapon to unequip).
5. Cycling through several weapons with the switch-weapon key (**T**) requires an inventory (`CharacterInventory` + Inventory Engine); see the `FeaturesWeapons` demo and `RectangleWithInventory` prefab.

**Expected result:** walking over the pickup equips the weapon: `CurrentWeapon.name` starts with the weapon prefab's name.

### Workflow: Magazines and reload

**Goal:** limited shots and reloading without an inventory.

**Steps:**
1. On the weapon: `MagazineBased = true`, `MagazineSize` (default 30), `AutoReload` (reload automatically when empty), `ReloadTime` (default 2 s), `AmmoConsumedPerShot` (1).
2. Reload input is **R** (`CharacterHandleWeapon.Reload()`).
3. For ammo drawn from an inventory, add a `WeaponAmmo` component and see the `FeaturesWeapons` demo (Inventory Engine).

**Expected result:** after `MagazineSize` shots the weapon stops firing until reloaded; `CurrentAmmoLoaded` returns to `MagazineSize` after reloading.

## Verification

- Weapon prefab: has a `Weapon`-derived component; projectile weapons also have an `MMObjectPooler` subclass with a non-null `GameObjectToPool`; melee weapons have a non-zero `TargetLayerMask`.
- Projectile prefab: has `Projectile` (or `BouncyProjectile`/`ThrownObject`), a `Collider2D`, and `DamageOnTouch` with a non-zero `TargetLayerMask`.
- Character prefab: `CharacterHandleWeapon.InitialWeapon` references the weapon prefab (when starting armed).
- Play mode: `LevelManager.Instance.Players[0].FindAbility<CharacterHandleWeapon>().CurrentWeapon != null`; after `ShootStart()` and a short wait, `CurrentWeapon.WeaponState.CurrentState` has left `WeaponIdle`, and a target `Health.CurrentHealth` placed in the line of fire decreases.
- The Console has no errors (in particular no missing pooler warnings).

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `CharacterHandleWeapon` | Ability | `InitialWeapon`, `WeaponAttachment`, `CanPickupWeapons`, `CurrentWeapon`, `ShootStart()`, `ShootStop()`, `Reload()`, `ChangeWeapon(Weapon, string, bool)` |
| `Weapon` | Base component | `TriggerMode`, `DelayBeforeUse`, `TimeBetweenUses`, burst, magazine, movement restrictions while in use, feedbacks, recoil, animation parameter names |
| `ProjectileWeapon` | Component | `ProjectilesPerShot`, `Spread`, `RandomSpread`, `ProjectileSpawnOffset`, `ObjectPooler` |
| `MeleeWeapon` | Component | `MeleeDamageAreaMode`, `DamageAreaShape`, `AreaSize`, `AreaOffset`, `InitialDelay`, `ActiveDuration`, `TargetLayerMask`, damage and knockback |
| `Projectile` / `BouncyProjectile` / `ThrownObject` | Components | Projectile movement (`Speed`, `Acceleration`, `Direction`, `LifeTime`) |
| `MMSimpleObjectPooler` (`MoreMountains.Tools`) | Component | `GameObjectToPool`, `PoolSize`, `PoolCanExpand` |
| `WeaponAim` | Component | `AimControl`, `RotationMode`, angle limits |
| `PickableWeapon` | Component | `WeaponToGive`, `HandleWeaponID` |
| Demo weapons | Prefabs | `Assets/CorgiEngine/Demos/Minimal/Prefabs/Weapons/RegularWeapons/` (MachineGun, Shotgun, RocketLauncher, GrenadeLauncher, HitscanGun, MeleeAttack, Sword, ChargeWeapon) |

Read `references/advanced-weapons.md` for combo weapons, charge weapons, hitscan, auto aim, recoil, weapon feedbacks and weapon animation parameters.

## Common issues

- **Pressing shoot does nothing** → No `CharacterHandleWeapon`, no `InitialWeapon`, or the weapon's `TimeBetweenUses`/`DelayBeforeUse` is very long → Check each.
- **Weapon "fires" but no projectile appears** → No object pooler on the weapon, or `GameObjectToPool` empty → Add `MMSimpleObjectPooler` and set it.
- **Projectiles pass through enemies without damage** → `DamageOnTouch.TargetLayerMask` doesn't include the enemy layer, or the enemy has no `Health` → Fix the mask; add `Health`.
- **Melee hits nothing** → `MeleeWeapon.TargetLayerMask` empty (default) → Set it.
- **Bullets hurt the shooter** → `Projectile.DamageOwner` true → Leave it false.
- **Weapon appears at the character's feet** → No `WeaponAttachment` set (the root is used) → Create a child hand transform and assign it; adjust `WeaponAttachmentOffset`.
- **Attack animation doesn't play** → The weapon's animation parameter names (for example `StartAnimationParameter`) don't exist in the character's Animator Controller → Add matching parameters.
- **Projectiles fly the wrong way for one frame when aiming** → `WeaponAim` below the weapon component → Move `WeaponAim` above it.

## Boundaries

- Weapons deal damage only through `DamageOnTouch`/`Health` (or hitscan); they don't use Unity physics collisions for damage.
- Weapon switching through a cycle of owned weapons and inventory ammo rely on the bundled Inventory Engine and are not covered here.
- IK for 3D characters (`WeaponIK`) requires a humanoid avatar with IK Pass enabled; see `TheHunt` demo soldiers.
- No built-in network replication of weapons.
