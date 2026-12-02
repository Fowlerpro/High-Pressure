using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public enum FlickerStyle { Wavy, Harsh }

    [Header("1. Choose Style")]
    public FlickerStyle style = FlickerStyle.Wavy;

    [Header("2. Intensity")]
    public float minBrightness = 0.5f;
    public float maxBrightness = 2.0f;

    [Header("3. Speed")]
    [Tooltip("Higher = faster flicker.")]
    public float speed = 5.0f;

    private Light targetLight;
    private float randomSeed;
    private float timer;

    void Start()
    {
        targetLight = GetComponent<Light>();
        randomSeed = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (style == FlickerStyle.Wavy)
        {
            float noise = Mathf.PerlinNoise(Time.time * speed, randomSeed);
            targetLight.intensity = Mathf.Lerp(minBrightness, maxBrightness, noise);
        }
        else
        {
            timer += Time.deltaTime * speed;
            if (timer >= 1f)
            {
                targetLight.intensity = Random.Range(minBrightness, maxBrightness);
                timer = 0f;
            }
        }
    }
}
