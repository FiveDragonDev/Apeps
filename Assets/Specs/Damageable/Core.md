# Damageable Core

**Namespace:** `Assets.Scripts.Damageable`

## Purpose

Shared contract and data structures for passing damage from a source (e.g. a weapon) to objects capable of receiving it.

## Contents

- `IDamageable` — contract for receiving `Damage`.
- `HitType` — impact categories: None, Sharp, Blunt, Tear, Penetrating.
- `Damage` — incoming damage packet with impact type, velocity vector, mass, and cross-sectional area; kinetic energy is computed from mass and velocity.
- `TakenDamage` — result/notification with impact type and energy.
- `Target` — a simple damage receiver that raises an event and UnityEvent.

## Usage

A damage-receiving component implements `IDamageable.TakeDamage(Damage)`. A weapon can find the interface on a Collider and pass the `Damage` struct. Subscribers to `DamageTaken` use `TakenDamage` to react in UI, sound, destruction, or statistics.

## Implementation

`Damage` is an immutable struct. The constructor clamps mass and cross-sectional area from below with `Mathf.Epsilon`, then computes `0.5 * mass * velocity.sqrMagnitude`. `Target` ignores energy below epsilon and broadcasts the event through a C# event and a UnityEvent.

## Limitations

- `HitType` is declared as an enum with bit values, but `[Flags]` is commented out; it should not automatically be treated as supporting combinations.
- Units in the comments: energy J, velocity m/s, mass kg, cross-section mm².
- `IDamageable` and the `Target` implementation do not define a universal health/death model; they are only a receive-and-notify contract.
