using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] protected float speed = 5f;
    [SerializeField] protected float lifeTime = 5f;
    public bool isPiercing = false;

    protected Vector3 direction = Vector3.up;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        transform.position += transform.up * Time.deltaTime * speed;
    }

    public void SetPiercing(bool value)
    {
        isPiercing = value;
    }
}
