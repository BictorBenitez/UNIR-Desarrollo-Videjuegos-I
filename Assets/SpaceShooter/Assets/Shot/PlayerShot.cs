using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    [SerializeField] private float Speed = 5f;
    [SerializeField] private float LifeTime = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, LifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * Speed;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyBase enemy = collision.GetComponent<EnemyBase>();

        if (enemy != null)
        {
            enemy.TakeDamage();
            Destroy(gameObject);

        }



    }
}
