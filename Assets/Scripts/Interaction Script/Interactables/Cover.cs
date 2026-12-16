using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Cover : Interactable
{
    
    protected override void Interact(RaycastHit hitInfo, BaseClone baseClone)
    {
        if (occupant != null)
        {
            BaseClone Leaving = occupant; // occupant of current cover looking at
            Leaving.MoveTo(position); // move to a specified possition 
            removeOccupant(Leaving); // do clean up
            return;
        }
        
        if (baseClone == null) return;
        
        // Case 2: the selected clone is busy elsewhere -> free its old cover first
        if (baseClone.currentTask != null)
            baseClone.currentTask.removeOccupant(baseClone);

        // Case 3: assign the clone to this cover
        saveOccupant(baseClone);
        baseClone.MoveTo(hitInfo.point);
    }
}
