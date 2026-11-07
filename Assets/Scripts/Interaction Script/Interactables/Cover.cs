using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Cover : Interactable
{

    //public int preferenceRank = 2;
    
    protected override void Interact(RaycastHit hitInfo, BaseClone baseClone)
    {
        if (DoingSomething)
        {
            occupant.MoveTo(position);
            removeOccupant(baseClone);
            
        }
        else if (!DoingSomething)
        {
            saveOccupant(baseClone);
            baseClone.MoveTo(hitInfo.point);
        }
    }
}
