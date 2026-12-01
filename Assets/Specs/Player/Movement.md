# Player Movement

**Namespace:** `Assets.Scripts.Player.Movement`

## Purpose

Physical movement subsystem. Separates the computation of desired velocity from the actual write to the Rigidbody velocity, and uses a context, configuration and sensors.

## Contents

- `PlayerMovementController` — subsystem facade/coordinator.
- `MovementContext` — shared state and dependencies available to the state machine states.
- `MovementMotor` — velocity/acceleration computation and application.
- `MovementConfig` — serializable parameters for walking, sprinting, crouching, slopes, jumping and air movement.

## Usage

1. Add the movement controller to the player and assign the Rigidbody, `PlayerBody`, sensors, and settings required by its fields.
2. Fill in `MovementConfig`: `StandingHeight`, `WalkSpeed`, `SprintSpeed`, `GroundedAcceleration`, `CrouchHeight`, `CrouchSpeed`, `SlopeAngle`, `SlideSpeed`, `SlideAcceleration`, `JumpImpulse`, `AirControl`, `AirAcceleration`, `Gravity`, `MaxFallSpeed`.
3. Initialize the controller with an `IMovementInput` implementation.
4. Verify physics layers and sensor geometry: incorrect ground/head check settings affect state transitions.

## Implementation

`MovementMotor` stores the base velocity `_velocity` and the additional platform movement velocity `_movementVelocity` separately. `FullVelocity` is their sum. `ReadFromRigidbody` synchronizes the base velocity with the current Rigidbody velocity, subtracting platform movement; `ApplyToRigidbody` writes the result to `Rigidbody.linearVelocity`.

`Accelerate` and `AccelerateHorizontal` limit the velocity change by the given acceleration and `deltaTime`; `AddImpulse` accounts for the Rigidbody mass. `MovementConfig` is a plain `[Serializable]` class, not a ScriptableObject.

## Limitations and notes

- `MovementMotor` uses `Rigidbody.linearVelocity` (the API of recent Unity versions; compatibility depends on the Unity project version).
- The default values in `MovementConfig` in the sources are mostly 1 and are starting placeholders rather than balanced gameplay settings.
- Correct movement on moving platforms requires consistent operation of the sensor's `PlatformVelocity` and the motor's `_movementVelocity`.
