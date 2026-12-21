using System;
using UnityEngine;
// IdleState works with some type T. It extends CloneState<T>.
// T must be a clone, meaning a class that inherits from CloneStateMachine<T>
public class IdleState<T> : CloneState<T> where T : BaseCloneStateMachine<T>
{
    //each state needs the animation so it can run the animation
    // idk how this will work with splitting the animation
    //each clone type will have a weapon attached to it
    // that will get pass around with its properties

    public override void EnterState(T clone)
    {
        Debug.Log(clone + "entered IDLESTATE");
    }

    public override void UpdateState(T clone)
    {
        // play animation
        CheckState(clone);
    }

    public override void ExitState(T clone)
    {
        // kill animation and reset anything that was changed
    }

    public override void CheckState(T clone)
    {
        /*if (clone.currentTask is Cover && clone.Arrived) // edit later to have a has Arrived condition so it can have a movement state
        {
            clone.ChangeState(clone.States.Cover());
        }*/
        if (clone.Running)
        {
            clone.ChangeState(clone.States.Running());
        }

        // add fallow state?
        
    }

}
