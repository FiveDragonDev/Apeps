# Player Input

**Namespace:** `Assets.Scripts.Player.Input`

## Purpose

Adapter between the Unity Input System and the game subsystems. The module's job is to hide `InputAction` from the player controllers and provide them with small interfaces exposing states and events.

## Contents

- `CameraActions`, `InteractionActions`, `MovementActions`, `WeaponActions` — serializable groups of `InputActionReference`.
- `ICameraInput` / `CameraInput` — current Look value.
- `IInteractionInput` / `InteractionInput` — `Interact(bool)` event.
- `IMovementInput` / `MovementInput` — Move, Sprint, and Jump/Crouch events.
- `IWeaponInput` / `WeaponInput` — `Fire(bool)` event.
- `InputHoldBinding`, `InputPressBinding`, `InputValueBinding<T>` — internal adapters for InputAction subscriptions.
- `PlayerInputHandler` — links action references to contexts and manages Enable/Disable.

## Usage

1. Create/configure Input Actions in the Unity Input System.
2. Assign the corresponding `InputActionReference` values to the serializable action groups on `PlayerInputHandler`.
3. Pass the resulting contexts to the subsystems through interfaces: the camera receives `ICameraInput`, movement receives `IMovementInput`, interaction receives `IInteractionInput`, weapons receive `IWeaponInput`.
4. When the object is disabled, the handler unsubscribes and disables the actions.

Controllers do not need to know which key or device triggered an action. They work with semantic signals: "movement", "jump", "interaction hold", "fire".

## Implementation

`InputHoldBinding` subscribes to `started` and `canceled`, passing `true/false`. `InputPressBinding` reacts to `started` with a one-shot callback. `InputValueBinding<T>` reads a typed value on `performed` and sends the cancel value on `canceled`.

`PlayerInputHandler.Awake` creates the binding objects and connects them to the context methods. `OnEnable` enables the bindings; `OnDisable` removes handlers and disables the InputAction. The contexts expose public interfaces, while the state-changing methods have `internal` access.

## Important notes

- Jump and Crouch are press events, not held bool states.
- Sprint and Interact/Fire are held values/events with `true` on start and `false` on cancel.
- Look and Move are values; on cancel they reset to `Vector2.zero`.
- A single `InputAction` should not be carelessly shared across multiple independent binding objects that each enable/disable it: its lifecycle must have a single owner.
- Verify that `PlayerController` initializes the subscribers before gameplay input starts.
