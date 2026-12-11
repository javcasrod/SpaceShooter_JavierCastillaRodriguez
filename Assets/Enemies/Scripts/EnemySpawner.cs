using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private float baseSpawnInterval = 2.4f;
    [SerializeField] private float spawnReductionPerLevel = 0.2f;
    [SerializeField] private float minSpawnInterval = 1f;

    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            int currentLevel = LevelManager.Instance != null ? LevelManager.Instance.CurrentLevel : 1;

            float spawnInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - (currentLevel - 1) * spawnReductionPerLevel);

            yield return new WaitForSeconds(spawnInterval);

            if (enemyPrefabs.Length == 0) continue;

            int availableEnemies = Mathf.Min(currentLevel, enemyPrefabs.Length);
            int randIndex = Random.Range(0, availableEnemies);

            float randX = Random.Range(-8.5f, 7.5f);
            Vector3 instantiationPosition = new Vector3(randX, transform.position.y, 0f);

            Instantiate(enemyPrefabs[randIndex], instantiationPosition, Quaternion.identity);
        }
    }
}
