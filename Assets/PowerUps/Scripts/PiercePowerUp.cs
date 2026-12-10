using UnityEngine;

public class PiercePowerUp : PowerUp
{
    protected override void ApplyPowerUp(GameObject character)
    {
        Player player = character.GetComponent<Player>();

        if (player != null)
        {
            player.ActivatePierce();
        }
    }
}
