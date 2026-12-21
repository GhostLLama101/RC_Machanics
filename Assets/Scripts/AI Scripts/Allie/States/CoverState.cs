using UnityEngine;

public class CoverState<T> : CloneState<T> where T: BaseCloneStateMachine<T>
{
    // this is used for when they go behind cover they should be in the cover state
    // they should go back to the fallow state if recalled
    public override void EnterState(T clone)
    {
        Debug.Log("entered CoverState");
    }

    public override void UpdateState(T clone)
    {
        CheckState(clone);
    }

    public override void ExitState(T clone)
    {
        //clean up logic
    }

    public override void CheckState(T clone)
    {
        if(clone.currentTask is null && clone.Arrived)
        {
            clone.ChangeState(clone.States.Idle());
        }
        else if(clone.Running)
        {
            clone.ChangeState(clone.States.Running());
        }
    }
}
