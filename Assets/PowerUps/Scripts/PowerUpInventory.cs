using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PowerUpInventory : MonoBehaviour
{
    [SerializeField] private Player player;

    [Header("PowerUp UI")]
    [SerializeField] private Image shieldIcon;
    [SerializeField] private Image pierceIcon;
    [SerializeField] private Image healIcon;
    [SerializeField] private Image multishotIcon;

    [Header("PowerUp Inventory")]
    private bool shieldStored = false;
    private bool pierceStored = false;
    private bool healStored = false;
    private bool multishotStored = false;

    [Header("Input Actions")]
    [SerializeField] InputActionReference shield;
    [SerializeField] InputActionReference pierce;
    [SerializeField] InputActionReference heal;
    [SerializeField] InputActionReference multishot;

    private void OnEnable()
    {
        shield.action.Enable();
        pierce.action.Enable();
        heal.action.Enable();
        multishot.action.Enable();

        shield.action.performed += OnActivateShield;
        pierce.action.performed += OnActivatePierce;
        heal.action.performed += OnActivateHeal;
        multishot.action.performed += OnActivateMultishot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateIcons();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnDisable()
    {
        shield.action.Disable();
        pierce.action.Disable();
        heal.action.Disable();
        multishot.action.Disable();

        shield.action.performed -= OnActivateShield;
        pierce.action.performed -= OnActivatePierce;
        heal.action.performed -= OnActivateHeal;
        multishot.action.performed -= OnActivateMultishot;
    }

    public bool TryStoreShield()
    {
        if (shieldStored) return false;
        shieldStored = true;
        player.PlayPowerUpPickupSound();
        UpdateIcons();
        return true;
    }

    public bool TryStorePierce()
    {
        if (pierceStored) return false;
        pierceStored = true;
        player.PlayPowerUpPickupSound();
        UpdateIcons();
        return true;
    }

    public bool TryStoreHeal()
    {
        if (healStored) return false;
        healStored = true;
        player.PlayPowerUpPickupSound();
        UpdateIcons();
        return true;
    }

    public bool TryStoreMultishot()
    {
        if (multishotStored) return false;
        multishotStored = true;
        player.PlayPowerUpPickupSound();
        UpdateIcons();
        return true;
    }

    private void OnActivateShield(InputAction.CallbackContext ctx)
    {
        if (shieldStored)
        {
            player.CancelActivePowerUp();
            player.hasShield = true;
            player.SetShieldVisual(true);
            player.PlayPowerUpActivateSound();
            shieldStored = false;
            UpdateIcons();
        }
    }

    private void OnActivatePierce(InputAction.CallbackContext ctx)
    {
        if (pierceStored)
        {
            player.CancelActivePowerUp();
            player.ActivatePierce();
            player.PlayPowerUpActivateSound();
            pierceStored = false;
            UpdateIcons();
        }
    }

    private void OnActivateHeal(InputAction.CallbackContext ctx)
    {
        if (healStored && player.lifes < 3)
        {
            player.lifes++;
            healStored = false;
            player.PlayPowerUpActivateSound();
            UpdateIcons();
            player.UpdateLifesUI();
        }
    }

    private void OnActivateMultishot(InputAction.CallbackContext ctx)
    {
        if (multishotStored)
        {
            player.CancelActivePowerUp();
            player.ActivateMultishot();
            player.PlayPowerUpActivateSound();
            multishotStored = false;
            UpdateIcons();
        }
    }

    private void UpdateIcons()
    {
        SetIconState(shieldIcon, shieldStored);
        SetIconState(healIcon, healStored);
        SetIconState(pierceIcon, pierceStored);
        SetIconState(multishotIcon, multishotStored);
    }
    private void SetIconState(Image icon, bool hasPowerUp)
    {
        icon.color = hasPowerUp ? Color.white : Color.gray;
    }
}
