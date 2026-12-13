using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputStateManager : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    private BaseInputState state;

    public GameNeutralInputState gameNeutralInputState { get; private set; }
    public MovingCameraInputState movingCameraInputState { get; private set; }

    private void Awake()
    {
        gameNeutralInputState = new GameNeutralInputState(this, _inputReader);
        movingCameraInputState = new MovingCameraInputState(this, _inputReader);
    }

    private void Start()
    {
        SwitchState(gameNeutralInputState);
    }

    public void SwitchState(BaseInputState newState)
    {
        state?.Exit();
        state = newState;
        state.Enter();
    }
    /*
    private void OnEnable()
    {
        //_inputReader.ClickEvent += TestClick;
        //_inputReader.PointerMoveEvent += MoveScreen;
    }

    private void OnDisable()
    {
        //_inputReader.ClickEvent -= TestClick;
        //_inputReader.PointerMoveEvent -= MoveScreen;
    }

    private void TestClick() { Debug.Log("Click Input Received"); }

    private void MoveScreen(Vector2 delta)
    {
        //Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 d = new Vector3(delta.x * 0.01f, delta.y * 0.01f, 0f);
        Camera.main.transform.position += d;
    }
    */
}
