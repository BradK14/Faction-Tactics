using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReader", menuName = "Input/Input Reader")]
public class InputReader : ScriptableObject, GameInput.IGameplayActions
{
    // The main input handler
    private GameInput _gameInput;

    // Custom Events
    public event Action ClickEvent;
    public event Action LeftClickEvent;
    //public event Action RightClickEvent;
    public event Action RightMouseDownEvent;
    public event Action RightMouseUpEvent;
    public event Action<Vector2> PointerMoveEvent;
    public event Action<Vector2> MouseMoveEvent;

    // Enabling/Disabling inputs
    private void OnEnable()
    {
        if (_gameInput == null)
        {
            _gameInput = new GameInput();
            _gameInput.Gameplay.SetCallbacks(this);
        }

        EnableGameplayInput();
    }

    public void EnableGameplayInput()
    {
        _gameInput.Gameplay.Enable();
        // Disable any other inputs
    }

    // Necessary for when there are other input systems to be introduced
    /*
    public void EnableSomeOtherInput()
    {
        _gameInput.Gameplay.Disable();
        _gameInput.SomeOther.Enable();
    }
    */

    private void OnDisable()
    {
        _gameInput?.Disable();
    }

    // Subscribable events
    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if (context.performed) LeftClickEvent?.Invoke();
    }

    //public void OnRightClick(InputAction.CallbackContext context)
    //{
    //    if (context.performed)
    //        RightClickEvent?.Invoke();
    //}

    public void OnRightMouseDown(InputAction.CallbackContext context)
    {
        if (context.performed) RightMouseDownEvent?.Invoke();
    }

    public void OnRightMouseUp(InputAction.CallbackContext context)
    {
        if (context.performed) RightMouseUpEvent?.Invoke();
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.performed) ClickEvent?.Invoke();
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        PointerMoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnMouseMove(InputAction.CallbackContext context)
    {
        MouseMoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnNewaction(InputAction.CallbackContext context)
    {

    }
}
