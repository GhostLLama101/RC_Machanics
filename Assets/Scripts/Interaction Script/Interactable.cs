using UnityEngine;
using UnityEngine.Serialization;

public abstract class Interactable : MonoBehaviour
{
    public string promptMessage;
    
    public bool DoingSomething = false;
    public Vector3 position;
    public BaseClone occupant;
    public int prefRank;
    
    public void BaseInteract(RaycastHit hitInfo, BaseClone baseClone)
    {
        Interact(hitInfo, baseClone);
    }
    protected virtual void Interact(RaycastHit hitInfo, BaseClone baseClone)
    {
        // send the information that is needed for prefRank to findBest(prefRank)
        Debug.Log("Interacted with" + promptMessage);
    }
    
    public void saveOccupant(BaseClone clone) // this probably should be moved to base interacatble clase
    {
        occupant = clone; 
        occupant.DoingSomething = true;
        DoingSomething = true;
    }
    
    public void removeOccupant(BaseClone clone) // this also goes into base interactable class
    {
        occupant.DoingSomething = false;
        occupant = null;
        DoingSomething = false;
    }
}
