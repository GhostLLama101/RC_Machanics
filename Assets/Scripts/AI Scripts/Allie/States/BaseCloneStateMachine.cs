using UnityEngine;


public abstract class BaseCloneStateMachine<T>: BaseClone where T : BaseCloneStateMachine<T>
{

    public StateFactory<T> States { get; private set; }
    public virtual CloneState<T> InitialState => States.Idle();
    public CloneState<T> CurrentState;
    
    protected override void Awake()
    {
        base.Awake();
        States = new StateFactory<T>(this);
    }

    protected virtual void Start()
    {
       ChangeState(InitialState);
    }

    protected virtual void Update()
    {
        CurrentState?.UpdateState((T)this);
    }

    public void ChangeState(CloneState<T> newState)
    {
        CurrentState?.ExitState((T)this);
        CurrentState = newState;
        CurrentState.EnterState((T)this);
    }
}
