using UnityEngine;
using UnityEngine.InputSystem;

public class GameNeutralInputState : BaseInputState
{
    private PlayerInfo playerInfo;
    public GameNeutralInputState(PlayerInputStateManager sm, InputReader inp, PlayerInfo pI) : base(sm, inp) { playerInfo = pI; }

    public override void Enter()
    {
        input.RightMouseDownEvent += OnRightClick;
        input.MouseMovePosEvent += OnMouseMovePos;
    }

    public override void Exit()
    {
        input.RightMouseDownEvent -= OnRightClick;
        input.MouseMovePosEvent -= OnMouseMovePos;
    }

    private void OnRightClick()
    {
        stateManager.SwitchState(stateManager.movingCameraInputState);
    }

    private void OnMouseMovePos(Vector2 mousePos)
    {
        playerInfo.DisplayGameCursor(Camera.main.ScreenToWorldPoint(mousePos));
    }
}
