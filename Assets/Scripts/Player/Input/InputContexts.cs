using System;
using UnityEngine;

namespace Assets.Scripts.Player.Input
{
    public interface ICameraInput
    {
        Vector2 Look { get; }
    }
    public sealed class CameraInput : ICameraInput
    {
        public Vector2 Look { get; private set; }

        internal void SetLook(Vector2 look) => Look = look;
    }

    public interface IInteractionInput
    {
        event Action<bool> Interact;
    }
    public sealed class InteractionInput : IInteractionInput
    {
        public event Action<bool> Interact;

        internal void RaiseInteract(bool interacted) => Interact?.Invoke(interacted);
    }

    public interface IMovementInput
    {
        event Action Jump;
        event Action Crouch;

        Vector2 Move { get; }
        bool Sprint { get; }
    }
    public sealed class MovementInput : IMovementInput
    {
        public event Action Jump;
        public event Action Crouch;

        public Vector2 Move { get; private set; }
        public bool Sprint { get; private set; }

        internal void RaiseJump() => Jump?.Invoke();
        internal void RaiseCrouch() => Crouch?.Invoke();
        internal void SetMove(Vector2 move) => Move = move;
        internal void SetSprint(bool sprint) => Sprint = sprint;
    }

    public interface IWeaponInput
    {
        event Action<bool> Fire;
    }
    public sealed class WeaponInput : IWeaponInput
    {
        public event Action<bool> Fire;

        internal void RaiseFire(bool fire) => Fire?.Invoke(fire);
    }
}
