using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Cover : Interactable
{

    //public int preferenceRank = 2;
    
    protected override void Interact(RaycastHit hitInfo, BaseClone baseClone)
    {
        if (occupant != null)
        {
            occupant.MoveTo(position);   // your original "send them back" line
            removeOccupant(baseClone);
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
