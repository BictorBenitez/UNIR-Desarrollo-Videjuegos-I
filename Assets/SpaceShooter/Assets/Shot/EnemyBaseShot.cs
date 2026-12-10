using UnityEngine;

public class EnemyBaseShot : MonoBehaviour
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
        transform.position += Vector3.down * Time.deltaTime * Speed;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            player.TakeDamage();
            Destroy(gameObject);

        }



    }
}
