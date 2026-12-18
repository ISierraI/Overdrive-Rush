using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundEffects : MonoBehaviour
{
    public enum Sfx
    {
        RaceStart,
        Checkpoint,
        Lap,
        Finish,
        SpeedPad,
        BonusPickup,
        Teleport,
        Nitro,
        Crash,
        UiClick
    }

    public static SoundEffects Instance;

    public AudioClip raceStart;
    public AudioClip checkpoint;
    public AudioClip lap;
    public AudioClip finish;
    public AudioClip speedPad;
    public AudioClip bonusPickup;
    public AudioClip teleport;
    public AudioClip nitro;
    public AudioClip crash;
    public AudioClip uiClick;

    [Range(0f, 1f)] public float volume = 0.8f;
    public bool clickOnAllButtons = true;

    AudioSource uiSource;
    HashSet<Button> wiredButtons = new HashSet<Button>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        uiSource = gameObject.AddComponent<AudioSource>();
        uiSource.playOnAwake = false;
        uiSource.spatialBlend = 0f;
        uiSource.ignoreListenerPause = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        if (Instance == this) WireButtons();
    }

    void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        wiredButtons.Clear();
        WireButtons();
    }

    void WireButtons()
    {
        if (!clickOnAllButtons) return;

        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (wiredButtons.Contains(button)) continue;
            wiredButtons.Add(button);
            button.onClick.AddListener(PlayClick);
        }
    }

    static void PlayClick()
    {
        Play(Sfx.UiClick);
    }

    AudioClip GetClip(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.RaceStart: return raceStart;
            case Sfx.Checkpoint: return checkpoint;
            case Sfx.Lap: return lap;
            case Sfx.Finish: return finish;
            case Sfx.SpeedPad: return speedPad;
            case Sfx.BonusPickup: return bonusPickup;
            case Sfx.Teleport: return teleport;
            case Sfx.Nitro: return nitro;
            case Sfx.Crash: return crash;
            case Sfx.UiClick: return uiClick;
        }
        return null;
    }

    public static AudioClip ClipFor(Sfx sfx)
    {
        return Instance == null ? null : Instance.GetClip(sfx);
    }

    public static bool IsPlayerCar(Component car)
    {
        RaceManager race = RaceManager.Instance;
        if (race == null || race.player == null || car == null) return false;
        return car.GetComponentInParent<RacerProgress>() == race.player;
    }

    public static void Play(Sfx sfx)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.GetClip(sfx);
        if (clip == null) return;
        Instance.uiSource.PlayOneShot(clip, Instance.volume);
    }

    public static void PlayAt(Sfx sfx, Vector3 position, float volumeScale = 1f)
    {
        if (Instance == null) return;
        AudioClip clip = Instance.GetClip(sfx);
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, Instance.volume * volumeScale);
    }
}