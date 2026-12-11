using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    // Velocidad del loop
    [SerializeField] private float scrollSpeed = 1f;

    //Setea el background
    private Transform secondBackground;
    private float backgroundHeight;
    private float startY;

    void Start()
    {
        // Primer fondo
        SpriteRenderer firstRenderer = GetComponent<SpriteRenderer>();
        backgroundHeight = firstRenderer.bounds.size.y;
        startY = transform.position.y;

        // Segundo fondo
        GameObject copy = new GameObject("BackgroundGameCopy");
        secondBackground = copy.transform;
        secondBackground.localScale = transform.localScale;
        secondBackground.position = transform.position + Vector3.up * backgroundHeight;

        // Vuelve el segundo fondo como el primero
        SpriteRenderer secondRenderer = copy.AddComponent<SpriteRenderer>();
        secondRenderer.sprite = firstRenderer.sprite;
        secondRenderer.sharedMaterial = firstRenderer.sharedMaterial;
        secondRenderer.sortingLayerID = firstRenderer.sortingLayerID;
        secondRenderer.sortingOrder = firstRenderer.sortingOrder;
    }

    // Update is called once per frame
    void Update()
    {
        
        // Mover Background
        Vector3 movement = Vector3.down * scrollSpeed* Time.deltaTime;
        transform.position += movement;
        secondBackground.position += movement;

        // Loop
        if (transform.position.y <= startY - backgroundHeight)
        {
            transform.position = secondBackground.position + Vector3.up * backgroundHeight;
        
        }

        if (secondBackground.position.y <= startY - backgroundHeight)
        {
            secondBackground.position = transform.position + Vector3.up * backgroundHeight;
        }
    }
}
