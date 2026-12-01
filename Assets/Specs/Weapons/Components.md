# Weapon Components

**Namespace:** `Assets.Scripts.Weapons.Base.Components`

## Purpose

Abstracts ammo storage behind a single `IAmmoContainer` interface, so that the weapon can work with magazine and chamber using the same operations.

## Contents

- `IAmmoContainer` — `HasAmmo`, `Capacity`, `Count`, `PeekAmmo`, `TryInsert`, `TryRemove`, `AmmoChanged(previousCount, currentCount)` event.
- `Magazine` — fixed-capacity container.
- `Chamber` — single-round container.

## Usage

Create `Magazine(capacity)` with a positive capacity and pass it to `Gun.TryAttachMagazine`. Subscribe to `AmmoChanged` to update the UI. `PeekAmmo` lets you inspect the next available round without extracting it.

## Implementation

`Magazine` stores an `Ammo` array; insertion appends to the end, removal extracts the last inserted element (LIFO). `Chamber` stores a nullable `Ammo` and allows at most one element. The Try operations return false if the container is full/empty.

## Limitations

- The magazine is implemented as a stack, not a queue: the actual extraction order is the reverse of the insertion order.
- `AmmoChanged` reports the previous and new counts.
- Reloading, pickup, magazine compatibility, and ammo types are not implemented in this module.
