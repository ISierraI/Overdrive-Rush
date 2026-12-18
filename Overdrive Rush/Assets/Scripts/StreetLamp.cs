using UnityEngine;

public class StreetLamp : MonoBehaviour
{
    public Light lampLight;
    public Renderer head;
    public Color glowColor = new Color(1f, 0.85f, 0.55f);
    public float glowIntensity = 4f;

    Material headMaterial;

    void Awake()
    {
        if (head != null) headMaterial = head.material;
        SetOn(false);
    }

    public void SetOn(bool on)
    {
        if (lampLight != null) lampLight.enabled = on;
        if (headMaterial == null) return;

        headMaterial.EnableKeyword("_EMISSION");
        headMaterial.SetColor("_EmissionColor", on ? glowColor * glowIntensity : Color.black);
    }
}