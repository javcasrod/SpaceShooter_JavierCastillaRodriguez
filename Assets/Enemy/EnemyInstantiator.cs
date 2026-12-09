using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;

    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);

            float randX = Random.Range(-8.5f, 7.5f);
            Vector3 instantiationPosition = new Vector3(randX,transform.position.y , 0f);

            Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
        }
    }
}
