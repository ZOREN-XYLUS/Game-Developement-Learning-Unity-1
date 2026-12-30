using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour, IItemHolder
{
    public Player player { get; set; }
    [SerializeField] private CinemachineCamera camera;

    [SerializeField] private Transform Hand;
    [SerializeField] private PlayerState playerState;

    private IAttackAbles weapon;
    private Items CurrentIItem;

    private void Awake()
    {
        player = this;
    }
    private void Start()
    {
        InputForPlayer.Instance.OnAttackButtonPressed += OnAttackButtonPressed;
        InputForPlayer.Instance.OnPickUpButtonPressed += OnPickUpButtonPressed;
        InputForPlayer.Instance.OnDropButtonPressed += OnDropButtonPressed;
    }


    private void Update()
    {
    }

    private void PickUpItems()
    {
        bool isSomeThing = Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, 6);
        if (isSomeThing)
        {
            if (hit.transform.TryGetComponent(out GunWeaponScript item))
            {
                
                SetItem(item);
            }
        }
    }
    public void DropItem()
    {
        if(Hand.childCount != 0)
        {
        Hand.GetComponentInChildren<Items>().ChangeItemHolder(null);
        Hand.DetachChildren();
        CurrentIItem = null;
        weapon = null;
        }
    }


    public void SetItem(Items iItems)
    {
        CurrentIItem = iItems;
        CurrentIItem.SetItemHolder(this);
        CurrentIItem.transform.SetParent(Hand);
        CurrentIItem.transform.localPosition = Vector3.zero;
        if (CurrentIItem is IAttackAbles)
        {
            weapon = CurrentIItem as IAttackAbles;
            CurrentIItem = null;
        }
    }

    private void Attack()
    {
        if(weapon != null)
        {
            weapon.AttackTrigger(this);
        }
    }
    private void OnAttackButtonPressed(object sender, EventArgs e)
    {
        Attack();
    }

    private void OnPickUpButtonPressed(object sender, EventArgs e)
    {
        PickUpItems();
    }
    private void OnDropButtonPressed(object sender, EventArgs e)
    {
        DropItem();
    }
    public CinemachineCamera GetLookingAxisY()
    {
        return camera;
    }
    public PlayerState GetPlayerState()
    {
        return playerState;
    }
}
