using UnityEngine;

public class ShieldPowerUp : PowerUp
{

    protected override bool TryStorePowerUp(PowerUpInventory inventory)
    {
        return inventory.TryStoreShield();
    }
}
