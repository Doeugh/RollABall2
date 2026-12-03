using UnityEngine;

public class PulsingEffect : MonoBehaviour
{
    public float minBrightness = 1.5f;
    public float maxBrightness = 1.7f;
    public float pulseSpeed = 2.0f;

    private Material objectMaterial;
    private Color originalColor;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();

        objectMaterial = rend.material;
        originalColor = objectMaterial.color;
    }

    void Update()
    {
        float brightness = Mathf.Lerp(minBrightness, maxBrightness, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);

        objectMaterial.color = originalColor * brightness;
    }
}

