using UnityEngine;

public class CrouchingState<T> : CloneState<T> where T : BaseCloneStateMachine<T>
{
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
