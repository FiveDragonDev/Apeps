# Movement Sensors

**Namespace:** `Assets.Scripts.Player.Movement.Sensors`

## Purpose

Isolate physics environment checks from movement logic. The state machine uses the sensor results without performing all physics queries itself.

## Contents

- `IMovementSensor` — sensor information interface.
- `PlayerMovementSensor` — aggregates ground/head checks, surface normal, and platform data.
- `ObstacleChecker` — performs an obstacle check with the given parameters.

## Usage

Place `ObstacleChecker` at the required points of the player hierarchy and assign the CapsuleCollider, direction, offset, distance, and LayerMask. In `PlayerMovementSensor`, assign the ground checker and head checker.

The ground checker is used to determine support and surface normal. The head checker is needed to check whether the player can stand up (`CanStand`). `IsOnTooSteepSlope(angle)` determines whether the surface angle exceeds the allowed value.

## Implementation

`PlayerMovementSensor` aggregates data from two `ObstacleChecker` components. `IsOnSurface` depends on the ground check; `GroundNormal` returns the normal of the found surface or `Vector3.up`; `CanStand` is true when the head checker detects no obstacle. `Platform` and `PlatformVelocity` are also provided.

`ObstacleChecker` stores the check result: `HasObstacle`, `ObstacleNormal`, `HitCollider`. The concrete query and update frequency are defined by the component itself.

## Limitations

- The default LayerMask `~0` means all layers; in a scene it should usually be restricted.
- Incorrect offset/direction/check distance produce false results.
- `CanStand` depends on the presence of the head checker: if the reference is missing, the property returns false.
