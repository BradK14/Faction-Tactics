using UnityEngine;
using UnityEngine.InputSystem;

public class MovingCameraInputState : BaseInputState
{
    private Camera cam;
    private Vector2 mouseLocation;

    public MovingCameraInputState(PlayerInputStateManager sm, InputReader inp) : base(sm, inp)
    {
        cam = Camera.main;
    }    

    public override void Enter()
    {
        mouseLocation = Mouse.current.position.ReadValue();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        input.RightMouseUpEvent += OnRightMouseUp;
        input.MouseMoveEvent += MoveScreen;
    }

    public override void Exit()
    {
        Cursor.lockState = CursorLockMode.None;
        Mouse.current.WarpCursorPosition(mouseLocation);
        Cursor.visible = true;
        input.RightMouseUpEvent -= OnRightMouseUp;
        input.MouseMoveEvent -= MoveScreen;
    }

    private void OnRightMouseUp()
    {
        stateManager.SwitchState(stateManager.gameNeutralInputState);
    }

    private void MoveScreen(Vector2 delta)
    {
        Vector3 d = new Vector3(delta.x * -0.01f, delta.y * -0.01f, 0f);
        Camera.main.transform.position += d;
    }
}
