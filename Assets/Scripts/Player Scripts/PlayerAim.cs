using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerAim : MonoBehaviour
{

    public Camera cam;
    [Range(0f, 100f)] public float FOV;
    [SerializeField] float zoom = 30f;
    [SerializeField] float zoomspeed = 10f;
    private bool isAiming;
    public bool IsAiming => isAiming;

    private void Awake()
    {
        cam = GetComponentInChildren<Camera>();
    }
    void Start()
    {
        FOV = cam.fieldOfView;
    }

    void Update()
    {
        float target = isAiming ? zoom : FOV;
        // zoom in

        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, target, zoomspeed * Time.deltaTime);
    }
    public void SetAiming(bool aiming)
    {
        isAiming = aiming;
    }
    public void ProcessAim() // this takse the current weapon and does stuff.
    {
        //zoom the camera in for now is no weapon but with weapon zoom in and play the animations?
    }
}
