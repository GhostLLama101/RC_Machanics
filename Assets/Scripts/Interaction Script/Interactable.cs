using UnityEngine;
using System.Collections;

public abstract class Interactable : MonoBehaviour
{
    public string promptMessage;
    
    //public bool DoingSomething = false;
    public Vector3 position;
    public BaseClone occupant;
    public int prefRank;
    public GameObject hologram;
    public float Lifetime;
    protected virtual void Awake()
    {
       SetHologram(false); // start hidden
    }
    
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
        if (clone == null) return; // highlioght a unit to sugest to ress them

        if (occupant != null || occupant != clone) removeOccupant(occupant); // if dead 

        occupant = clone; // set the clone as the occupant
        clone.currentTask = this; // set it as its task
        clone.DoingSomething = true; // sets is as doing something
        
    }
    
    public void removeOccupant(BaseClone clone) 
    {
        if (occupant == null || occupant != clone) return;
        clone.DoingSomething = false;
        clone.currentTask = null;
        occupant = null;
    }

    public virtual void OnFocus()
    {
        SetHologram(true);
    }

    public virtual void Notfocus()
    {
        SetHologram(false);
    }

    private void SetHologram(bool visible)
    {
        if (hologram != null) hologram.GetComponent<MeshRenderer>().enabled = visible;
    }

    IEnumerator HologramLifetime(float time)
    {
        SetHologram(true);
        yield return new WaitForSecondsRealtime(time);
        SetHologram(false);
    }
}
