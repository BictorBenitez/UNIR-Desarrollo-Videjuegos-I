using System;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;


public class TwinBee : MonoBehaviour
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

    [Header("User Interface")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text scoreText;

    [SerializeField] private GameObject gameOverPanel;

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
        gameOverPanel.SetActive(false);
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
        UpdateUI();

        Debug.Log("Vidas Restantes" +  lives);

        if (lives <= 0)
        {
            Debug.Log("Game Over");

            // Eliminar el visual de la nave cuando pierde todas las vidas + Desactivar el collider
            GetComponentInChildren<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false; 

            // Muestra Menú Gamevover
            gameOverPanel.SetActive(true);
            // Para el juego
            Time.timeScale = 0f;

            
        }
    }

    // Sistema de puntuación al eliminar naves enemigas
    public void AddScore(int points)
    {
        score = score + points;
        UpdateUI();

        Debug.Log("Puntuación: " + score);
    }

    private void UpdateUI()
    {
        livesText.text = "Vidas: " + lives;
        scoreText.text = "Puntos: " + score;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
