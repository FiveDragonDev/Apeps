# Definitions

**Namespace:** `Assets.Scripts.Definitions`

## Purpose

Stores configurable data for game systems in ScriptableObject assets, separating parameters from MonoBehaviour behavior.

## Contents

- `GunDefinition` — fire mode, FireRate, FireRange, KineticEnergy.
- `TissueLayerDefinition` — density, thickness, tensile strength, and a table of damage modifiers by HitType.
- `TissueLayersDefinition` — ordered array of `TissueLayerDefinition` used by BodyPart.

## Usage

Create assets through the Create menu provided by the corresponding ScriptableObject classes. Fill in the values in the Inspector and assign the references to `Gun`, `BodyPart`, and other consumers.

`TissueLayersDefinition.Layers` defines the layer processing order: `BodyPart` absorbs damage in exactly this order.

## Implementation

`GunDefinition` exposes serialized properties with private setters. `TissueLayerDefinition` stores physical parameters and a `DamageModifiersDictionary`; `GetDamageModifier` returns the configured coefficient, or 1 if there is no entry for the HitType. `TissueLayersDefinition` exposes the array as `IReadOnlyList`.

## Limitations

- `GunDefinition.KineticEnergy` is marked as test-only in the source.
- `TissueLayerDefinition` uses `SerializableDictionary` because the standard Unity Inspector does not serialize a plain Dictionary.
- Verify units and value ranges; Inspector attributes do not replace runtime validation.
