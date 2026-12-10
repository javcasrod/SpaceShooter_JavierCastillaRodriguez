using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;

    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);

            int randIndex = Random.Range(0, enemyPrefabs.Length);

            float randX = Random.Range(-8.5f, 7.5f);
            Vector3 instantiationPosition = new Vector3(randX, transform.position.y, 0f);

            Instantiate(enemyPrefabs[randIndex], instantiationPosition, Quaternion.identity);
        }
    }
}
