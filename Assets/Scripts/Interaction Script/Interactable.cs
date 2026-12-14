using UnityEngine;
using System.Collections;
using UnityEngine.Serialization;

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
        occupant = clone; // set the clone as the occupant
        clone.currentTask = this; // set it as its task
        clone.DoingSomething = true; // sets is as doing something
        
    }
    
    public void removeOccupant(BaseClone clone) // this also goes into base interactable class
    {
        if (occupant == null || occupant != clone) return;   // only remove if it's really this clone

        clone.DoingSomething = false;
        clone.currentTask = null;
        occupant = null;
        
    }

    public virtual void OnFocus()
    {
        //Debug.Log("ON");
        //StartCoroutine(HologramLifetime(Lifetime));
        SetHologram(true);
    }

    public virtual void Notfocus()
    {
        //Debug.Log("OFF");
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
