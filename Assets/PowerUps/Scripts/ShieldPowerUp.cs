using UnityEngine;

public class ShieldPowerUp : PowerUp
{
    protected override void ApplyPowerUp(GameObject character)
    {
        Player player = character.GetComponent<Player>();

        if (player != null)
        {
            player.hasShield = true;
        }
    }
}
