using System.Collections;
using UnityEngine;

public class BurstEnemy : EnemyBase
{
    [Header("Burst Shot")]
    [SerializeField] private float shotInterval = 0.15f;
    [SerializeField] private float burstCooldown = 4f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        StartCoroutine(ShootBurst());
    }

    IEnumerator ShootBurst()
    {
        while (true)
        {
            for (int i = 0; i < 3; i++)
            {
                Instantiate(shotPrefab, spawnPoint.transform.position, Quaternion.identity);
                yield return new WaitForSeconds(shotInterval);
            }
            yield return new WaitForSeconds(burstCooldown);
        }
    }
}
