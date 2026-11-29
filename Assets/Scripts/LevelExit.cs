using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Door at the end of the level. When the player enters its trigger,
/// it waits a moment and loads the next scene in the Build Profiles list.
/// </summary>
public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f;

    bool isLoading = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Only the player can use the door (enemies or arrows must not trigger it)
        if (isLoading || !other.CompareTag("Player")) return;

        isLoading = true;
        StartCoroutine(LoadNextLevel());
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(levelLoadDelay);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // After the last level, go back to the first one
        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0;
        }

        // The next level has its own coins and enemies
        ScenePersist scenePersist = FindAnyObjectByType<ScenePersist>();
        if (scenePersist != null)
        {
            scenePersist.ResetScenePersist();
        }
        SceneManager.LoadScene(nextSceneIndex);
    }
}
