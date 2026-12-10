using UnityEngine;

public class PiercePowerUp : PowerUp
{

    protected override bool TryStorePowerUp(PowerUpInventory inventory)
    {
        return inventory.TryStorePierce();
    }
}
