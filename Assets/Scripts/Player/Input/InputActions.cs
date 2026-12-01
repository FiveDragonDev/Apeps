using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Player.Input
{
    [Serializable]
    public sealed class CameraActions
    {
        [field: SerializeField] public InputActionReference Look { get; private set; }
    }

    [Serializable]
    public sealed class InteractionActions
    {
        [field: SerializeField] public InputActionReference Interact { get; private set; }
    }

    [Serializable]
    public sealed class MovementActions
    {
        [field: SerializeField] public InputActionReference Move { get; private set; }
        [field: SerializeField] public InputActionReference Sprint { get; private set; }
        [field: SerializeField] public InputActionReference Jump { get; private set; }
        [field: SerializeField] public InputActionReference Crouch { get; private set; }
    }

    [Serializable]
    public sealed class WeaponActions
    {
        [field: SerializeField] public InputActionReference Fire { get; private set; }
    }
}
