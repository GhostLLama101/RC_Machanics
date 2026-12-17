using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    private PlayerInputs _playerInput;
    public PlayerInputs.OnFootActions onfoot;

    private PlayerMovement motor; 
    private PlayerLook look;
    private PlayerAim aim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        
        _playerInput = new PlayerInputs();
        onfoot = _playerInput.OnFoot;
        
        motor = GetComponent<PlayerMovement>();
        look = GetComponent<PlayerLook>();
        aim = GetComponent<PlayerAim>();

        onfoot.Aim.started += ctx => aim.SetAiming(true);
        onfoot.Aim.canceled += ctx => aim.SetAiming(false);
        onfoot.Jump.performed += ctx => motor.ProcessJump();

    }

    private void FixedUpdate()
    {
        // tell the player movement to move using the value form our movement action.
        //motor.ProcessMove(onfoot.Movement.ReadValue<Vector2>());
        //look.ProcessLook(onfoot.Look.ReadValue<Vector2>());
    }
    private void Update()
    {
        motor.ProcessMove(onfoot.Movement.ReadValue<Vector2>());
        look.ProcessLook(onfoot.Look.ReadValue<Vector2>());
    }
    void OnEnable()
    {
        onfoot.Enable();
    }

    void OnDisable()
    {
        onfoot.Disable();
    }
}
