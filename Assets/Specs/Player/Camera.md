# Player Camera

**Namespace:** `Assets.Scripts.Player.Camera`

## Purpose

Player camera subsystem. Separates view control from camera visual effects.

## Contents

- `PlayerFirstPersonCameraController` — first-person camera controller.
- `PlayerCameraEffectsController` — separate camera effects controller.

## Usage

Place the components in the player hierarchy and assign the required Transform/Camera references in the Inspector. The view controller should receive `ICameraInput` through the player composition mechanism (`Initialize`). Camera effects should remain a separate responsibility: they must not become a source of user input handling.

## Implementation

Both classes live in a separate namespace, which keeps view handling and secondary visual reactions from being mixed. `ICameraInput` is implemented in `Assets.Scripts.Player.Input` as an interface with the current `Look` value of type `Vector2`; the concrete camera reads this value.

## Limitations

Therefore the concrete dependencies, effect curves, angle limits, and update order must be verified in the Unity Inspector and the full body of the corresponding scripts. Do not assume that a specific set of effects exists solely based on a class name.
