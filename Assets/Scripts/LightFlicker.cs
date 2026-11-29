using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Makes a Light2D change its intensity over time.
/// Flicker: random like a torch (Perlin noise). Pulse: smooth breathing (sine wave).
/// </summary>
[RequireComponent(typeof(Light2D))]
public class LightFlicker : MonoBehaviour
{
    enum Mode
    {
        Flicker,
        Pulse
    }

    [SerializeField] private Mode mode = Mode.Flicker;
    [SerializeField] private float amount = 0.15f; // Max change of intensity (+/-)
    [SerializeField] private float speed = 3f;     // How fast it changes

    Light2D light2D;
    float baseIntensity;
    float seed;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
        baseIntensity = light2D.intensity;
        seed = Random.value * 100f; // Each light flickers differently
    }

    void Update()
    {
        float wave = mode == Mode.Flicker
            ? Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f // -1..1, random but smooth
            : Mathf.Sin((Time.time + seed) * speed);              // -1..1, regular
        light2D.intensity = baseIntensity + wave * amount;
    }
}
