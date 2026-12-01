# UI

**Namespace:** `Assets.Scripts.UI`

## Purpose

General behavior for UI elements not tied to a specific UI type.

## Contents

- `FadeBehaviour` — smooth show/hide via `CanvasGroup.alpha`.

## Usage

Add a `CanvasGroup` to the UI object and assign it to `_canvasGroup`. Call `Show()` and `Hide()` from controllers. The class can be inherited if the UI element needs custom behavior when visibility changes.

## Implementation

`Awake` calls `Hide`. In `Update`, alpha moves toward 1 or 0 using `Mathf.MoveTowards` and `_alphaSmoothTime`. The `Visible` flag sets the target state, not the instantaneous transparency.

## Limitations

- `_alphaSmoothTime` must be strictly greater than zero: at zero, division by zero is possible.
- The class changes alpha but does not disable the GameObject or block raycasts by itself.
