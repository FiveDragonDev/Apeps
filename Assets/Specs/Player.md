# Player

**Namespace:** `Assets.Scripts.Player`

## Purpose

Root player module. Contains the coordinator component `PlayerController` and the physical body component `PlayerBody`. Camera, input, movement, interaction and weapon subsystems are placed in separate namespaces.

## Contents

- `PlayerController` — receives input interface implementations and initializes the dependent controllers.
- `PlayerBody` — provides operations on the Rigidbody and CapsuleCollider: yaw rotation and capsule height change.

## Usage

1. Place `PlayerController` and the required child controllers on the player object or its hierarchy.
2. Make sure `PlayerBody` has a `Rigidbody` (this is ensured by `[RequireComponent]`) and an assigned `CapsuleCollider`.
3. Configure the references to subsystems in the Inspector according to the serialized fields of `PlayerController`.
4. Input subsystem initialization is performed by the root controller; do not independently create parallel input sources.

`PlayerBody.SetYaw` is intended for physical rotation via `Rigidbody.MoveRotation`. `SetHeight` changes `CapsuleCollider.height` and vertically centers the capsule at `height / 2`.

## Implementation

`PlayerBody` caches the Rigidbody in `Start`. The `Yaw` property reads the local Y angle of the Transform, and `Height` returns the collider height (or 0 if the reference is missing).

`PlayerController` is a composition point: it receives the `ICameraInput`, `IMovementInput`, `IInteractionInput`, `IWeaponInput` interfaces from `PlayerInputHandler` and calls `Initialize` on the corresponding subsystems. The exact lifecycle and serialized references should be verified against the specific version of `PlayerController.cs`.

## Limitations and notes

- `PlayerBody` expects a Rigidbody and, for height changes, a valid CapsuleCollider reference.
- In `PlayerBody` the Rigidbody is cached in `Start`, so calling `SetYaw` before `Start` is unsafe.
