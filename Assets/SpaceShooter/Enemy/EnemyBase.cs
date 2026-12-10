using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private int lives = 1;
    [SerializeField] private int points = 10;
    [SerializeField] private float Speed = 10f;
    [SerializeField] private float LifeTime = 10f;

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

    public void TakeDamage()
    {
        // Evita recibir daño si el enemigo ya está muerto
        if (lives <= 0)
        {
            return;
        }
        lives = lives - 1;

        if (lives <= 0)
        {
            // Suma los puntos al jugador cuando es destruido
            Player player = FindAnyObjectByType<Player>();

            if (player != null)
            {
                player.AddScore(points);
            }

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("He chocado con: " + collision.gameObject.name);

        Player player = collision.GetComponent<Player>();

        if (player != null)
        {
            player.TakeDamage();
            Destroy(gameObject);    
        }

    }

}
