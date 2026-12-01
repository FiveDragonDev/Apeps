# Root utilities

**Namespace:** `Assets.Scripts`

## Purpose

Top-level components not assigned to a separate subsystem.

## Contents

- `VelocityTracker` — a component for estimating Transform linear and angular velocity.

## Usage

Add `VelocityTracker` to the object whose velocity needs to be estimated. Use `LinearVelocity`, `AngularVelocity`, and `GetAngularVelocity(currentRotation)` to read the estimated values.

## Implementation

The component compares position and rotation between updates and computes the corresponding velocities. Accuracy details depend on the measurement interval and the chosen Unity callback.

## Limitations

- Transform derivatives are sensitive to update frequency and teleports.
- For a physical Rigidbody, it is preferable to account for the fixed timestep and Rigidbody physical velocity when accurate physical estimation is required.
