using UnityEngine;

public class ShieldPowerUp : PowerUp
{
    protected override void ApplyPowerUp(GameObject character)
    {
        Debug.Log("Escudo recogido");
        Player player = character.GetComponent<Player>();

        if (player != null)
        {
            player.hasShield = true;
            Debug.Log("Escudo activado: " + player.hasShield);
        }
        else
        {
            Debug.LogError("No se encuentra el script Player");
        }
    }
}
