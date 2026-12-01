# Weapons Base

**Namespace:** `Assets.Scripts.Weapons.Base`

## Purpose

Implements the base firearm mechanics: fire mode, rate, magazine/chamber, shot, and hit event.

## Contents

- `Ammo` — readonly struct for ammunition; currently it contains no fields or data.
- `FireType` — `Auto`, `SemiAuto`, `BoltAction`.
- `ShotHit` — hit data: Ammo, Point, Normal, Collider.
- `Gun` — weapon MonoBehaviour with `Fired`, `Hit`, `MagazineChanged` events.

## Usage

Assign `GunDefinition` and `_firepoint` in the Inspector. Connect a magazine via `TryAttachMagazine` and control press/release via `OnTriggerPressed`/`OnTriggerReleased`. Subscribers can react to `Fired`, `Hit`, and `MagazineChanged`.

`TryAttachMagazine` rejects null and repeat attachment, then tries to load a round into the chamber. `TryDetachMagazine` returns the current container. `TryClearChamber` extracts the round and, for Auto/SemiAuto, tries to automatically load the next one.

## Implementation

For Auto, `Update` attempts to fire while the trigger is held. `OnTriggerPressed` always makes an immediate attempt. The rate is limited by `_nextFireTime` and `Definition.FireRate`.

`Fire` performs a Raycast from the firepoint over `Definition.FireRange`. On hit, it searches the Collider for `IDamageable` and passes `Damage` to it; then it raises `Hit`. The `Fired` event is raised after hit processing, even if the Raycast found no target.

## Limitations and important notes

- `Ammo` is currently an empty type: there is no caliber, mass, ammo type, or other property.
- `GunDefinition.KineticEnergy` is marked in the source as test-only. In `Gun.Fire` it is used when creating damage.
- `Damage` computes energy from mass and velocity; the call in `Gun` passes `Vector3.forward` as the velocity, and `KineticEnergy` from the Definition is effectively used as the `projectileMass` constructor argument. This looks like a dimensional/parameter inconsistency and needs the author's review.
- When `FireRate == 0`, the expression `1f / FireRate` is problematic; the Definition declares `[Min(0.01f)]`, but there is no runtime validation.
- `BoltAction` has no separate manual bolt-cycling mechanism in the current code; it differs only in that `TryClearChamber` does not automatically feed a new round.
