using UnityEngine;

public class NitroSound : MonoBehaviour
{
    public float fadeOutTime = 0.25f;

    NitroSystem nitro;
    AudioSource source;
    bool wasBoosting;
    bool fading;
    float fadeStartVolume;
    float fadeTimer;

    void Awake()
    {
        nitro = GetComponent<NitroSystem>();

        GameObject child = new GameObject("NitroAudio");
        child.transform.SetParent(transform, false);
        source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
    }

    void Update()
    {
        if (nitro == null) return;

        bool boosting = nitro.IsBoosting;

        if (boosting && !wasBoosting)
        {
            AudioClip clip = SoundEffects.ClipFor(SoundEffects.Sfx.Nitro);
            if (clip != null)
            {
                fading = false;
                source.clip = clip;
                source.volume = SoundEffects.Instance.volume;
                source.Play();
            }
        }
        else if (!boosting && wasBoosting && source.isPlaying)
        {
            fading = true;
            fadeStartVolume = source.volume;
            fadeTimer = 0f;
        }
        wasBoosting = boosting;

        if (fading)
        {
            fadeTimer += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(fadeTimer / Mathf.Max(0.01f, fadeOutTime));
            source.volume = Mathf.Lerp(fadeStartVolume, 0f, t);
            if (t >= 1f)
            {
                source.Stop();
                fading = false;
            }
        }
    }
}