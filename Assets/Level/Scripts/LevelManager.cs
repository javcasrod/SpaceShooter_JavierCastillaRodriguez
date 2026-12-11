using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    [SerializeField] private int enemiesPerLevel = 10;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI enemiesText;

    public int CurrentLevel { get; private set; } = 1;
    public int EnemiesDefeated { get; private set; } = 0;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void RegisterEnemyDefeated()
    {
        EnemiesDefeated++;

        if (EnemiesDefeated % enemiesPerLevel == 0)
        {
            CurrentLevel++;
        }

        UpdateUI();
    }
    private void UpdateUI()
    {
        levelText.text = "Nivel: " + CurrentLevel;
        enemiesText.text = "Enemigos derrotados: " + EnemiesDefeated;
    }
}
