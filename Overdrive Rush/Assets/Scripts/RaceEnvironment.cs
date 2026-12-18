using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class RaceEnvironment : MonoBehaviour
{
    public float playerHeadlightRange = 70f;
    public float aiHeadlightRange = 40f;
    public float playerHeadlightIntensity = 250f;
    public float aiHeadlightIntensity = 150f;
    public float headlightAngle = 65f;
    public float headlightInnerAngle = 30f;
    public Vector3 headlightOffset = new Vector3(0.7f, 0.7f, 2f);

    Light sun;
    ParticleSystem rain;
    Camera cam;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Create();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Create();
    }

    static void Create()
    {
        if (RaceManager.Instance == null) return;
        if (FindFirstObjectByType<RaceEnvironment>() != null) return;
        new GameObject("RaceEnvironment").AddComponent<RaceEnvironment>();
    }

    void Start()
    {
        FindSun();
        Apply(RaceOptions.timeOfDay, RaceOptions.weather);
        ApplyStreetLamps(RaceOptions.timeOfDay != RaceOptions.TimeOfDay.Day);
        DynamicGI.UpdateEnvironment();
        StartCoroutine(AddHeadlights());
    }

    void FindSun()
    {
        sun = RenderSettings.sun;
        if (sun != null) return;

        foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional && (sun == null || l.intensity > sun.intensity))
                sun = l;
        }
    }

    void ApplyStreetLamps(bool on)
    {
        foreach (StreetLamp lamp in FindObjectsByType<StreetLamp>(FindObjectsSortMode.None))
            lamp.SetOn(on);
    }

    void Apply(RaceOptions.TimeOfDay time, RaceOptions.Weather weather)
    {
        float sunIntensity;
        Color sunColor;
        float sunPitch;
        float exposure;
        float ambient;
        Color fogColor;

        switch (time)
        {
            case RaceOptions.TimeOfDay.Sunset:
                sunIntensity = 1f;
                sunColor = new Color(1f, 0.55f, 0.28f);
                sunPitch = 8f;
                exposure = 0.9f;
                ambient = 0.7f;
                fogColor = new Color(0.85f, 0.55f, 0.4f);
                break;
            case RaceOptions.TimeOfDay.Night:
                sunIntensity = 0.25f;
                sunColor = new Color(0.5f, 0.6f, 1f);
                sunPitch = 40f;
                exposure = 0.15f;
                ambient = 0.6f;
                fogColor = new Color(0.03f, 0.04f, 0.08f);
                break;
            default:
                sunIntensity = 1.2f;
                sunColor = new Color(1f, 0.96f, 0.88f);
                sunPitch = 50f;
                exposure = 1.1f;
                ambient = 1f;
                fogColor = new Color(0.7f, 0.78f, 0.85f);
                break;
        }

        float sunFactor = 1f;
        float exposureFactor = 1f;
        float fogDensity = 0f;
        bool raining = false;

        switch (weather)
        {
            case RaceOptions.Weather.Cloudy:
                sunFactor = 0.6f;
                exposureFactor = 0.8f;
                fogDensity = 0.0015f;
                break;
            case RaceOptions.Weather.Rain:
                sunFactor = 0.4f;
                exposureFactor = 0.6f;
                fogDensity = 0.004f;
                raining = true;
                break;
            case RaceOptions.Weather.Fog:
                sunFactor = 0.5f;
                exposureFactor = 0.8f;
                fogDensity = 0.015f;
                break;
        }

        if (sun != null)
        {
            sun.intensity = sunIntensity * sunFactor;
            sun.color = sunColor;
            sun.transform.rotation = Quaternion.Euler(sunPitch, sun.transform.eulerAngles.y, 0f);
        }

        SetSkyExposure(exposure * exposureFactor);
        SetAmbient(ambient * (0.5f + 0.5f * sunFactor));

        if (weather != RaceOptions.Weather.Clear)
            fogColor = Color.Lerp(fogColor, new Color(0.5f, 0.52f, 0.55f) * Mathf.Clamp01(exposure), 0.5f);

        RenderSettings.fog = fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = fogDensity;
        RenderSettings.fogColor = fogColor;

        if (raining) CreateRain();
    }

    void SetSkyExposure(float exposure)
    {
        Material sky = RenderSettings.skybox;
        if (sky == null) return;

        sky = new Material(sky);
        RenderSettings.skybox = sky;
        if (sky.HasProperty("_Exposure")) sky.SetFloat("_Exposure", exposure);
    }

    void SetAmbient(float factor)
    {
        switch (RenderSettings.ambientMode)
        {
            case AmbientMode.Skybox:
                RenderSettings.ambientIntensity = factor;
                break;
            case AmbientMode.Flat:
                RenderSettings.ambientLight = RenderSettings.ambientLight * factor;
                break;
            case AmbientMode.Trilight:
                RenderSettings.ambientSkyColor = RenderSettings.ambientSkyColor * factor;
                RenderSettings.ambientEquatorColor = RenderSettings.ambientEquatorColor * factor;
                RenderSettings.ambientGroundColor = RenderSettings.ambientGroundColor * factor;
                break;
        }
    }

    void CreateRain()
    {
        GameObject go = new GameObject("Rain");
        go.transform.SetParent(transform, false);

        rain = go.AddComponent<ParticleSystem>();
        rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = rain.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = 1.3f;
        main.startSpeed = 0f;
        main.startSize = 0.06f;
        main.startColor = new Color(0.75f, 0.8f, 0.9f, 0.4f);
        main.gravityModifier = 3f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 6000;

        ParticleSystem.EmissionModule emission = rain.emission;
        emission.rateOverTime = 2500f;

        ParticleSystem.ShapeModule shape = rain.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(70f, 1f, 70f);

        ParticleSystemRenderer particleRenderer = go.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Stretch;
        particleRenderer.lengthScale = 4f;
        particleRenderer.velocityScale = 0.05f;
        Material material = LoadRainMaterial();
        if (material != null) particleRenderer.sharedMaterial = material;

        rain.Play();
    }

    Material LoadRainMaterial()
    {
        Material material = Resources.Load<Material>("RainDrop");
        if (material != null) return material;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogWarning("RaceEnvironment: no material for the rain. Create a material named RainDrop (Sprites/Default shader) in a Resources folder.");
            return null;
        }
        return new Material(shader);
    }

    IEnumerator AddHeadlights()
    {
        bool needLights = RaceOptions.timeOfDay == RaceOptions.TimeOfDay.Night
                          || RaceOptions.weather == RaceOptions.Weather.Rain
                          || RaceOptions.weather == RaceOptions.Weather.Fog;
        if (!needLights) yield break;

        yield return null;
        yield return null;

        foreach (CarController car in FindObjectsByType<CarController>(FindObjectsSortMode.None))
        {
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject go = new GameObject("Headlight");
                go.transform.SetParent(car.transform, false);
                go.transform.localPosition = new Vector3(headlightOffset.x * side, headlightOffset.y, headlightOffset.z);
                go.transform.localRotation = Quaternion.Euler(4f, 0f, 0f);

                Light l = go.AddComponent<Light>();
                l.type = LightType.Spot;
                l.range = car.isPlayer ? playerHeadlightRange : aiHeadlightRange;
                l.intensity = car.isPlayer ? playerHeadlightIntensity : aiHeadlightIntensity;
                l.spotAngle = headlightAngle;
                l.innerSpotAngle = headlightInnerAngle;
                l.color = new Color(1f, 0.95f, 0.8f);
                l.shadows = LightShadows.None;
            }
        }
    }

    void LateUpdate()
    {
        if (rain == null) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        rain.transform.position = cam.transform.position + Vector3.up * 22f;
    }
}