public class StateFactory<T> where T : BaseCloneStateMachine<T>
{
    private BaseCloneStateMachine<T> _context;

    private AttackState<T> _attack;
    private CoverState<T> _cover;
    private CrouchingState<T> _crouching;
    private DefenceState<T> _defending;
    private IdleState<T> _idle;
    private KnockedState<T> _knocked;
    private RunningState<T> _running;
    
    public StateFactory(BaseCloneStateMachine<T> currentContext)
    {
        _context = currentContext;
    }
    public CloneState<T> Attack()
    {
        return _attack ??= new AttackState<T>();
    }
    
    public CloneState<T> Cover()
    {
        return _cover ??= new CoverState<T>();
    }

    public CloneState<T> Running()
    {
        return _running ??=new RunningState<T>();
    }

    public CloneState<T> Idle()
    {
        return _idle ??= new IdleState<T>();
    }
}
