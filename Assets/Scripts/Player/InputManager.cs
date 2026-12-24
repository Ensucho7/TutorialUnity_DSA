using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    public PlayerInput.OnfootActions OnFoot { get; private set; }
    private PlayerMotor motor;
    private PlayerLook look;
    private PlayerCombat combat;


    void Awake()
    {
        playerInput = new PlayerInput  ();
        OnFoot = playerInput.Onfoot;

        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        combat = GetComponent<PlayerCombat>();
        OnFoot.Jump.performed += ctx => motor.Jump();
        OnFoot.Fire.performed += ctx => combat.StartFiring();
        OnFoot.Fire.canceled += ctx => combat.StopFiring();
        OnFoot.Aim.performed += ctx => combat.IsAiming = true;
        OnFoot.Aim.canceled += ctx => combat.IsAiming = false;
    }

    void FixedUpdate()
    {
        //tell the player to move using the value from our movement action
        motor.ProcessMove(OnFoot.Movement.ReadValue<Vector2>());
    }

    private void LateUpdate()
    {
        look.ProcessLook(OnFoot.Look.ReadValue<Vector2>());
    }

    private void OnEnable ()
    {
        OnFoot.Enable();
    }

    private void OnDisable()
    {
        OnFoot.Disable();
    }
}
