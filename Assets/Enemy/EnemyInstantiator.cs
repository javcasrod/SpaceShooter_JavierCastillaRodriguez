using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRigt;
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);

            float randX = Random.Range(topLeft.position.x, bottomRigt.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRigt.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
        }
    }
}
