using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputStateManager : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private PlayerInfo playerInfo;
    private BaseInputState state;

    public GameNeutralInputState gameNeutralInputState { get; private set; }
    public MovingCameraInputState movingCameraInputState { get; private set; }

    private void Awake()
    {
        gameNeutralInputState = new GameNeutralInputState(this, _inputReader, playerInfo);
        movingCameraInputState = new MovingCameraInputState(this, _inputReader);
    }

    private void Start()
    {
        //SwitchState(gameNeutralInputState);
    }

    public void SwitchState(BaseInputState newState)
    {
        state?.Exit();
        state = newState;
        state.Enter();
    }

    public void EnterPlayerTurnState()
    {
        SwitchState(gameNeutralInputState);
    }
}
