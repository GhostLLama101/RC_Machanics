using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Cover : Interactable
{
    public bool Occupied = false;
    public Vector3 position;

    public BaseClone occupant; 
    //private PlayerInteract selected => GetComponent<PlayerInteract>(); // get the script
    protected override void Interact(RaycastHit hitInfo, BaseClone baseClone)
    {
        if (Occupied)
        {
            occupant.MoveTo(position);
            removeOccupant(baseClone);
            
        }
        else if (!Occupied)
        {
            saveOccupant(baseClone);
            baseClone.MoveTo(hitInfo.point);
        }
    }

    public void saveOccupant(BaseClone clone) // this probably should be moved to base interacatble clase
    {
        occupant = clone;
        occupant.DoingSomething = true;
        Occupied = true;
    }
    
    public void removeOccupant(BaseClone clone) // this also goes into base interactable class
    {
        occupant.DoingSomething = false;
        occupant = null;
        Occupied = false;
    }
    
}
