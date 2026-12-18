using UnityEngine;

public class WaterPulse : MonoBehaviour
{
    public float alphaMin = 0.2f;
    public float alphaMax = 0.85f;
    public float speed = 0.12f;

    Material material;
    string colorProperty;
    float seed;

    void Start()
    {
        Renderer r = GetComponent<Renderer>();
        if (r == null) return;
        material = r.material;
        colorProperty = material.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
        seed = Random.value * 100f;
    }

    void Update()
    {
        if (material == null) return;
        float n = Mathf.PerlinNoise(Time.time * speed, seed);
        float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.7f, n));
        Color col = material.GetColor(colorProperty);
        col.a = Mathf.Lerp(alphaMin, alphaMax, t);
        material.SetColor(colorProperty, col);
    }
}