using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Transform cameraRoot;
    private float xRotation = 0f;
    
    public float xSensitivity = 1f;
    public float ySensitivity = 1f;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void ProcessLook(Vector2 input)
    { 
      
        // calculate camera rotation for looking up and down
        xRotation -= input.y * xSensitivity;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        //apply this to the camera transfor
        cameraRoot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        //rotat player to look left and right
        transform.Rotate(Vector3.up * input.x *ySensitivity);
    }


//  dt = currentTime - lastTime

//  lookInput = readMouseDelta()

//  rotation += lookInput* sensitivity * dt

//  applyRotation(rotation)
}
