using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("Lifes")]
    [SerializeField] public int lifes = 3;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;

    [Header("GameOver")]
    [SerializeField] private GameObject gameOverPanel;
    private bool isGameOver = false;

    [Header("Pause")]
    [SerializeField] private Pause pauseMenu;

    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;
    [SerializeField] private float shotCooldown = 0.3f;
    private float nextShotTime = 0f;

    [Header("PowerUps")]
    public bool hasShield = false;
    [SerializeField] private GameObject shieldVisual;
    public int pierceShots = 0;
    public bool hasMultishot = false;
    [SerializeField] private TextMeshProUGUI pierceText;
    [SerializeField] private float multishotDuration = 4f;
    [SerializeField] private TextMeshProUGUI multishotText;
    private float multishotTimeRemaining;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference pause;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playerShootSound;
    [SerializeField] private AudioClip playerDamageSound;
    [SerializeField] private AudioClip powerUpPickupSound;
    [SerializeField] private AudioClip shieldHitSound;
    [SerializeField] private AudioClip powerUpActivateSound;

    private void Awake()
    {
        
    }

    private void OnEnable()
    {
        move.action.Enable();
        pause.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        pause.action.performed += OnPause;

        shot.action.started += OnShot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateLifesUI();
        pierceText.gameObject.SetActive(false);
        multishotText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (mustShot)
        {
            mustShot = false;
            Shot();
        }
    }

    private void FixedUpdate()
    {
        Vector3 movement = (Vector3)(rawMovement * 7f) * Time.deltaTime;
        
        transform.position += movement;
        float xClamped = Mathf.Clamp(transform.position.x, -8.5f, 8.5f);
        float yClamped = Mathf.Clamp(transform.position.y, -4.5f, 4.5f);
        transform.position = new Vector3(xClamped, yClamped, 0);
    }

    private void OnDisable()
    {
        move.action.Disable();
        pause.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        pause.action.performed -= OnPause;

        shot.action.started -= OnShot;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    private void OnPause(InputAction.CallbackContext ctx)
    {
        if (isGameOver) return;

        pauseMenu.TogglePause();
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext obj)
    {
        if (Time.time >= nextShotTime)
        {
            mustShot = true;
            nextShotTime = Time.time + shotCooldown;
        }
    }

    private void Shot()
    {
        audioSource.PlayOneShot(playerShootSound, 0.3f);
        if (hasMultishot)
        {
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0, 0, 20));
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            Instantiate(shotPrefab, shotPosition.position, Quaternion.Euler(0, 0, -20));
        }
        else
        {
            GameObject newShot = Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            if (pierceShots > 0)
            {
                newShot.GetComponent<Shot>().SetPiercing(true);
                pierceShots -= 1;
                UpdatePierceUI();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;

        if (other.gameObject.CompareTag("EnemyShot") || other.gameObject.CompareTag("Enemy") 
            || other.gameObject.CompareTag("KamikazeEnemy"))
        {
            Destroy(other.gameObject);
            if (hasShield)
            {
                PlayShieldHitSound();
                hasShield = false;
                SetShieldVisual(false);
            } else
            {
                lifes = Mathf.Max(0, lifes - (other.CompareTag("KamikazeEnemy") ? 2 : 1));
                UpdateLifesUI();
                audioSource.PlayOneShot(playerDamageSound);
            }
        }

        if (lifes <= 0)
        {
            GameOver();
        }
    }

    public void UpdateLifesUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < lifes ? heartFull : heartEmpty;
        }
    }

    public void SetShieldVisual(bool active)
    {
        shieldVisual.SetActive(active);
    }

    public void ActivatePierce()
    {
        pierceShots = 3;
        UpdatePierceUI();
    }
    private void UpdatePierceUI()
    {
        if (pierceText == null) return;

        pierceText.gameObject.SetActive(pierceShots > 0);

        if (pierceShots > 0)
            pierceText.text = pierceShots.ToString();
    }

    public void ActivateMultishot()
    {
        StopCoroutine(nameof(MultishotTimer));
        StartCoroutine(MultishotTimer());
    }

    IEnumerator MultishotTimer()
    {
        hasMultishot = true;
        multishotTimeRemaining = multishotDuration;
        UpdateMultishotUI();

        while (multishotTimeRemaining > 0)
        {
            UpdateMultishotUI();
            yield return null;
            multishotTimeRemaining -= Time.deltaTime;
        }
        hasMultishot = false;
        multishotTimeRemaining = 0;

        UpdateMultishotUI();
    }

    private void UpdateMultishotUI()
    {
        if (multishotText == null) return;

        multishotText.gameObject.SetActive(hasMultishot);

        if (hasMultishot)
            multishotText.text = multishotTimeRemaining.ToString("F1") + " s";
    }

    public void CancelActivePowerUp()
    {
        hasShield = false;
        SetShieldVisual(false);

        pierceShots = 0;
        UpdatePierceUI();

        hasMultishot = false;
        StopCoroutine(nameof(MultishotTimer));
        multishotTimeRemaining = 0;
        UpdateMultishotUI();
    }

    private void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
    }

    public void PlayPowerUpPickupSound()
    {
        if (audioSource != null && powerUpPickupSound != null)
            audioSource.PlayOneShot(powerUpPickupSound, 0.5f);
    }

    public void PlayShieldHitSound()
    {
        if (audioSource != null && shieldHitSound != null)
            audioSource.PlayOneShot(shieldHitSound, 0.1f);
    }

    public void PlayPowerUpActivateSound()
    {
        if (audioSource != null && powerUpActivateSound != null)
            audioSource.PlayOneShot(powerUpActivateSound);
    }
}
