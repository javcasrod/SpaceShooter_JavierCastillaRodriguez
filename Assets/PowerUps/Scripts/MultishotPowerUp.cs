using UnityEngine;

public class MultishotPowerUp : PowerUp
{
    protected override void ApplyPowerUp(GameObject character)
    {
        Player player = character.GetComponent<Player>();

        if (player != null)
        {
            player.ActivateMultishot();
        }
    }
}
