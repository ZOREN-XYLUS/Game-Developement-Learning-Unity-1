using UnityEngine;

public class Sword : MonoBehaviour, IAttackAbles
{
    private Player player;
    public void AttackTrigger(Player player)
    {
        
    }

    public void WeaponEquiped(Player players)
    {
        player = players;
    }
}
