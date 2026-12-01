# Player Interaction

**Namespace:** `Assets.Scripts.Player.Interaction`

## Purpose

Finds the object the player is looking at, notifies the UI about hovering, and passes the interaction button hold to the found `IInteractable`.

## Contents

- `InteractionTarget` — target snapshot: the interaction interface, Collider, hit point, and normal.
- `PlayerInteractionController` — target search, hover state management, and active interaction lifecycle.

## Usage

1. Add a component implementing `IInteractable` (or an `InteractionProvider`) to the interaction object.
2. Make sure the object's Collider is in `_interactionLayer`.
3. Assign `_sender` (usually the point/camera from which the ray is cast).
4. Configure `_maxInteractionDistance` and `_interactionRadius`.
5. Pass `IInteractionInput` through `Initialize`.
6. Subscribe the UI or other systems to `HoverStarted`, `HoverChanged`, `HoverEnded`, `InteractionStarted`, `InteractionEnded`.

When `Interact(true)` is pressed, the controller starts interacting with the currently hovered target; `Interact(false)` ends it. While the interaction is held, `UpdateInteraction(deltaTime)` is called every frame.

## Implementation

Each `Update` calls `UpdateHover` and `UpdateInteraction`. `TryGetInteractable` performs `Physics.SphereCast` from `_sender.position` in the direction of `_sender.forward`. A target is accepted if an `IInteractable` component is found on the object with the Collider.

When the target changes, the active interaction ends. When the target is lost, `EndInteraction` is also called. `OnDisable` unsubscribes from input and ends the active interaction.

## Limitations and notes

- `TryGetComponent<IInteractable>` searches for the interface on the GameObject the Collider belongs to; a component on the parent is not automatically found.
- The controller locks in the active target at the moment of the press. When hovering over a different target, the current interaction ends.
- `SphereCast` uses the given LayerMask; verify its compatibility with the Colliders of interactive objects.
