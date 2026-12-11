using System.Collections;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [SerializeField] protected float speed = -3f;
    [SerializeField] protected float lifetime = 10f;

    [Header("Shot")]
    [SerializeField] protected GameObject shotPrefab;
    [SerializeField] protected GameObject spawnPoint;
    [SerializeField] protected bool canShot = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        if (lifetime > 0)
        {
            Destroy(gameObject, lifetime);
        }
        if (canShot)
        {
            StartCoroutine(SpawnShots());
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("PlayerShot"))
        {
            Shot shot = other.GetComponent<Shot>();
            if (shot.isPiercing)
            {
                Die();
            } else
            {
                Destroy(other.gameObject);
                Die();
            }
        } else if (other.CompareTag("Player"))
        {
            Die();
        }
    }

    private void Die()
    {
        LevelManager.Instance?.RegisterEnemyDefeated();
        Destroy(gameObject);
    }

    protected virtual IEnumerator SpawnShots()
    {
        yield return new WaitForSeconds(0.5f);
        while (true)
        {
            Instantiate(shotPrefab, spawnPoint.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }
    }
}
