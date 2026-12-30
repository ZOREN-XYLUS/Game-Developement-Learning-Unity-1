using System.Security.Cryptography;
using UnityEngine;

public class Ammo : MonoBehaviour
{
    [SerializeField] private int speed = 10;
    private bool isFired = false;
    public void Fired(GunWeaponScript gun)
    {
        transform.forward = gun.GetForward();
        isFired = true;
    }

    private void Update()
    {
        if(isFired)
        {
            transform.position = transform.position + transform.forward * Time.deltaTime *  speed;
            bool IsHit= Physics.Raycast(transform.position,transform.forward,.1f);
            if(IsHit)
            {
                Destroy(gameObject);
            }
        }
    }
}
