using UnityEngine;

public class SpeedPad : MonoBehaviour
{
    public float speedMultiplier = 1.5f;
    public float duration = 2.5f;
    public float impulse = 6f;
    public float acceleration = 10f;

    void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car == null) return;

        if (!RaceManager.IsPlayer(car)) return;
        if (RaceManager.Instance != null && !RaceManager.Instance.RaceStarted) return;

        RacerProgress racer = car.GetComponent<RacerProgress>();
        if (racer != null && racer.finished) return;

        SpeedBoostEffect effect = car.GetComponent<SpeedBoostEffect>();
        if (effect == null) effect = car.gameObject.AddComponent<SpeedBoostEffect>();
        effect.Apply(speedMultiplier, duration, impulse, acceleration);

        if (SoundEffects.IsPlayerCar(car))
            SoundEffects.PlayAt(SoundEffects.Sfx.SpeedPad, transform.position);
    }
}