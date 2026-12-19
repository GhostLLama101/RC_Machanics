using UnityEngine;

public class KnockedState<T> :  CloneState<T> where T : BaseCloneStateMachine<T>
{
    // do the idle state that is in this

    public override void EnterState(T clone)
    {
        
    }

    public override void UpdateState(T clone)
    {
        
    }

    public override void ExitState(T clone)
    {
        
    }

    public override void CheckState(T clone)
    {
        throw new System.NotImplementedException();
    }
}
