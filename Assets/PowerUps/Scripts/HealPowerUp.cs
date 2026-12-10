using UnityEngine;

public class HealPowerUp : PowerUp
{

    protected override bool TryStorePowerUp(PowerUpInventory inventory)
    {
        return inventory.TryStoreHeal();
    }
}
