using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject mainMenu;
    public Spawner spawner;
    public PlayerControl player;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI scoreText;

    [Header("����")]
    public GameObject bossPrefab;
    public int scoreToBossMin = 20; // минимум очков для босса
    public int scoreToBossMax = 30; // максимум очков для босса
    private int nextBossScore;
    public bool isBossFight = false;

    [Header("��������")]
    public float worldSpeed = 0.3f;
    public static float GameSpeed;
    public static float worldSpeedMultiplier = 1f; // множитель скорости мира (для замедления)

    private int score = 0;

    void Start()
    {
        Time.timeScale = 1f;
        GameSpeed = worldSpeed;
        nextBossScore = Random.Range(scoreToBossMin, scoreToBossMax + 1);

        if (mainMenu) mainMenu.SetActive(true);
        if (player) player.enabled = false;
        UpdateScoreDisplay();
    }

    void Update()
    {
        GameSpeed = worldSpeed * worldSpeedMultiplier;
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
    }

    public void StartGame()
    {
        if (mainMenu) mainMenu.SetActive(false);
        if (player) player.enabled = true;
        if (spawner) spawner.ActivateSpawner();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreDisplay();
        if (score >= nextBossScore && !isBossFight) StartBossFight();
    }
    
    public int GetScore()
    {
        return score;
    }

    void StartBossFight()
    {
        isBossFight = true;
        worldSpeed = 0.2f;
        if (spawner) spawner.enabled = false;
        Invoke("SpawnBoss", 2f);
    }

    void SpawnBoss()
    {
        Instantiate(bossPrefab, new Vector3(0, 6f, 0), Quaternion.identity);
    }

    // ����� ��� ������ CS1061 � Boss.cs
    public void EndBossFight()
    {
        isBossFight = false;
        worldSpeed = 1f;
        if (spawner) spawner.enabled = true;
        nextBossScore += Random.Range(scoreToBossMin, scoreToBossMax + 1);
    }

    public void UpdateHealth(int health)
    {
        if (healthText) healthText.text = "HP: " + health;
    }

    void UpdateScoreDisplay()
    {
        if (scoreText) scoreText.text = "Score: " + score;
    }

    public void TogglePause() => Time.timeScale = (Time.timeScale == 0) ? 1f : 0f;
    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
