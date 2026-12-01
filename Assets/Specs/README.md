# Project Module Specification

## Contents

| Namespace / module | Document | Purpose |
|---|---|---|
| `Assets.Scripts.Player` | [Player.md](Player.md) | Player assembly and representation |
| `Assets.Scripts.Player.Camera` | [Player/Camera.md](Player/Camera.md) | Camera and camera effects |
| `Assets.Scripts.Player.Input` | [Player/Input.md](Player/Input.md) | Unity Input System adaptation |
| `Assets.Scripts.Player.Movement` | [Player/Movement.md](Player/Movement.md) | Physical player movement |
| `Assets.Scripts.Player.Movement.StateMachine` | [Player/Movement/StateMachine.md](Player/Movement/StateMachine.md) | Movement state machine |
| `Assets.Scripts.Player.Movement.Sensors` | [Player/Movement/Sensors.md](Player/Movement/Sensors.md) | Ground, ceiling and platform checks |
| `Assets.Scripts.Player.Interaction` | [Player/Interaction.md](Player/Interaction.md) | Finding and executing interactions |
| `Assets.Scripts.Player.Weapons` | [Player/Weapons.md](Player/Weapons.md) | Linking player input to weapons |
| `Assets.Scripts.Interactables.Core` | [Interactables/Core.md](Interactables/Core.md) | Interactable contract and adapter |
| `Assets.Scripts.Interactables.Base` | [Interactables/Base.md](Interactables/Base.md) | Base interaction mechanics |
| `Assets.Scripts.Interactables.Implementation` | [Interactables/Implementation.md](Interactables/Implementation.md) | Concrete interactive objects |
| `Assets.Scripts.Weapons.Base` | [Weapons/Base.md](Weapons/Base.md) | Weapon, shot and ammunition |
| `Assets.Scripts.Weapons.Base.Components` | [Weapons/Components.md](Weapons/Components.md) | Magazine and chamber |
| `Assets.Scripts.Weapons` | [Weapons/View.md](Weapons/View.md) | Weapon visualization |
| `Assets.Scripts.Damageable` | [Damageable/Core.md](Damageable/Core.md) | Damage-receiving contract and damage model |
| `Assets.Scripts.Damageable.Health` | [Damageable/Health.md](Damageable/Health.md) | Body parts and layered damage absorption |
| `Assets.Scripts.Definitions` | [Definitions.md](Definitions.md) | ScriptableObject configurations |
| `Assets.Scripts.Helpers` | [Helpers.md](Helpers.md) | General infrastructure utilities |
| `Assets.Scripts.UI` | [UI.md](UI.md) | General UI behaviors |
| `Assets.Scripts.UI.Interactions` | [UI/Interactions.md](UI/Interactions.md) | UI feedback for interactions |
| `Assets.Scripts.Tests` | [Tests.md](Tests.md) | Demo and test components |
| `Assets.Scripts` | [Root.md](Root.md) | Top-level utilities |

## General relationship overview

- `PlayerController` receives input contexts and passes them to the player subsystems.
- `PlayerInputHandler` converts `InputActionReference` into input interfaces.
- Movement relies on `MovementContext`, `MovementMotor`, sensors and a state machine.
- `PlayerInteractionController` searches for `IInteractable` via a physics `SphereCast`; the UI subscribes to its events.
- `PlayerWeaponController` passes trigger commands to `Gun`; `Gun` uses `IAmmoContainer` and can invoke `IDamageable`.
- `BodyPart` processes damage through a sequence of tissue layers defined by ScriptableObjects.
