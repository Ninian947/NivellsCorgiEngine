---
name: corgi-engine-health-and-damage
description: "Use this skill whenever things in a Corgi Engine game should take damage, die, heal, or hurt the player — e.g. 'add spikes that hurt the player', 'lava that kills instantly', 'give the player 3 hit points', 'let me jump on enemies to kill them', 'make this crate breakable', 'health bar over the boss', 'health pickup', 'invincible for a second after a hit', 'poison damage over time', 'damage something from code', 'my enemy doesn't die'. Covers Health, DamageOnTouch hazards, KillPlayerOnTouch, Stompable, knockback and invincibility, the Health API and events, health bars, healing, damage over time, damage types and resistances. Do NOT use for weapons and projectiles (see corgi-engine-weapons), enemy behaviour (see corgi-engine-enemies-and-ai) or checkpoints and respawn rules (see corgi-engine-create-level). When in doubt whether a damage or health request could involve the Corgi Engine, use this skill — Prerequisites shows how to confirm the asset is installed."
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

# Health and Damage in the Corgi Engine

The Corgi Engine's damage system has two halves: `Health` (on anything that can be hurt or destroyed — characters, crates, projectiles) and damage dealers, mainly `DamageOnTouch` (on hazards, enemies, melee areas, bullets), which damages any `Health` on its `TargetLayerMask` when their colliders overlap. When a player's health reaches zero, the `LevelManager` handles death and respawn. This skill lets an agent set up health, hazards, stomping, health bars, healing, and typed damage, and use the Health API from code.

## When to use this skill

- "add spikes / lava / saws that hurt the player"
- "this pit should kill instantly"
- "player should have 3 hearts / 100 HP"
- "jump on enemies to kill them" (Mario-style stomp)
- "make the crate breakable"
- "show a health bar above enemies / the boss"
- "health pickup", "regenerate health over time"
- "invincible after getting hit", "knockback is too strong"
- "poison / fire / ice damage and resistances"
- "damage or heal something from my script", "do something when the player dies"

Not for:
- Guns, swords and projectiles → `corgi-engine-weapons`
- Enemy AI behaviour → `corgi-engine-enemies-and-ai`
- Checkpoints, respawn delay, level bounds kill zone → `corgi-engine-create-level`
- Fall damage tuning → `CharacterFallDamage` in `corgi-engine-character-abilities`

## Prerequisites

- Corgi Engine 10.1 on Unity 6000.5.0f1 or higher.
- Install check: `System.Type.GetType("MoreMountains.CorgiEngine.Health, MoreMountains.CorgiEngine") != null`. If false, tell the user to install the Corgi Engine from https://assetstore.unity.com/packages/templates/systems/corgi-engine-2d-2-5d-platformer-26617?aid=1011lKhG.
- Damage happens through 2D trigger overlaps: both objects need a `Collider2D`, and damage dealers need their target's layer in their mask. The player is on layer `Player`, enemies on `Enemies` (Autobuild sets these).
- A scene with a `LevelManager` for player death and respawn (see `corgi-engine-create-level`).

## Quick start

Spikes that hurt and knock back the player:

1. Create the hazard:
   ```csharp
   using UnityEngine;
   using MoreMountains.CorgiEngine;

   var spikes = new GameObject("Spikes");
   spikes.transform.position = new Vector3(4f, -2f, 0f);
   var box = spikes.AddComponent<BoxCollider2D>();
   box.isTrigger = true;
   box.size = new Vector2(2f, 0.5f);
   var damage = spikes.AddComponent<DamageOnTouch>();
   damage.TargetLayerMask = LayerMask.GetMask("Player");
   damage.MinDamageCaused = 10f;          // default 10
   damage.MaxDamageCaused = 10f;          // default 10
   damage.DamageCausedKnockbackForce = new Vector2(10f, 2f);   // default (10, 2)
   damage.InvincibilityDuration = 0.5f;   // default 0.5 s of invincibility for the victim
   ```
   Add a `SpriteRenderer` with a spike sprite for visuals.
2. Enter Play mode and walk into the spikes.

Expected result: the player is knocked back and flickers; `LevelManager.Instance.Players[0].GetComponent<Health>().CurrentHealth` drops by 10; touching again within 0.5 s does nothing; at 0 health the player dies and respawns at the last checkpoint.

## Workflows

### Workflow: Configure Health

**Goal:** the right amount of health and death behaviour.

**Steps:** on the `Health` component (**Corgi Engine > Character > Core > Health**):
- `InitialHealth` and `MaximumHealth` (both default 10). For "3 hits", use 3 and damage dealers of 1.
- `Invulnerable` (permanent), `ImmuneToDamage`, `ImmuneToKnockback`.
- `FlickerSpriteOnHit` (true) and `FlickerColor`; `DamageFeedbacks` / `DeathFeedbacks` (MMFeedbacks played on hit / death).
- Death: `DestroyOnDeath` (true; for non-player objects), `DelayBeforeDestruction` (0), `CollisionsOffOnDeath` (true), `PointsWhenDestroyed` (adds points to the `GameManager`), `ApplyDeathForce` (true) + `DeathForce` (0, 10), `RespawnAtInitialLocation`.
- Destructible prop: add `Health` + a `Collider2D` to a crate (on a layer weapons target, such as `Platforms` or `Enemies`); it is destroyed at 0 health.

**Expected result:** `Health.CurrentHealth == InitialHealth` at start; behaviour on death matches the settings.

### Workflow: Contact damage and instant kill

**Goal:** hazards and enemies that hurt on touch.

**Steps:**
1. `DamageOnTouch` (**Corgi Engine > Character > Damage > Damage On Touch**) on any object with a `Collider2D` (it forces the collider to trigger). Key fields:
   - `TargetLayerMask` — what it damages (several layers allowed). Empty = nothing.
   - `MinDamageCaused` / `MaxDamageCaused` — random damage in that range.
   - `DamageCausedKnockbackType` (`SetForce`), `DamageCausedKnockbackForce` (10, 2), `DamageCausedKnockbackDirection`.
   - `InvincibilityDuration` (0.5) — victim's invincibility after the hit.
   - `DamageTakenEveryTime`, `DamageTakenDamageable`, `DamageTakenNonDamageable` — self-damage on hit (needs a `Health` on the dealer).
   - `RepeatDamageOverTime`, `AmountOfRepeats` (3), `DurationBetweenRepeats` (1) — damage over time (poison, burning).
   - `HitDamageableFeedback`, `HitNonDamageableFeedback` — MMFeedbacks on hit.
2. Enemies made with **AutoBuild AI Character** already have a `DamageOnTouch` targeting `Player`.
3. For instant death regardless of health (bottomless pits, crushers), use **Corgi Engine > Character > Damage > Kill Player on Touch** (`KillPlayerOnTouch`) on a trigger collider. It only affects `Player` characters. Falling below the level bounds also kills (see `corgi-engine-create-level`).

**Expected result:** touching the dealer reduces the target's `CurrentHealth` by the configured amount, or kills a player instantly with `KillPlayerOnTouch`.

### Workflow: Stomp enemies

**Goal:** jumping on an enemy's head damages it.

**Steps:**
1. On the enemy (which needs a `BoxCollider2D` and a `Health`, both required by the component), add **Corgi Engine > Character > Damage > Stompable** (`Stompable`).
2. **Set `DamagePerStomp`** — it defaults to 0, which does nothing. Set it to the enemy's `MaximumHealth` for a one-stomp kill.
3. `KnockbackForce` (0, 15) bounces the player up after a stomp; `ResetNumberOfJumpsOnStomp` restores the player's jumps; `PlayerMask` (default `Player`) is who can stomp.
4. To avoid hurting the player while stomping from above, keep the enemy's own `DamageOnTouch` but rely on the post-stomp invincibility, or shrink the `DamageOnTouch` area to the enemy's sides on a child collider.

**Expected result:** landing on the enemy reduces its `Health.CurrentHealth` by `DamagePerStomp` and bounces the player up.

### Workflow: Damage, heal and react from code

**Goal:** script-driven health changes and death reactions.

```csharp
using UnityEngine;
using MoreMountains.CorgiEngine;

Health health = target.GetComponent<Health>();

// 5 damage, instigated by this object, 0.5 s flicker, 0.5 s invincibility, hit from above
health.Damage(5f, this.gameObject, 0.5f, 0.5f, Vector3.down);

health.GetHealth(10f, this.gameObject);   // heal by 10 (clamped to MaximumHealth)
health.SetHealth(30f, this.gameObject);   // set to exactly 30
health.ResetHealthToMaxHealth();
health.Kill();
health.DamageDisabled();                  // temporary invulnerability on
health.DamageEnabled();

// react to hits and deaths
health.OnHit += () => Debug.Log("hit");
health.OnDeath += () => Debug.Log("dead");
```

Global events (implement `MoreMountains.Tools.MMEventListener<T>` and call `this.MMEventStartListening<T>()`): `HealthChangeEvent`, `HealthDeathEvent`, and `CorgiEngineEvent` with `CorgiEngineEventTypes.PlayerDeath` for the player.

**Expected result:** values change as called; `Health.LastDamage` holds the last damage amount.

### Workflow: Health bars

**Goal:** show health.

**Steps:**
1. **Player HUD:** the `UICamera` prefab's GUI shows Player1's health; `Health` on a `Player` character updates it automatically through `GUIManager`.
2. **Above an enemy or object:** add `MMHealthBar` (namespace `MoreMountains.Tools`) next to the `Health`. Defaults: `HealthBarType = Drawn` (drawn procedurally), `Size` (1, 0.2), `SortingLayerName` `"UI"`. Set `SortingLayerName` to a sorting layer drawn above your sprites (the project defines `Foreground` and `VisibleParticles`). Use `HealthBarType = Prefab` with `HealthBarPrefab` for a custom look.

**Expected result:** damaging the object shrinks its bar.

### Workflow: Healing pickups and regeneration

**Goal:** restore health.

**Steps:**
1. Pickup: a GameObject with a trigger `Collider2D` and **Corgi Engine > Items > Stimpack** (`Stimpack`, `HealthToGive` default 10). Example prefab: `Assets/CorgiEngine/Demos/Corgi2D/Prefabs/Items/stimpack.prefab`.
2. Regeneration: add **Corgi Engine > Character > Core > Health Auto Refill** (`HealthAutoRefill`) next to the `Health`. `RefillMode` (`Linear` with `HealthPerSecond`, or `Bursts` with `HealthPerBurst` 5 every `DurationBetweenBursts` 2 s), `CooldownAfterHit` (1 s).

**Expected result:** touching the stimpack raises `CurrentHealth` by 10 (up to `MaximumHealth`); with auto refill, health climbs after the cooldown.

### Workflow: Damage types and resistances

**Goal:** fire, ice, poison and the like, with per-character resistances.

**Steps:**
1. Create a type: **Assets > Create > MoreMountains > CorgiEngine > DamageType** (`DamageType` ScriptableObject).
2. On a `DamageOnTouch`, add entries to `TypedDamages` (each a damage type and amount, added on top of the base damage).
3. On the receiver: create a child with **Corgi Engine > Character > Health > Damage Resistance Processor**, assign it to `Health.TargetDamageResistanceProcessor`, and add children with **Corgi Engine > Character > Health > Damage Resistance**. On each resistance set `TypeResistance` (the damage type), `DamageModifierMode` (`Multiplier` with `DamageMultiplier` 0.25 by default, or flat reduction), and optional condition changes and feedbacks.
4. Working example: the `MinimalDamageTypes` demo scene and its `RetroCorgiDamageResistances` character.

**Expected result:** a fire hit on a character with a fire resistance multiplier of 0.25 removes a quarter of the fire damage it would otherwise take.

## Verification

- Every damage dealer: has a `Collider2D` with `isTrigger == true` and a `DamageOnTouch.TargetLayerMask.value != 0` (or is a `KillPlayerOnTouch`).
- Every damageable: has `Health` with `MaximumHealth > 0` and a `Collider2D`, on a layer included in the dealer's mask: `(dealer.TargetLayerMask.value & (1 << target.layer)) != 0`.
- `Stompable.DamagePerStomp > 0` wherever stomping is intended.
- Play mode: after calling `health.Damage(5f, null, 0f, 0f, Vector3.zero)` on a fresh target, `health.CurrentHealth == health.InitialHealth - 5`; a player killed with `Kill()` triggers a respawn after `LevelManager.Instance.RespawnDelay` seconds.
- The Console has no errors.

## API quick reference

| Entry point | Type | What it does |
|---|---|---|
| `Health` | Component | `CurrentHealth`, `InitialHealth`, `MaximumHealth`, `Invulnerable`, `ImmuneToKnockback`, death settings, `MasterHealth`, `TargetDamageResistanceProcessor` |
| `Health.Damage(float damage, GameObject instigator, float flickerDuration, float invincibilityDuration, Vector3 damageDirection, List<TypedDamage> typedDamages = null)` | Method | Applies damage |
| `Health.GetHealth(float, GameObject)` / `SetHealth(float, GameObject)` / `ResetHealthToMaxHealth()` / `Kill()` / `Revive()` | Methods | Heal, set, kill, revive |
| `Health.OnHit`, `OnDeath`, `OnRevive` | Delegates | Per-object reactions |
| `HealthChangeEvent`, `HealthDeathEvent` | Events | Global health events |
| `DamageOnTouch` | Component | Contact damage, knockback, invincibility, damage over time, typed damage, self-damage |
| `KillPlayerOnTouch` | Component | Kills player characters on contact |
| `Stompable` | Component | Damage when jumped on (`DamagePerStomp`) |
| `MMHealthBar` (`MoreMountains.Tools`) | Component | World-space health bar |
| `Stimpack`, `HealthAutoRefill` | Components | Healing pickup, regeneration |
| `DamageType`, `DamageResistanceProcessor`, `DamageResistance` | Asset / components | Typed damage and resistances |

## Common issues

- **Hazard doesn't hurt** → `TargetLayerMask` doesn't include the target's layer, or the target has no `Health` → Fix the mask; add `Health`.
- **Hazard hurts once then never again** → Victim stays inside and `InvincibilityDuration` plus `ApplyDamageOnTriggerStay` decide repeats → Keep `ApplyDamageOnTriggerStay` true (default) for continuous damage.
- **Enemy never dies when stomped** → `DamagePerStomp` is 0 (default) → Set it.
- **Player dies instantly on any hit** → Player `MaximumHealth` lower than the hazard's damage → Raise health or lower damage.
- **Object disappears on death but should stay** → `DestroyOnDeath` true → Set false (and handle visuals with `DeathFeedbacks`).
- **Health bar hidden behind sprites** → `SortingLayerName` sorts below the art → Use a sorting layer drawn on top.
- **Knockback launches the player too far** → `DamageCausedKnockbackForce` too high, or `KnockbackStyles.AddForce` stacking → Lower the force or use `SetForce`.

## Boundaries

- Damage detection is trigger-based on 2D colliders; 3D colliders are not used for damage.
- `KillPlayerOnTouch` only affects `Player` characters; use `DamageOnTouch` with a high damage value for enemies.
- Lives and game over are handled by the `GameManager` (`MaximumLives`, `CurrentLives`) and shown in the `RetroAdventure` demos; not covered here.
- Saving health between scenes requires `CharacterPersistence` or your own save logic.
