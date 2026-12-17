using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public CinemachineCamera cam;
    [SerializeField] private LayerMask mask;
    [SerializeField] private float distance = 3;
    
    //[SerializeField] private int cursor = 0;
    [SerializeField] private List<BaseClone> cloneObjects;                                // list to hold the clone objects that you will be 
    
    private PlayerUI playerUI;
    private InputManager inputManager;
    public BaseClone selected;

    private Interactable interactable;
    // private Interactable previousInteractable = null;
    
    void Start()
    {
        //cam = GetComponent<PlayerLook>().cameraRoot;
        playerUI = GetComponent<PlayerUI>();
        inputManager = GetComponent<InputManager>();
    }
    void Update()
    {
        playerUI.updateText(string.Empty);
        if (interactable != null)
        {
            interactable.Notfocus();
            interactable = null;
        }
        
        Ray ray = new Ray(cam.transform.position, cam.transform.forward); // create a ray at the center of the camera
        Debug.DrawRay(ray.origin, ray.direction * distance);
        RaycastHit hitInfo;                                                             // var to store are hit information
        
        if (Physics.Raycast(ray, out hitInfo, distance, mask))
        {   
            interactable = hitInfo.collider.GetComponent<Interactable>();  // get the interactable
            if (interactable != null)
            {
                playerUI.updateText(interactable.promptMessage);
                interactable.OnFocus();
                if (inputManager.onfoot.Interact.triggered)
                {
                    selected = Selector.FindBest(interactable.prefRank, cloneObjects); 
                    interactable.BaseInteract(hitInfo, selected);
                }
            }
        }
    }
}
