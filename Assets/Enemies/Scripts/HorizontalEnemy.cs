using UnityEngine;

public class HorizontalEnemy : EnemyBase
{
    [Header("Movement")]
    [SerializeField] private float horizontalSpeed = -3f;
    [SerializeField] private float minX = -8.5f;
    [SerializeField] private float maxX = 8.5f;
    private int direction = 1;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * direction * Time.deltaTime * horizontalSpeed;
        if (transform.position.x >= maxX)
        {
            direction = -1;
        } else if (transform.position.x <= minX)
        {
            direction = 1;
        }
    }
}
