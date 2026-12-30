using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public enum State
    {
        Walking,
        Running,
        Sliding,
        Standing,
        crouching,
    }

    public State state { get; set; }

    public State previousState { get; set; }
    private int speed;

    private void Awake()
    {
        state = State.Standing;
    }


    private void Update()
    {
        switch (state)
        {
            case State.Standing:
            speed = 0;
                break;
            case State.Walking:
            speed = 5;
                break;
            case State.Running:
            speed = 10;
                break;
            case State.Sliding:
            speed = 20;
                break;
            case State.crouching:
            speed = 3;
                break;
        }
    }







    public bool isWalking()
    {
        return state == State.Walking;
    }
    public bool isStanding()
    {
        return state == State.Standing;
    }

    public bool isRunning()
    {
        return state == State.Running;
    }

    public bool isSliding()
    {
        return state == State.Sliding;
    }

    public bool isCrouching()
    {
        return state == State.crouching;
    }

    public int GetSpeed()
    {
        return speed;
    }
    public PlayerState GetState()
    {
        return this;
    }
}
