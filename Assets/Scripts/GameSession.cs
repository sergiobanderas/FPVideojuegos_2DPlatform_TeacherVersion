using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Keeps the data that must survive between scenes: player lives and score.
/// Only ONE GameSession can exist (Singleton pattern with DontDestroyOnLoad).
/// </summary>
public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;
    [SerializeField] int score = 0;
    [SerializeField] float reloadDelay = 1f; // Time to see the death before reloading

    [Header("UI")]
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;

    void Awake()
    {
        // When a new level loads it brings its own GameSession.
        // If one already survived from the previous level, the new one destroys itself.
        int numberGameSessions = FindObjectsByType<GameSession>().Length;
        if (numberGameSessions > 1)
        {
            // Deactivate first so nobody finds this duplicate during this frame
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        RefreshUI();
    }

    /// <summary>
    /// Called by PlayerHealth when the player runs out of health or touches a hazard.
    /// </summary>
    public void ProcessPlayerDeath()
    {
        StartCoroutine(playerLives > 1 ? TakeLife() : ResetGameSession());
    }

    /// <summary>
    /// Called by CoinPickup.
    /// </summary>
    public void AddToScore(int pointsToAdd)
    {
        score += pointsToAdd;
        RefreshUI();
    }

    IEnumerator TakeLife()
    {
        yield return new WaitForSecondsRealtime(reloadDelay);
        playerLives--;
        // Reload the same level. ScenePersist keeps collected coins and dead enemies.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
        RefreshUI();
    }

    IEnumerator ResetGameSession()
    {
        yield return new WaitForSecondsRealtime(reloadDelay);
        // Game Over: forget everything and start again from the first scene
        ScenePersist scenePersist = FindAnyObjectByType<ScenePersist>();
        if (scenePersist != null)
        {
            scenePersist.ResetScenePersist();
        }
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }

    void RefreshUI()
    {
        if (livesText != null) { livesText.text = playerLives.ToString(); }
        if (scoreText != null) { scoreText.text = score.ToString(); }
    }
}
