using UnityEngine;

public class DriftEffects : MonoBehaviour
{
    public ParticleSystem[] smokeParticles;
    public float driftThreshold = 0.3f;

    CarController car;

    void Awake()
    {
        car = GetComponent<CarController>();
    }

    void Update()
    {
        bool drifting = car.DriftAmount > driftThreshold;
        foreach (ParticleSystem ps in smokeParticles)
        {
            var emission = ps.emission;
            emission.enabled = drifting;
        }
    }
}
