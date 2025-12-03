using UnityEngine;

public class StormWaterAnimator : MonoBehaviour
{
    public Material waterMaterial;
    public float waveSpeed = 1.5f;
    public float waveIntensity = 2f;

    void Update()
    {
        float offset = Time.time * waveSpeed;

        // Animation du scrolling
        waterMaterial.SetTextureOffset("_MainTex", new Vector2(offset * 0.1f, offset * 0.05f));

        // Si le shader a une intensité de vagues
        if (waterMaterial.HasProperty("_WaveStrength"))
            waterMaterial.SetFloat("_WaveStrength", waveIntensity);
    }
}
