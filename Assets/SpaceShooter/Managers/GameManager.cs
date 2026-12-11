using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("User Interface")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text levelText;

    [Header("Ship Upgrades")]
    [SerializeField] private Player playerLevel2;
    [SerializeField] private Player playerLevel3;
    [SerializeField, Min(1)] private int enemiesPerLevel = 2;
    [SerializeField] private AudioSource levelUpSFX;

    private int currentLevel = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        levelText.text = "Level: " + currentLevel;
    }

    // Mejora el Spaceship cuando elimines X enemigos
    public void CheckShipLevel(Player player, int score)
    {
        if (currentLevel == 1 && score == enemiesPerLevel && playerLevel2 != null)
        {
            currentLevel = 2;
            player.UpgradeShip(playerLevel2);
            ShowLevelUp();
        }
        else if (currentLevel == 2 && score == enemiesPerLevel * 2 && playerLevel3 != null)
        {
            currentLevel = 3;
            player.UpgradeShip(playerLevel3);
            ShowLevelUp();
        }
    }

    private void ShowLevelUp()
    {
        levelText.text = "Level: " + currentLevel;
        levelUpSFX.Play();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
