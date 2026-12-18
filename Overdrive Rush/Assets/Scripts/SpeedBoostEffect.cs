using UnityEngine;

public class SpeedBoostEffect : MonoBehaviour
{
    CarController car;
    Rigidbody body;
    float originalMultiplier;
    float timer;
    float acceleration;
    bool active;

    void Awake()
    {
        car = GetComponent<CarController>();
        body = GetComponent<Rigidbody>();
    }

    public void Apply(float multiplier, float duration, float impulse, float boostAcceleration)
    {
        if (car == null) return;

        if (!active)
        {
            originalMultiplier = car.maxSpeedMultiplier;
            active = true;
        }

        car.maxSpeedMultiplier = originalMultiplier * multiplier;
        acceleration = boostAcceleration;
        timer = duration;

        if (body != null)
            body.linearVelocity += FlatForward() * impulse;
    }

    Vector3 FlatForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;
        return forward.sqrMagnitude > 0.0001f ? forward.normalized : transform.forward;
    }

    void FixedUpdate()
    {
        if (!active || body == null) return;
        body.AddForce(FlatForward() * acceleration, ForceMode.Acceleration);
    }

    void Update()
    {
        if (!active) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            car.maxSpeedMultiplier = originalMultiplier;
            active = false;
        }
    }
}