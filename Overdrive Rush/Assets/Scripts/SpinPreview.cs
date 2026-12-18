using UnityEngine;

public class SpinPreview : MonoBehaviour
{
    public float degreesPerSecond = 30f;
    private Vector3 centerWorld;

    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;
        foreach (Renderer r in renderers)
            bounds.Encapsulate(r.bounds);

        centerWorld = bounds.center;
    }

    void Update()
    {
        transform.RotateAround(centerWorld, Vector3.up, degreesPerSecond * Time.deltaTime);
    }
}