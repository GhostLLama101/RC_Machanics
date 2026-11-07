using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;

public class PlayerInteract : MonoBehaviour
{
    private Camera cam;
    [SerializeField] private new LayerMask mask;
    [SerializeField] private float distance = 3;
    
    //List<IClone> clones = new List<IClone>(); 
    [SerializeField] private int cursor = 0;
    [SerializeField] private List<BaseClone> cloneObjects; // list to hold the clone objects that you will be 
    
    private PlayerUI playerUI;
    private InputManager inputManager;
    public BaseClone selected;
    //public Cover cover => GetComponent<Cover>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<PlayerLook>().cam;
        playerUI = GetComponent<PlayerUI>();
        inputManager = GetComponent<InputManager>();
    }

    // Update is called once per frame
    void Update()
    {
        playerUI.updateText(string.Empty);
        // create a ray at the center of the camera
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * distance);
        RaycastHit hitInfo; // var to store are hit information
        if (Physics.Raycast(ray, out hitInfo, distance, mask))
        {
            if (hitInfo.collider.GetComponent<Interactable>() != null)
            {
                Interactable interactable = hitInfo.collider.GetComponent<Interactable>();
                playerUI.updateText(interactable.promptMessage);
                if (inputManager.onfoot.Interact.triggered)
                {
                    SelectClone(); 
                    interactable.BaseInteract(hitInfo, selected);
                }
            }
        }
    }
    // check the priority que for if busy matches the # of troopers if no check the rank and pick best fit
    
    public void SelectClone()
    {
        selected = null;

        for (int i = 0; i < cloneObjects.Count; i++)
        {
            int index = (cursor + i) % cloneObjects.Count;

            if (!cloneObjects[index].DoingSomething)   
            {
                selected = cloneObjects[index];
                cursor = (index + 1) % cloneObjects.Count;
                break;
            }
        }
    }
    
    
}
