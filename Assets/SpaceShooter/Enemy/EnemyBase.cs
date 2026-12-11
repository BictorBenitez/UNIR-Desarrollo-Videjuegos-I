using UnityEngine;
using System.Collections;

public class EnemyBase : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private int lives = 1;
    [SerializeField] private int points = 10;
    [SerializeField] private float Speed = 10f;
    [SerializeField] private float LifeTime = 10f;

    [Header("Shooting")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float shotDelay = 1f;

    // 
    [SerializeField] private float entryHeight = 5f;

    private bool hasStartedShooting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, LifeTime);
      
    }
    void Update()
    {   // Movimiento enemigo hacia abajo
        transform.position += Vector3.down * Time.deltaTime * Speed;

        // Empieza a disparar cuando entre a la pantalla
        if (transform.position.y <= entryHeight && hasStartedShooting == false)
        {
            hasStartedShooting = true;
            StartCoroutine(ShotCoroutine());
        }
    }
    private IEnumerator ShotCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(shotDelay);
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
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

    // Player pierde vida si el enemigo lo toca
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
