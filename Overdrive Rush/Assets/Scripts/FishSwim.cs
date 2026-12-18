using UnityEngine;

public class FishSwim : MonoBehaviour
{
    public Vector3 center;
    public float radius = 10f;
    public float minY;
    public float maxY;
    public float speed = 3f;
    public float turnSpeed = 2f;
    public float wiggleSpeed = 9f;
    public Transform tail;

    Vector3 target;
    float phase;
    float retargetTimer;

    void Start()
    {
        phase = Random.value * 10f;
        PickTarget();
    }

    void PickTarget()
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        target = new Vector3(center.x + offset.x, Random.Range(minY, maxY), center.z + offset.y);
        retargetTimer = Random.Range(5f, 9f);
    }

    void Update()
    {
        retargetTimer -= Time.deltaTime;
        Vector3 toTarget = target - transform.position;
        if (toTarget.sqrMagnitude < 2f || retargetTimer <= 0f)
        {
            PickTarget();
            toTarget = target - transform.position;
        }

        if (toTarget.sqrMagnitude > 0.0001f)
        {
            Quaternion look = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }
        transform.position += transform.forward * speed * Time.deltaTime;

        if (tail != null)
            tail.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * wiggleSpeed + phase) * 28f, 0f);
    }
}