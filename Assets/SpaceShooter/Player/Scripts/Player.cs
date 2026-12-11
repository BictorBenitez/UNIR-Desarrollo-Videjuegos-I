using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;


public class Player : MonoBehaviour
{
    [Header ("Prefabs")]   
    [SerializeField] GameObject shotPrefab;
    [SerializeField] GameObject shieldVisual;
    [SerializeField] Transform shotPosition;

    [Header("Weapon")]
    [SerializeField] private Transform shotPositionLeft;
    [SerializeField] private Transform shotPositionRight;
    [SerializeField] private Transform shotPositionMiddle;


    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference shield;

    [Header("Player Stats")]
    [SerializeField] private int lives = 3;
    [SerializeField] private int speed = 3;
    [SerializeField] private int score = 0;

    [Header("Shield")]
    [SerializeField] private UnityEngine.UI.Slider shieldBar;
    [SerializeField] private float shieldCooldown = 3f;
    [SerializeField] private float shieldCooldownRemaining = 0f;

    [Header("User Interface")]
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Managers")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioSource damageSound;

    [Header("Shield Audio")]
    [SerializeField] private AudioSource shieldActivatedSFX;
    [SerializeField] private AudioSource shieldBrokenSFX;

    // Los limites del mapa de movimiento
    private float minX;
    private float maxX;
    private float minY;
    private float maxY;

    // Guarda movimiento, disparo y escudo
    private Vector2 rawMovement;
    private bool mustShot = false;
    private bool activatedShield = false;

    // Movimiento del Player
    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
      
        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;

        // Permite escudo
        if (shield != null && shield.action != null)
        {
            shield.action.Enable();
            shield.action.started += OnShield;
        }
        
    }

    // Prepara al player al iniciar el juego
    void Start()
    {
        // Esconde el Escudo al iniciar
        shieldVisual.SetActive(false);

        // Ajustar personaje para que no salga limites de la cámara
        Camera cam = Camera.main;
        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        Vector3 size = GetComponentInChildren<SpriteRenderer>().bounds.extents;

        minX = cam.transform.position.x - width + size.x;
        maxX= cam.transform.position.x + width - size.x;
        minY = cam.transform.position.y - height + size.y;
        maxY = cam.transform.position.y + height - size.y;

        shieldVisual.SetActive(activatedShield);
        if (activatedShield)
        {
            shieldBar.value = 0f;
        }
        else
        {
            shieldBar.value = 1f - (shieldCooldownRemaining / shieldCooldown);
        }
        UpdateUI();
    }

    // Dispara cuando el jugador aprieta el botón de Shot
    void Update()
    {
        if (lives <= 0)
        {
            return;
        }

        // Rellena la barra de escudo mientras este en cooldown
        if (shieldCooldownRemaining > 0f)
        {
            shieldCooldownRemaining = shieldCooldownRemaining - Time.deltaTime;

            if (shieldCooldownRemaining < 0f)
            {
                shieldCooldownRemaining = 0f;
            }

            shieldBar.value = 1f - (shieldCooldownRemaining / shieldCooldown);
        }

        if (mustShot)
        {
            mustShot = false;
            FireShots();
        }
        
    }

    // Disparo doble cuando sea el nivel correspondiente
    private void FireShots()
    {
        if (shotPositionLeft != null && shotPositionRight != null)
        {
            Instantiate(shotPrefab, shotPositionLeft.position, Quaternion.identity);
            Instantiate(shotPrefab, shotPositionRight.position, Quaternion.identity);

            if (shotPositionMiddle != null)
            {
                Instantiate(shotPrefab, shotPositionMiddle.position, Quaternion.identity);
            }

        }

        else
        {
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
    }

    private void FixedUpdate()
    {
        Vector3 position = transform.position;
        position += (Vector3)(rawMovement * speed) * Time.fixedDeltaTime;

        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);

        transform.position = position;

    }

    // Quita los controles del player
    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shot.action.started -= OnShot;

        if (shield != null && shield.action != null)
        {
            shield.action.started -= OnShield;
            shield.action.Disable();
        }
    }


    // Dirección del movimiento
    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawMovement = ctx.ReadValue<Vector2>();
    }

    // Disparar
    private void OnShot(InputAction.CallbackContext context)
    {
        mustShot = true;
    }

    private void OnShield(InputAction.CallbackContext context)
    {
        // Comprueba si puede activar el escudo
        if (lives <= 0 || activatedShield || shieldCooldownRemaining > 0)
              
        {
            return;
        }

        activatedShield = true;
        shieldVisual.SetActive(true);
        shieldBar.value = 0f;
        shieldActivatedSFX.Play();

    }

    // Recupera una carga cuando el jugador coge el power up de Energía
    public bool RechargeShield()
    {
        if (lives <= 0 || activatedShield || shieldCooldownRemaining <= 0f)
        {
            return false;
        }

        shieldCooldownRemaining = 0f;
        shieldBar.value = 1f;
        return true;
    }

    // Sirve para quitar vidas al jugador por contacto o por EnemyShots
    public void TakeDamage()
    {
        if (lives <= 0)
        {
            return;
        }

        // Absorbe daño si tiene el escudo activado y se rompe el escudo + Sonido Escudo Roto
        if (activatedShield)
        {
            activatedShield = false;
            shieldVisual.SetActive(false);
            shieldBrokenSFX.Play();
            shieldCooldownRemaining = shieldCooldown;
            return;
        }

        // Perder vidas y se updatea en el HUD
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

    // Remplaza el Spaceship cuando consigue el objetivo de nivel
    public void UpgradeShip(Player nextShipPrefab)
    {
        // Guarda la posición de la nave antes de subir de nivel
        Vector3 upgradePosition = transform.position;
        Quaternion upgradeRotation = transform.rotation;
        Vector2 previousMovement = rawMovement;

        // Guarda el cooldown Shield de la anterior Nave
        float remainingFraction = shieldCooldownRemaining / shieldCooldown;

        Debug.Log("Old ship position: " + upgradePosition);

        // Desconecta la nave anterior antes de poner la nueva
        gameObject.SetActive(false);

        // Crea la nave nueva
        Player nextShip = Instantiate(nextShipPrefab, upgradePosition, upgradeRotation);

        // Mantén su movimiento y stats actual de la anterior nave
        nextShip.rawMovement = previousMovement;
        nextShip.lives = lives;
        nextShip.score = score;

        // Conecta la nueva nave al GameManager
        nextShip.gameManager = gameManager;
        nextShip.livesText = livesText;
        nextShip.scoreText = scoreText;
        nextShip.shieldBar = shieldBar;

        // Aplica el Shield en caso que lo tuviera la anterior
        nextShip.activatedShield = activatedShield;
        nextShip.shieldCooldownRemaining = remainingFraction * nextShip.shieldCooldown;

        Debug.Log("New ship position: " + nextShip.transform.position);

        // Elimina la old Spaceship
        Destroy(gameObject);
    }

    // Sistema de puntuación al eliminar naves enemigas
    public void AddScore(int points)
    {
        score = score + points;
        UpdateUI();

        // Debug.Log("Score: " + score);
        gameManager.CheckShipLevel(this, score);
    }

    private void UpdateUI()
    {
        livesText.text = "Lives: " + lives;
        scoreText.text = "Score: " + score;
    }
}
