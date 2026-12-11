using UnityEngine;

public class MultishotPowerUp : PowerUp
{

    protected override bool TryStorePowerUp(PowerUpInventory inventory)
    {
        return inventory.TryStoreMultishot();
    }
}
