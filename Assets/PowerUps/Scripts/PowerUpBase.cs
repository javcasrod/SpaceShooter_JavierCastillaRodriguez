using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private float speed = -3f;
    [SerializeField] private float lifetime = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PowerUpInventory inventory = other.GetComponent<PowerUpInventory>();
            if (inventory != null && TryStorePowerUp(inventory))
            {
                Destroy(this.gameObject);
            }
        }
    }

    protected virtual bool TryStorePowerUp(PowerUpInventory inventory)
    {
        return false;
    }
}
