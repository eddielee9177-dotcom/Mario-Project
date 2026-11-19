using UnityEngine;

public class HealthPickup : Pickup
{
    public override void OnPlayerPickup(PlayerController player)
    {
        if (player != null)
        {
            player.Heal(1);
        }
    }
}
