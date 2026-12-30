using UnityEditor.Search;
using UnityEngine;

public class GunWeaponScript : Items , IAttackAbles 
{
    [SerializeField] private Ammo bullet;
    [SerializeField] private Transform nozzle;
    [SerializeField] private int numberOfAmmo = 6;

    public void AttackTrigger(Player player)
    {
        if(numberOfAmmo > 0)
        {
            this.transform.forward = player.transform.forward;
            Transform spawn = Instantiate(bullet.transform,nozzle.transform.position,player.GetLookingAxisY().transform.localRotation);
            Ammo ammo = spawn.GetComponent<Ammo>();
            ammo.Fired(this);
        }
    }
    private void Update()
    {
        InWorld();
        if(player != null)
        {
            transform.forward =  player.transform.forward;
            transform.localRotation = player.GetLookingAxisY().transform.localRotation;
            nozzle.transform.localRotation   = player.GetLookingAxisY().transform.localRotation;
        }
    }
    public Vector3 GetForward()
    {
        return player.GetLookingAxisY().transform.forward;
    }
}
