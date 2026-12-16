using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    private float xRotation = 0f;
    
    public float xSensitivity = 15f;
    public float ySensitivity = 15f;

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    public void ProcessLook(Vector2 input)
    { 
        float mouseX = input.x * Time.deltaTime;
        float mouseY = input.y * Time.deltaTime;
        // calculate camera rotation for looking up and down
        xRotation -= mouseY * xSensitivity;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        //apply this to the camera transfor
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        //rotat player to look left and right
        transform.Rotate(Vector3.up * mouseX *ySensitivity);
    }


//  dt = currentTime - lastTime

//  lookInput = readMouseDelta()

//  rotation += lookInput* sensitivity * dt

//  applyRotation(rotation)
}
