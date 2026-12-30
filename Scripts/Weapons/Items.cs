using UnityEngine;

public class Items : MonoBehaviour
{
    public IItemHolder iItemHolder;
    public Player player;
    public CharacterController characterController;
    

    private void Update()
    {
        InWorld();
    }
    public Items GetItem()
    {
        return this;
    }

    public void SetItemHolder(IItemHolder itemHolder)
    {
        if(itemHolder is Player)
        {
            player = itemHolder as Player;
            return;
        }
        iItemHolder = itemHolder;
        player = null;
    }
    public void ChangeItemHolder(IItemHolder itemHolder)
    {
        if(itemHolder != null)
        {
            SetItemHolder(itemHolder);
            return;
        }
        iItemHolder = null;
        player = null;
    }

    public void InWorld()
    {
        if(player == null && iItemHolder == null)
        {
            if(!Physics.Raycast(transform.position,-transform.up,.1f))
            {
                transform.position = new Vector3(transform.position.x,transform.position.y - 1 *Time.deltaTime * 5,transform.position.z);
            }
        }
    }
}
