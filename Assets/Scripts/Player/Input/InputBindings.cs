using System;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Player.Input
{
    internal sealed class InputHoldBinding
    {
        private readonly InputAction _action;
        private readonly Action<bool> _onChanged;

        public InputHoldBinding(InputAction action, Action<bool> onChanged)
        {
            _action = action;
            _onChanged = onChanged;
        }

        public void Enable()
        {
            if (_action == null) return;

            _action.started += OnStarted;
            _action.canceled += OnCanceled;
            _action.Enable();
        }
        public void Disable()
        {
            if (_action == null) return;

            _action.started -= OnStarted;
            _action.canceled -= OnCanceled;
            _action.Disable();
        }

        private void OnStarted(InputAction.CallbackContext _) => _onChanged?.Invoke(true);
        private void OnCanceled(InputAction.CallbackContext _) => _onChanged?.Invoke(false);
    }

    internal sealed class InputPressBinding
    {
        private readonly InputAction _action;
        private readonly Action _onPressed;

        public InputPressBinding(InputAction action, Action onPressed)
        {
            _action = action;
            _onPressed = onPressed;
        }

        public void Enable()
        {
            if (_action == null) return;

            _action.started += OnStarted;
            _action.Enable();
        }
        public void Disable()
        {
            if (_action == null) return;

            _action.started -= OnStarted;
            _action.Disable();
        }

        private void OnStarted(InputAction.CallbackContext _) => _onPressed?.Invoke();
    }

    internal sealed class InputValueBinding<T> where T : struct
    {
        private readonly InputAction _action;
        private readonly Action<T> _onChanged;
        private readonly T _cancelValue;

        public InputValueBinding(InputAction action, Action<T> onChanged, T cancelValue = default)
        {
            _action = action;
            _onChanged = onChanged;
            _cancelValue = cancelValue;
        }

        public void Enable()
        {
            if (_action == null) return;

            _action.performed += OnPerformed;
            _action.canceled += OnCanceled;
            _action.Enable();
        }
        public void Disable()
        {
            if (_action == null) return;

            _action.performed -= OnPerformed;
            _action.canceled -= OnCanceled;
            _action.Disable();
        }

        private void OnPerformed(InputAction.CallbackContext ctx) => _onChanged?.Invoke(ctx.ReadValue<T>());
        private void OnCanceled(InputAction.CallbackContext ctx) => _onChanged?.Invoke(_cancelValue);
    }
}
