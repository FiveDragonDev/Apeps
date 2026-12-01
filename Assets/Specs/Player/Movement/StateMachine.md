# Movement State Machine

**Namespace:** `Assets.Scripts.Player.Movement.StateMachine`  
**Implementation namespace:** `Assets.Scripts.Player.Movement.StateMachine.Implementation`

## Purpose

Manages the player's movement modes and transitions between them. Instead of a set of unrelated conditions, the logic of each mode is concentrated in a separate state class.

## Contents

- `MovementStateMachine` — registers states, selects the initial one, and performs updates.
- `PlayerMovementState` — base state class with `Setup`, `Enter`, `Update`, `FixedUpdate`, `Exit`.
- `MovementTransition` — a pair of "next state + Predicate<MovementContext>".
- `GroundedState` — movement on the surface, jump and crouch request.
- `AirborneState` — movement in the air; transitions to Grounded when `Context.IsGrounded`.
- `CrouchState` — crouching and stand-up request/cancel.

## Usage

States are registered in `MovementStateMachine`; then the machine initializes them and obtains the initial state. A new state should inherit from `PlayerMovementState`, declare transitions in `Setup()` via `AddTransitionTo<T>(predicate)`, and implement the required lifecycle methods.

Movement parameters and sensors are available through `Context`. External systems should preferably interact with the controller/context rather than switching internal states directly.

## Implementation

`PlayerMovementState.Initialize` saves references to the machine and its `MovementContext`, then calls `Setup`. `AddTransitionTo<T>` adds a transition only if the machine has already registered the target state type.

`MovementStateMachine` stores states by type, calls `Update` and `FixedUpdate` of the current state, and evaluates its transitions. `MovementTransition.Evaluate` runs the predicate on the current context.

The states split logic by physical mode: `GroundedState`, `AirborneState`, `CrouchState`. Physics uses `FixedUpdate`; logic that requires per-frame updates uses `Update`.

## Limitations and recommendations

- All target states must be registered before the states are initialized, otherwise `AddTransitionTo<T>` will not add the transition.
- Calling `SetInitialState<T>` requires a registered type.
- When adding a new state, verify transition completeness, including mode exit and the priority of competing conditions.
- In `CrounchState.cs` the file name contains a typo; the class is named `CrouchState`.
