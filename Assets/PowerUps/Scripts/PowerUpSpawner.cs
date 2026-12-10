using System.Collections;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] powerUpPrefabs;

    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(15f);

            int randIndex = Random.Range(0, powerUpPrefabs.Length);

            float randX = Random.Range(-8.5f, 7.5f);
            Vector3 instantiationPosition = new Vector3(randX, transform.position.y, 0f);

            Instantiate(powerUpPrefabs[randIndex], instantiationPosition, Quaternion.identity);
        }
    }
}
