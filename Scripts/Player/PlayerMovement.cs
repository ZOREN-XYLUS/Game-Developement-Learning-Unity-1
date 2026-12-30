using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]private InputForPlayer inputs;
    [SerializeField] private PlayerState playerState;
    [SerializeField] private float WalkingSpeed = 5f;
    [SerializeField] private float RunningSpeed = 10f;
    [SerializeField] private float Slidingspeed = 20f;
    [SerializeField] private float CrouchingSpeed = 2.5f;
    [SerializeField] private float JumpForce = 5f;
    [SerializeField] private float Gravity = 9.5f;
    [SerializeField] private float FallSpeed;
    [SerializeField] private float FallSpeedMin = 1;
    [SerializeField] private float SlidingMaxTime = 0.5f;
    private float StandingSpeed = 0f;
    private CharacterController characterController;
    private float CurrentSpeed;
    private bool isJumped;
    private Vector3 MoveDirection = Vector3.zero;
    private float SlidingTimer;
    private float previousY;
    private bool IsFalling;


    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Start()
    {   
        inputs.OnJumpButtonPressed += Jumping;
        inputs.OnSprintButtonPressed += Running;
        inputs.OnSlidingButtonPressed += Sliding;
        inputs.OnCrouchButtonPressed += Crouching;
    }

    private void Update()
    {
        CurrentSpeed = playerState.GetSpeed();
        if(playerState.isSliding())
        {
        SlidingTimer -=Time.deltaTime;
        if(SlidingTimer <= 0)
            {
                if(playerState.previousState != PlayerState.State.Sliding)
                {
                    playerState.state = playerState.previousState;
                }
                else
                {
                    playerState.state = PlayerState.State.Standing;
                }
            }
        }
        stateCheck();
        HandleMovement();
        if(characterController.isGrounded)
        {
            IsFalling = false;
            FallSpeed = FallSpeedMin;
        }
    }
    private void HandleMovement()
    {
        Vector2 movement = inputs.Movement();
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);
        Vector2 newSpeed = new Vector2(CurrentSpeed * movement.y, CurrentSpeed * movement.x);
        float oldy = MoveDirection.y;
        MoveDirection = (newSpeed.x * forward) + (newSpeed.y * right); 
        if(isJumped && characterController.isGrounded)
        {
            MoveDirection.y = JumpForce;
            isJumped = false;
        }
        else
        {
            MoveDirection.y = oldy;
            isJumped = false;
        }
        if(!characterController.isGrounded)
        {
            if(previousY > transform.position.y)
            {
                FallSpeed++;
            }
            MoveDirection.y -= (FallSpeed + Gravity) * Time.deltaTime;
            previousY = transform.position.y;
        }
        characterController.Move(MoveDirection * Time.deltaTime);
    }

    private void Jumping(object sender, EventArgs e)
    {
        if(!isJumped && !IsFalling)
        {
        FallSpeed = FallSpeedMin;
        isJumped = true;
        }
    }

    private void Sliding(object sender, EventArgs e)
    {
        if(playerState.previousState != PlayerState.State.Sliding && playerState.state == PlayerState.State.Running && !IsFalling)
        {
        playerState.previousState = playerState.state;
        SlidingTimer = SlidingMaxTime;
        playerState.state = PlayerState.State.Sliding;
        }
    }

    private void Crouching(object sender, EventArgs e)
    {
        if(playerState.state != PlayerState.State.crouching)
        {
            playerState.previousState = playerState.state;
            playerState.state = PlayerState.State.crouching;
        }
        else
        {
            if(playerState.previousState == PlayerState.State.Sliding)
            {
                playerState.state = PlayerState.State.Running;
                playerState.previousState = PlayerState.State.crouching;
            }
            playerState.state = playerState.previousState;
        }
    }
    private void Running(object sender, EventArgs e)
    {
        if(playerState.state != PlayerState.State.Running)
        {
            playerState.state = PlayerState.State.Running;
        }
        else
        {
            playerState.state = PlayerState.State.Walking;
        }
    }
    private void stateCheck()
    {
        Vector2 walking = inputs.Movement();
        if(walking != Vector2.zero && playerState.state != PlayerState.State.Running && playerState.state != PlayerState.State.Sliding && playerState.state != PlayerState.State.crouching)
        {
            playerState.state = PlayerState.State.Walking;
        }
        else if(playerState.state != PlayerState.State.Running && playerState.state != PlayerState.State.Sliding && playerState.state != PlayerState.State.crouching)
        {
            playerState.state = PlayerState.State.Standing;
        }
        if(transform.position.y <= previousY)
        {
            IsFalling = true;
        }
        else
        {
            IsFalling = false;
        }

    }

}
