# Advanced weapons (Corgi Engine 10.1)

Read this when the user asks for combos, charge shots, instant-hit (hitscan) weapons, auto aim, recoil, weapon feedbacks, or weapon animations. All classes are in `MoreMountains.CorgiEngine`, in `Assets/CorgiEngine/Common/Scripts/Agents/Weapons/`.

## Combo weapons

- Put several `Weapon` components (for example three `MeleeWeapon`s) on one GameObject, then add **Corgi Engine > Weapons > Combo Weapon** (`ComboWeapon`).
- Each press triggers the next weapon in component order.
- `DroppableCombo` (default true): if more than `DropComboDelay` seconds (default 0.5) pass between attacks, the combo restarts at the first weapon.
- `ComboInProgressAnimationParameter` (default `"ComboInProgress"`) is sent to the animator.
- Example: `RetroComboSword` prefab (Retro demos).

## Charge weapons

- Add **Corgi Engine > Weapons > Charge Weapon** (`ChargeWeapon`, itself a `Weapon`) and fill `Weapons`, a list of `ChargeWeaponStep`: `TargetWeapon`, `ChargeDuration` (default 1 s), `TriggerIfChargeInterrupted` (default true), `FlipWhenChargeWeaponFlips`, and charge start / interrupted / complete feedbacks.
- `ReleaseMode` (default `OnInputRelease`) decides when the reached step fires; `AllowInitialShotOnPress` (default true) fires the first step immediately on press.
- Example: `Assets/CorgiEngine/Demos/Minimal/Prefabs/Weapons/RegularWeapons/MinimalChargeWeapon.prefab`.

## Hitscan weapons

- `HitscanWeapon` damages instantly along a ray: `HitscanTargetLayers` (set it, it starts empty), `HitscanMaxDistance` (100), `MinDamageCaused` / `MaxDamageCaused` (5), `DamageCausedInvincibilityDuration` (0.2), `Spread`, `DamageableImpactParticles`, `NonDamageableImpactParticles`.
- Example: `MinimalHitscanGun.prefab`, pickable in the `FeaturesWeapons` demo.

## Auto aim

- Add **Corgi Engine > Weapons > Weapon Auto Aim** (`WeaponAutoAim`) to a weapon that also has a `WeaponAim`.
- `TargetsMask` (default `Enemies`), `ObstacleMask` (default platforms), `ScanRadius` (15), `DurationBetweenScans` (1 s), `RotationMode`.
- An `AimMarker` object can be assigned to show the current target.

## Recoil

On any `Weapon`: `ApplyRecoilOnUse`, `ApplyRecoilOnHitDamageable`, `ApplyRecoilOnHitNonDamageable`, `ApplyRecoilOnMiss`, `ApplyRecoilOnKill`, each with a `WeaponRecoilProperties` (`RecoilForceGrounded` 10, `RecoilForceAirborne` 10, `RecoilAngleModifier`, `DirectionMultiplier`, `RecoilStyle` `AddForce`, `Delay`, `RecoilFeedback`). Projectile weapons don't offer Miss.

## Feedbacks

`Weapon` exposes `MMFeedbacks` slots: `WeaponStartMMFeedback`, `WeaponUsedMMFeedback`, `WeaponStopMMFeedback`, `WeaponReloadMMFeedback`, `WeaponReloadNeededMMFeedback`, `WeaponOnHitFeedback`, `WeaponOnMissFeedback`, `WeaponOnHitDamageableFeedback`, `WeaponOnHitNonDamageableFeedback`, `WeaponOnKillFeedback`. Create one child object per feedback with an `MMF_Player` (from the bundled MMFeedbacks) and drag it into the slot.

## Movement while attacking

On `Weapon`: `ModifyMovementWhileAttacking` + `MovementMultiplier`, `PreventHorizontalGroundMovementWhileInUse`, `PreventHorizontalAirMovementWhileInUse`, `DisableGravityWhileInUse`, `PreventFlipWhileInUse`, `SetForceWhileInUse` + `ForceWhileInUse`.

## Animation parameters

Weapons send parameters whose **names you choose** on the weapon (leave empty to skip): `EquippedAnimationParameter`, `IdleAnimationParameter`, `StartAnimationParameter`, `DelayBeforeUseAnimationParameter`, `SingleUseAnimationParameter`, `UseAnimationParameter`, `DelayBetweenUsesAnimationParameter`, `InCooldownAnimationParameter`, `StopAnimationParameter`, `ReloadStartAnimationParameter`, `ReloadAnimationParameter`, `ReloadStopAnimationParameter`, `WeaponAngleAnimationParameter`, `WeaponAngleRelativeAnimationParameter`.

They are sent to the owner character's animator (when `CharacterHandleWeapon.AutomaticallyBindAnimator` is true, the default) and to any animators listed in the weapon's `Animators`. Each name must also exist in the Animator Controller with the right type: the angle parameters are **Float**, all the others are **Bool**. A parameter that is missing or has another type is skipped. Example: add a Bool `PunchStart`, set `StartAnimationParameter = "PunchStart"`, and add a transition into the punch state when `PunchStart` is true.
