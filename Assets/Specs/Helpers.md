# Helpers

**Namespace:** `Assets.Scripts.Helpers`

## Purpose

General utilities not tied to any specific gameplay subsystem.

## Contents

- `SerializableDictionary<TKey,TValue>` — a Dictionary wrapper with a serializable list of pairs.
- `UnityUpdateDispatcher` — a global `OnUpdate` event raised from Unity Update.

## Usage

Use `SerializableDictionary` in serializable configurations where key/value pairs need to be edited in the Inspector. `UnityUpdateDispatcher.OnUpdate` lets subscribers receive a shared update callback without their own MonoBehaviour Update.

## Implementation

`SerializableDictionary` implements `IDictionary` and `ISerializationCallbackReceiver`. A serializable field stores a list of Entry objects, and the runtime Dictionary is lazily built/reset after deserialization.

`UnityUpdateDispatcher` creates a singleton GameObject on `RuntimeInitializeOnLoadMethod(SubsystemRegistration)`, marks it `DontDestroyOnLoad`, and raises the static event from `Update`.

## Limitations

- Duplicate keys in the serialized list can cause an error when building the Dictionary; order/duplicate resolution must be controlled.
- Static `OnUpdate` subscribers must unsubscribe, otherwise reference leaks between scenes are possible.
- `UnityUpdateDispatcher` creates the object automatically; do not manually place a second instance.
