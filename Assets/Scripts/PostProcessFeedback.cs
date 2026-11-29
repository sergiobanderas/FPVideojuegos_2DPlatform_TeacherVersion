using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Changes the post-processing at runtime to give feedback to the player:
/// a red vignette flash when the player is hit, and the screen turns grey when the player dies.
/// Lives on the Global Volume.
/// </summary>
[RequireComponent(typeof(Volume))]
public class PostProcessFeedback : MonoBehaviour
{
    [Header("Damage flash")]
    [SerializeField] private Color damageColor = new Color(0.8f, 0f, 0f);
    [SerializeField] private float damageIntensity = 0.55f;
    [SerializeField] private float damageDuration = 0.4f;

    [Header("Death")]
    [SerializeField] private float deathSaturation = -100f; // Fully grey
    [SerializeField] private float deathFadeTime = 0.6f;

    Vignette vignette;
    ColorAdjustments colorAdjustments;
    Color baseVignetteColor;
    float baseVignetteIntensity;
    float baseSaturation;
    PlayerHealth playerHealth;

    void Start()
    {
        // volume.profile (not sharedProfile) makes a copy for this scene,
        // so runtime changes never modify the asset on disk
        VolumeProfile profile = GetComponent<Volume>().profile;
        profile.TryGet(out vignette);
        profile.TryGet(out colorAdjustments);

        if (vignette != null)
        {
            baseVignetteColor = vignette.color.value;
            baseVignetteIntensity = vignette.intensity.value;
        }
        if (colorAdjustments != null)
        {
            baseSaturation = colorAdjustments.saturation.value;
        }

        playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.Damaged += OnDamaged;
            playerHealth.Died += OnDied;
        }
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.Damaged -= OnDamaged;
            playerHealth.Died -= OnDied;
        }
    }

    void OnDamaged()
    {
        if (vignette == null) return;
        StopAllCoroutines();
        StartCoroutine(DamageFlash());
    }

    void OnDied()
    {
        if (colorAdjustments == null) return;
        StopAllCoroutines();
        if (vignette != null)
        {
            vignette.color.value = baseVignetteColor;
            vignette.intensity.value = baseVignetteIntensity;
        }
        StartCoroutine(FadeToGrey());
    }

    IEnumerator DamageFlash()
    {
        float t = 0f;
        while (t < damageDuration)
        {
            t += Time.deltaTime;
            float k = t / damageDuration; // 0 -> 1
            vignette.color.value = Color.Lerp(damageColor, baseVignetteColor, k);
            vignette.intensity.value = Mathf.Lerp(damageIntensity, baseVignetteIntensity, k);
            yield return null;
        }
        vignette.color.value = baseVignetteColor;
        vignette.intensity.value = baseVignetteIntensity;
    }

    IEnumerator FadeToGrey()
    {
        float t = 0f;
        while (t < deathFadeTime)
        {
            t += Time.unscaledDeltaTime;
            colorAdjustments.saturation.value = Mathf.Lerp(baseSaturation, deathSaturation, t / deathFadeTime);
            yield return null;
        }
    }
}
