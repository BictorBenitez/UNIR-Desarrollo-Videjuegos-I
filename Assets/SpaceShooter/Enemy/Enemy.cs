using UnityEngine;

public class Enemy : MonoBehaviour
{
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("He chocado con: " + collision.gameObject.name);

        TwinBee player = collision.GetComponent<TwinBee>();
        Shot shot = collision.GetComponent<Shot>();

        if (player != null)
        {
            player.TakeDamage();
        }

        else if (shot != null)
        {
            TwinBee ship = FindAnyObjectByType<TwinBee>();
            ship.AddScore(10);

            Destroy(shot.gameObject);
        }
            Destroy(gameObject);
    }

}
