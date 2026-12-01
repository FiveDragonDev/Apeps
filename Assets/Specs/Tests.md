# Tests / Samples

**Namespace:** `Assets.Scripts.Tests`

## Purpose

Contains auxiliary demo components that are not part of the main runtime modules.

## Contents

- `MovingPlatform` — moves the platform along a waypoint array with loop, corner rounding, max speed, and acceleration parameters.
- `RandomColorChanger` — assigns a random color to a MeshRenderer.

## Usage

Use in test scenes to verify player behavior on a moving platform and simple visual reactions. Do not treat these components as part of the stable gameplay API without a separate decision.

## Implementation

`MovingPlatform` uses an array of Transform points and parameters for building/traversing the path. `RandomColorChanger.ChangeToRandomColor` changes the material color of the assigned MeshRenderer.

## Limitations

- The namespace is called Tests, so the components should be considered test/demo.
