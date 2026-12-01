# Interaction UI

**Namespace:** `Assets.Scripts.UI.Interactions`

## Purpose

Shows the player feedback when hovering over interactive objects and during held interactions.

## Contents

- `InteractionUIController` — links `PlayerInteractionController` with UI elements.
- `InteractionProgressView` — displays progress, color, and bar visibility; inherits from `FadeBehaviour`.

## Usage

Assign to `InteractionUIController` the reference to `PlayerInteractionController`, the `InteractionProgressView`, and the crosshair `FadeBehaviour`. For `InteractionProgressView`, assign the Image, the progress gradient, and the completion color. The progress-interactive object must implement `IProgressInteractable`.

## Implementation

`InteractionUIController` subscribes to the controller's hover/interaction events and manages the crosshair/progress view display. `InteractionProgressView.SetProgress` sets `Image.fillAmount`; while progress is below 1, the color is taken from the Gradient; on completion `_completeColor` is set.

## Limitations

- All serialized references must be assigned.
- `SetProgress` assumes a correct progress value in the 0..1 range; `fillAmount` itself clamps the visual fill in Unity, but the color gradient should preferably be fed a normalized value.
