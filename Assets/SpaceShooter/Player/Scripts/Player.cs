using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UIElements;


public class Player : MonoBehaviour
{
    [Header ("Prefabs")]   
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("Player Stats")]
    [SerializeField] private int lives = 3;
    [SerializeField] private int speed = 3;
    [SerializeField] private int score = 0;
    [SerializeField] private float bombDelay = 1;


    [Header("User Interface")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Managers")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioSource damageSound;

    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    private void Awake()
    {
        
    }
    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Ajustar personaje para que no salga limites de la cámara
        Camera cam = Camera.main;

        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        Vector3 size = GetComponentInChildren<SpriteRenderer>().bounds.extents;

        minX = cam.transform.position.x - width + size.x;
        maxX= cam.transform.position.x + width - size.x;

        minY = cam.transform.position.y - height + size.y;
        maxY = cam.transform.position.y + height - size.y;

        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (lives <= 0)
        {
            return;
        }

        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
        //transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;
    }

    private void FixedUpdate()
    {
        transform.position += (Vector3)(rawMovement * speed) * Time.deltaTime;

        Vector3 position = transform.position;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;

    }
    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;
    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    // Sirve para quitar vidas al jugador
    public void TakeDamage()
    {
        lives = lives - 1;
        damageSound.Play();
        UpdateUI();

        Debug.Log("Vidas Restantes" +  lives);

        if (lives <= 0)
        {
            Debug.Log("Game Over");

            gameManager.GameOver();
            Destroy(gameObject);
            
        }
    }

    // Sistema de puntuación al eliminar naves enemigas
    public void AddScore(int points)
    {
        score = score + points;
        UpdateUI();

        Debug.Log("Score: " + score);
    }

    private void UpdateUI()
    {
        livesText.text = "Lives: " + lives;
        scoreText.text = "Score: " + score;
    }
}
