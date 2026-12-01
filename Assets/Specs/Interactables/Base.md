# Interactables Base

**Namespace:** `Assets.Scripts.Interactables.Base`

## Purpose

Contains reusable mechanics for held press, toggle, and progress accumulation. A concrete object can inherit a base mechanic and only be responsible for the visual reaction.

## Contents

- `Toggle` — toggleable `IsOn` state, `Toggled(bool)` event, `Enabled`, `Disabled`.
- `HoldButton` — `IsPressed` state with change events.
- `TimeHoldButton` — HoldButton descendant that accumulates `HoldDuration`.
- `ProgressHoldButton` — hold with a required duration, progress, completion, and cancellation.
- `IProgressInteractable` — progress interaction interface (`Progress`, `IsComplete`, `ProgressChanged`, `Completed`).

## Usage

Use `Toggle` when the action should flip an on/off state on interaction completion. Use `HoldButton` when the hold state matters. `TimeHoldButton` is suitable when the consumer needs the current hold duration. `ProgressHoldButton` is for actions that complete only after being held for the given time, with the UI showing progress.

Configure UnityEvents in the Inspector to call scene logic, or subscribe to the C# events from code.

## Implementation

All base types implement `IInteractable`. They provide template methods `OnBeginInteraction`, `OnUpdateInteraction`, `OnEndInteraction` that subclasses can override.

`Toggle` flips `IsOn` on `BeginInteraction` and raises both C# events and UnityEvents. `HoldButton` sets `IsPressed` on start and resets it on end. `ProgressHoldButton` increases `_currentHoldTime` by `deltaTime`, computes `Progress`, and when it reaches 1 sets `IsComplete`, raises `Completed`, and forces progress=1. If the interaction ends earlier, it resets progress and raises `_holdCanceled`.

## Important details

- `ProgressHoldButton.Progress` divides time by `_requiredHoldTime`; a value of 0 can cause incorrect arithmetic. The Inspector declares `[Min(0)]`, but correct operation requires a strictly positive value or explicit protection in code.
- `TimeHoldButton` accumulates duration but does not reset it in `OnEndInteraction`; a new interaction resets it in `OnBeginInteraction`.
- `Toggle` and `HoldButton` expose both UnityEvents and C# events at the same time; do not wire the same reaction through both unless necessary.
