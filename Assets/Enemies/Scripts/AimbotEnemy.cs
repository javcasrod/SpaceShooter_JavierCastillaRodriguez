using System.Collections;
using UnityEngine;

public class AimbotEnemy : EnemyBase
{
    [SerializeField] private Transform visuals;

    [Header("AimedShot")]
    [SerializeField] private Transform player;

    protected override void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        base.Start();
    }

    protected override IEnumerator SpawnShots()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            Vector3 direction = player.position - spawnPoint.transform.position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle + 90f);

            PlayEnemyShootSound();
            GameObject newShot = Instantiate(shotPrefab, spawnPoint.transform.position, Quaternion.identity);
            
            AimedShot aimedShot = newShot.GetComponent<AimedShot>();
            aimedShot.SetDirection(direction);

            yield return new WaitForSeconds(5f);
        }
    }
}
