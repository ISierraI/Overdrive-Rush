using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EngineSound : MonoBehaviour
{
    public float minPitch = 0.8f;
    public float maxPitch = 2.2f;
    public float nitroPitchBonus = 0.3f;

    AudioSource source;
    CarController car;
    NitroSystem nitro;
    bool warned;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        car = GetComponent<CarController>();
        nitro = GetComponent<NitroSystem>();
        source.loop = true;
        source.priority = 0;
    }

    void Update()
    {
        if (source.clip == null)
        {
            if (!warned)
            {
                Debug.LogWarning("EngineSound: no audio clip on the AudioSource of " + name);
                warned = true;
            }
            return;
        }

        if (!source.isPlaying && !AudioListener.pause) source.Play();

        float speedRatio = Mathf.Clamp01((car.SpeedKmh / 3.6f) / car.stats.maxSpeed);
        float pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
        if (nitro != null && nitro.IsBoosting) pitch += nitroPitchBonus;
        source.pitch = pitch;
    }
}