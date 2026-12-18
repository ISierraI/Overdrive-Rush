using UnityEngine;
using UnityEngine.SceneManagement;

public class BonusPickupSound : MonoBehaviour
{
    BonusBox box;
    MeshRenderer boxRenderer;
    bool visibleLastFrame = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        AttachAll();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AttachAll();
    }

    static void AttachAll()
    {
        foreach (BonusBox b in FindObjectsByType<BonusBox>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (b.GetComponent<BonusPickupSound>() == null)
                b.gameObject.AddComponent<BonusPickupSound>();
        }
    }

    void Awake()
    {
        box = GetComponent<BonusBox>();
        boxRenderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        if (boxRenderer != null) visibleLastFrame = boxRenderer.enabled;
    }

    void OnTriggerEnter(Collider other)
    {
        if (box == null || !visibleLastFrame) return;
        CarController car = other.GetComponentInParent<CarController>();
        if (car == null || !SoundEffects.IsPlayerCar(car)) return;

        SoundEffects.Sfx sfx = box.type == BonusBox.BonusType.Teleport ? SoundEffects.Sfx.Teleport : SoundEffects.Sfx.BonusPickup;
        SoundEffects.PlayAt(sfx, transform.position);
    }
}