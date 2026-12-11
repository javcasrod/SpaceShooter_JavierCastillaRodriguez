using UnityEngine;

public class KamikazeEnemy : EnemyBase
{

    [Header("Movement")]
    [SerializeField] private float horizontalSpeed = -5f;
    [SerializeField] private float changeDirectionTime = 0.1f;
    private float timer;
    private int direction = 1;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= changeDirectionTime)
        {
            direction *= -1;
            timer = 0f;
        }
        transform.position += (Vector3.up * speed + Vector3.left * direction * horizontalSpeed) * Time.deltaTime;
    }
}