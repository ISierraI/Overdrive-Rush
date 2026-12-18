using UnityEngine;

public class SeaweedSway : MonoBehaviour
{
    public float amount = 10f;
    public float speed = 1.2f;
    public float phase;

    Quaternion baseRotation;

    void Start()
    {
        baseRotation = transform.localRotation;
    }

    void Update()
    {
        float t = Time.time * speed + phase;
        transform.localRotation = baseRotation * Quaternion.Euler(Mathf.Sin(t) * amount, 0f, Mathf.Cos(t * 0.7f) * amount);
    }
}