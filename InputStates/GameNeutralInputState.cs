using UnityEngine;

public class GameNeutralInputState : BaseInputState
{
    public GameNeutralInputState(PlayerInputStateManager sm, InputReader inp) : base(sm, inp) { }

    public override void Enter()
    {
        //input.ClickEvent += OnClick;
        input.RightMouseDownEvent += OnRightClick;
    }

    public override void Exit()
    {
        //input.ClickEvent -= OnClick;
        input.RightMouseDownEvent -= OnRightClick;
    }

    private void OnRightClick()
    {
        stateManager.SwitchState(stateManager.movingCameraInputState);
    }

    /*
    private void OnClick()
    {
        Debug.Log("Hello World");
        stateManager.ExampleFunction();
    }
    */
}
