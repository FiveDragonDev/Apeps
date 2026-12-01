# Damageable Health

**Namespace:** `Assets.Scripts.Damageable.Health`

## Purpose

Body-part damage model based on a sequence of tissue layers. Unlike a simple `Target`, `BodyPart` models the residual integrity of the layers and transfers residual energy to the root body part.

## Contents

- `BodyPart : IDamageable` — body part component.
- Internal `TissueLayer` — the integrity state of a single layer and its damage absorption algorithm.

## Usage

Create a `TissueLayerDefinition` for each material/layer, then assemble the layer order in a `TissueLayersDefinition`. Assign this asset to `_layersDefinitions` on the `BodyPart` component. Optionally assign `_rootPart`, where residual energy is transferred after penetrating the local layers.

## Implementation

In `Awake`, BodyPart creates a runtime array of layers from the list of ScriptableObject definitions. Each layer starts with Integrity=1. `AbsorbDamage` computes the effective strength considering the hit-type modifier and the current integrity, then computes the destruction energy. If the energy is insufficient, integrity decreases proportionally to the absorbed energy share and no further damage passes. If the energy is sufficient, the layer is destroyed completely, and the residual energy is converted into a new projectile velocity.

`TakeDamage` walks the layers in order, sums the absorbed energy, transfers the residual damage to `_rootPart` (if assigned and not equal to the current object), then raises `DamageTaken`.

## Limitations and questions to verify

- The formula mixes units: `TensileStrength` is in MPa, `Thickness` in mm, `ProjectileCrossSection` in mm²; the result is labeled mJ and multiplied by `1e-3`. This needs dimensional verification and confirmation of the physical model.
- Layer integrity is stored only at runtime and is not reset automatically.
- A cyclic reference in `_rootPart` between multiple BodyParts can cause recursive damage transfer.
- `_layersDefinitions` must be assigned and contain valid definitions.
