using UnityEngine;

public class HealPowerUp : PowerUp
{
    protected override void ApplyPowerUp(GameObject character)
    {
        Player player = character.GetComponent<Player>();

        if (player != null)
        {
            if (player.lifes < 3)
            {
                player.lifes++;
            }
        }
    }
}
