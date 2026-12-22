using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput.OnFootActions onFoot;
    public PlayerMotor motor;
    public PlayerLook look;
    public PlayerShooting shooting;
    public AudioClip combatSong;
    public AudioSource musicPlayer;
    public CanvasManager canvasManager;
    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        shooting = GetComponent<PlayerShooting>();
        onFoot.Jump.performed += ctx => motor.Jump();
    }
    void Update()
    {
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());

        if (shooting.canFire && Input.GetMouseButtonDown(0))
        {
            if (musicPlayer.clip != combatSong)
            {
                canvasManager.ActivateCombat();

                musicPlayer.Stop();
                musicPlayer.clip = combatSong;
                musicPlayer.Play();
            }

            shooting.canFire = false;
            StartCoroutine(shooting.Shooting());
        }
    }
    void FixedUpdate()
    {
        // motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }
    void LateUpdate()
    {
        // look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }
    private void OnEnable()
    {
        onFoot.Enable();
    }
    private void OnDisable()
    {
        onFoot.Disable();
    }
}