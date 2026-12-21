using UnityEngine;

public class RunningState<T> : CloneState<T> where T : BaseCloneStateMachine<T>
{
    public override void EnterState(T clone)
    {
        Debug.Log("Entered Running State");
    }

    public override void UpdateState(T clone)
    {
        CheckState(clone);
    }

    public override void ExitState(T clone)
    {
        // where you reset speed and mess with the animations???
    }

    public override void CheckState(T clone)
    {
        if(clone.Arrived) // gonna need to probably fix this later.
        {
            if(clone.currentTask is Cover)
            {
                clone.ChangeState(clone.States.Cover());
            }
            else if (clone.currentTask == null)
            {
                clone.ChangeState(clone.States.Idle());
            }
        }
        
    }
}

