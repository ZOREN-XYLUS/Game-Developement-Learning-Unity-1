using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class InputForPlayer : MonoBehaviour
{
    public static InputForPlayer Instance{private set; get;}
    public event EventHandler OnJumpButtonPressed;
    public event EventHandler OnSprintButtonPressed;
    public event EventHandler OnSlidingButtonPressed;
    public event EventHandler OnCrouchButtonPressed;
    public event EventHandler OnAttackButtonPressed;
    public event EventHandler OnPickUpButtonPressed;
    public event EventHandler OnDropButtonPressed;
    private PlayerInputKeybinds inputs;
    private bool isSprintPressed = false;
    private void Awake()
    {
        Instance = this;
        inputs = new PlayerInputKeybinds();
    }
    private void Start()
    {
        inputs.Enable();
        inputs.Player.Jump.performed += JumpPressed;
        inputs.Player.Sprint.performed += SprintPressed;
        inputs.Player.Sliding.performed += SlidingPressed;
        inputs.Player.Crouch.performed += CrouchPressed;
        inputs.Player.Attack.performed += AttackPressed;
        inputs.Player.PickUp.performed += PickUppressed;
        inputs.Player.Drop.performed += DropPressed;
    }

    private void DropPressed(InputAction.CallbackContext context)
    {
        OnDropButtonPressed?.Invoke(this,EventArgs.Empty);
    }

    private void PickUppressed(InputAction.CallbackContext context)
    {
        OnPickUpButtonPressed?.Invoke(this,EventArgs.Empty);
    }

    private void AttackPressed(InputAction.CallbackContext context)
    {
        OnAttackButtonPressed?.Invoke(this,EventArgs.Empty);
    }

    private void CrouchPressed(InputAction.CallbackContext context)
    {
        OnCrouchButtonPressed?.Invoke(this,EventArgs.Empty);
    }

    private void SlidingPressed(InputAction.CallbackContext context)
    {
        OnSlidingButtonPressed?.Invoke(this,EventArgs.Empty);
    }

    private void SprintPressed(InputAction.CallbackContext context)
    {
        OnSprintButtonPressed?.Invoke(this,EventArgs.Empty);
    }

    public Vector2 Movement()
    {
        Vector2 movement = new Vector2(0,0);
        movement = inputs.Player.Movement.ReadValue<Vector2>();
        movement = movement.normalized;
        return movement;
    }

    private void JumpPressed(UnityEngine.InputSystem.InputAction.CallbackContext e)
    {
        OnJumpButtonPressed?.Invoke(this,EventArgs.Empty);
    }
}
//     [SerializeField] private Camera MainCamera;
//     [SerializeField] private float WalkSpeed = 5f;
//     [SerializeField] private float RunSpeed = 8f;
//     [SerializeField] private float JumpForce = 5f;
//     [SerializeField] private float Gravity = 20f;
//     [SerializeField] private float LookSensitivity = 0.2f;
//     [SerializeField] private float LookAngleMax = 90;
//     [SerializeField] private float LookAngleMin = -90;
//     [SerializeField]private PlayerInputKeybinds playerInput;
//     private InputAction Move;
//     private InputAction Jump;
//     private InputAction Run;
//     private InputAction Look;
//     private InputAction Crouch;
//     private CharacterController characterController;
//     private Vector3 MoveDirection = Vector3.zero;
//     private float CurrentMoveSpeed;
//     private bool IsJumped = false;
//     private float LookingAngle;

//     private void Start()
//     {

//         playerInput.Enable();

//         Move = playerInput.PlayerMovement.Movement;
//         Jump = playerInput.PlayerMovement.Jump;
//         Jump.started += Jumped;
//         CurrentMoveSpeed = WalkSpeed;
//         Cursor.lockState = CursorLockMode.Locked;
//         Cursor.visible = false;
//     }
//     private void Awake()
//     {
//         playerInput = new PlayerInputKeybinds();
//         characterController = GetComponent<CharacterController>();
//     }
//     private void Update()
//     {
//         Vector2 moveDirection = Move.ReadValue<Vector2>();
//         if(!characterController.isGrounded)
//         {
//             IsJumped = false;
//         }
//         Vector2 LookDirection = new Vector2(Mouse.current.delta.x.ReadValue(),Mouse.current.delta.y.ReadValue());
//         HandleMovement(moveDirection);
//         HandleLooking(LookDirection);
//     }
//     private void HandleMovement(Vector2 MoveVector)
//     {
//         Vector3 forward = transform.TransformDirection(Vector3.forward);
//         Vector3 right = transform.TransformDirection(Vector3.right);
//         float oldY = MoveDirection.y;
//         Vector2 newSpeed = new Vector2(CurrentMoveSpeed * MoveVector.y , CurrentMoveSpeed * MoveVector.x);
//         MoveDirection = (newSpeed.x * forward) + (newSpeed.y * right);
//         if(IsJumped && characterController.isGrounded)
//         {
//             MoveDirection.y = JumpForce;
//             IsJumped = false;
//         }
//         else
//         {
//             MoveDirection.y = oldY;
//         }
//         if(!characterController.isGrounded)
//         {
//             MoveDirection.y -= Gravity * Time.deltaTime;
//         }
//         characterController.Move(MoveDirection * Time.deltaTime);
//     }
//     private void HandleLooking(Vector2 lookDirection)
//     {
//         LookingAngle += -lookDirection.y * LookSensitivity;
//         LookingAngle = Mathf.Clamp(LookingAngle,LookAngleMin,LookAngleMax);
//         MainCamera.transform.localRotation = Quaternion.Euler(0,0,LookingAngle);
//         transform.rotation *= Quaternion.Euler(0,lookDirection.x * LookSensitivity,0);
//     }

//     private void Jumped(UnityEngine.InputSystem.InputAction.CallbackContext e)
//     {
//         IsJumped = true;
//     }

