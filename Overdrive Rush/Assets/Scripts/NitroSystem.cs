using UnityEngine;

public class NitroSystem : MonoBehaviour
{
    public float maxNitro = 100f;
    public float currentNitro = 100f;
    public float consumptionPerSecond = 35f;
    public float passiveRegenPerSecond = 5f;
    public float driftRegenPerSecond = 25f;
    public float minToStart = 20f;
    public float bonusBarAmount = 33f;

    public ParticleSystem[] flames;

    public bool IsBoosting { get; private set; }
    public float Normalized => currentNitro / maxNitro;

    CarController car;

    void Awake()
    {
        car = GetComponent<CarController>();
    }

    public bool UpdateNitro(bool wantBoost, float dt)
    {
        bool canBoost = IsBoosting ? currentNitro > 0f : currentNitro >= minToStart;

        if (wantBoost && canBoost)
        {
            IsBoosting = true;
            currentNitro -= consumptionPerSecond * dt;
            if (currentNitro < 0f) currentNitro = 0f;
        }
        else
        {
            IsBoosting = false;
            float regen = passiveRegenPerSecond + driftRegenPerSecond * car.DriftAmount;
            currentNitro = Mathf.Min(maxNitro, currentNitro + regen * dt);
        }

        foreach (ParticleSystem ps in flames)
        {
            var emission = ps.emission;
            emission.enabled = IsBoosting;
        }
        return IsBoosting;
    }

    public void AddNitroBar()
    {
        currentNitro = Mathf.Min(maxNitro, currentNitro + bonusBarAmount);
    }
}