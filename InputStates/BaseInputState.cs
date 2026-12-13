public abstract class BaseInputState
{
    protected readonly PlayerInputStateManager stateManager;
    protected readonly InputReader input;

    protected BaseInputState(PlayerInputStateManager sm, InputReader inp)
    {
        stateManager = sm;
        input = inp;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
}
