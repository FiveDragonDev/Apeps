# Weapons View

**Namespace:** `Assets.Scripts.Weapons`

## Purpose

Visual representation of weapon events. `Gun` is responsible for gameplay mechanics, while `GunView` is responsible for fire and hit effects.

## Contents

- `GunView` — subscribes to `Gun.Fired` and `Gun.Hit`, plays ParticleSystem and spawns a decal.

## Usage

Assign the `_gun` reference, `_firepoint`, ParticleSystem, LineRenderer, and decal prefab. The component must be active to receive weapon events.

## Implementation

On `OnEnable` it subscribes to Gun events; on `OnDisable` it unsubscribes. On each `Update` the LineRenderer receives the aim line endpoint: first the far point at FireRange, then, if an obstacle exists, it is replaced by the Raycast hit point. On `Fired` the particles are played; on `Hit` a decal is created at the hit point, oriented by the normal, and parented to the Collider.

## Limitations

- `_gun` is used without a null check in the subscription and in Definition access; assignment is mandatory.
- `LineRenderer` must have at least two positions.
- The decal becomes a child of the Collider object; this lets it follow the moving surface.
