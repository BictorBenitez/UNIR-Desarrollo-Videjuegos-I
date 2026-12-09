using UnityEngine;

public class Shot : MonoBehaviour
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
}
