# Player Weapons Controller

**Namespace:** `Assets.Scripts.Player.Weapons`

## Purpose

Links the player's shooting input to the selected `Gun` object. The controller itself does not implement shooting, ammo, or hits — that is the responsibility of the weapon module.

## Contents

- `PlayerWeaponController` — holds the `_currentGun` reference, receives `IWeaponInput`, and calls the weapon's trigger methods.

## Usage

Assign `_currentGun` in the Inspector and pass an `IWeaponInput` implementation through `Initialize`. On `Fire(true)` the controller calls `Gun.OnTriggerPressed`; on `Fire(false)` it calls `Gun.OnTriggerReleased`.

## Implementation

The subscription to the `IWeaponInput.Fire` event is set up in `Initialize` and removed in `OnDisable`. In `OnEnable` it re-subscribes if the input is already assigned.

## Test code and limitations

In `Start` there is a test initialization: a magazine of 120 rounds is created, filled with empty `Ammo`, and then attached to `_currentGun`. This is not a full inventory/magazine-pickup system and should not be considered production gameplay. Also check the subscription lifecycle: `Initialize` subscribes immediately, and `OnEnable` may subscribe again if called while the component is active. It is more robust to centralize subscription in one place and track input changes.
