using System;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private Player Player;

    private Animator animator;


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.SetBool("isPlayerStanding",Player.GetPlayerState().isStanding());
    }
    
}
