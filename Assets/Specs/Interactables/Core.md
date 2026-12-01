# Interactables Core

**Namespace:** `Assets.Scripts.Interactables.Core`

## Purpose

Defines the minimal contract for an interactive object and provides an adapter component for cases where the interaction implementation lives on a different MonoBehaviour.

## Contents

- `IInteractable` — methods `BeginInteraction()`, `UpdateInteraction(float deltaTime)`, `EndInteraction()`.
- `InteractionProvider` — MonoBehaviour that receives another MonoBehaviour via serialization and delegates `IInteractable` calls to it.

## Usage

Implement `IInteractable` on the object, or use `InteractionProvider` as the component that `PlayerInteractionController` should detect. For the provider, assign `_coreInteractable` — the component implementing `IInteractable`.

## Implementation

`IInteractable` defines three lifecycle phases. The interface methods have empty default implementations, so a class may override only the phases it needs.

`InteractionProvider.Awake` casts `_coreInteractable` to `IInteractable`; if the cast fails, it logs an error. The remaining methods simply delegate calls to the stored interface.

## Limitations

- The provider requires an assigned reference to a component with `IInteractable`; if this fails, subsequent delegations may throw a NullReferenceException.
- The provider itself does not check repeated/incorrect call sequences — that is the responsibility of the calling system or the concrete implementation.
