# Interactables Implementation

**Namespace:** `Assets.Scripts.Interactables.Implementation`

## Purpose

Contains concrete gameplay interactive objects built on the base mechanics from `Interactables.Base`.

## Contents and behavior

- `Door : Toggle` — rotates the door Transform between closed and open angles with speed/lerp constraints.
- `PhysicsBasedDoor : Toggle` — links the Toggle state to a physical door via `HingeJoint`.
- `Lever : Toggle` — visually rotates the lever between min/max angles.
- `Button : HoldButton` — physically/visually presses the button in while held and releases it back.
- `Jackbox : ProgressHoldButton` — opens the lid after the hold completes.
- `PhysicsBasedDoor`, `Door`, `Lever`, `Button`, `Jackbox` — concrete components to place on gameplay objects.

## Usage

Add the desired component to a scene object, assign the Transform/Joint references, and configure the axis, angles, depth, smoothing time, and other parameters in the Inspector. The object must be reachable as `IInteractable` for `PlayerInteractionController` — directly or through `InteractionProvider`.

For `Door` and `Lever`, the axis and angles are specified. For `Button`, assign the moving part Transform, the axis, and the press depth. For `Jackbox`, assign the lid and the open angle; the hold duration is set through the inherited `_requiredHoldTime`.

## Implementation

The classes inherit the base state and mostly implement only the visual/physical representation. Smooth motion uses `Mathf.SmoothDamp`, `Mathf.SmoothDampAngle`, or a physical `HingeJoint`. The source of truth for state is the base `IsOn`, `IsPressed`, `IsComplete`.

## Limitations

- All Transform/Joint references must be assigned; some implementations are not protected against null.
- `PhysicsBasedDoor` requires a correctly configured HingeJoint in the scene.
- The angle, axis, and local coordinate system must match the prefab's orientation.
