using UnityEngine;

public class AttackState<T> : CloneState<T> where T : BaseCloneStateMachine<T>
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
        // when enemies are detected might not need this? cover state should have some kind of enemy detection stuff
    }
}
