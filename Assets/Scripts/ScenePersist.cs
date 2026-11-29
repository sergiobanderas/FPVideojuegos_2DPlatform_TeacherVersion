using UnityEngine;

/// <summary>
/// Parent of the level objects that must "remember" their state when the player dies
/// and the same level reloads (collected coins, killed enemies...).
/// It survives the reload, so destroyed children stay destroyed.
/// It must be destroyed when we change level or on Game Over (ResetScenePersist).
/// </summary>
public class ScenePersist : MonoBehaviour
{
    void Awake()
    {
        int numberScenePersists = FindObjectsByType<ScenePersist>().Length;
        if (numberScenePersists > 1)
        {
            // The level was reloaded: keep the old one (with its state) and remove the fresh copy
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    /// <summary>
    /// Called before loading a different level, so the next level uses its own ScenePersist.
    /// </summary>
    public void ResetScenePersist()
    {
        Destroy(gameObject);
    }
}
