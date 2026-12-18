using UnityEngine;

public class BonusBox : MonoBehaviour
{
    public enum BonusType { Nitro, Teleport }

    public BonusType type = BonusType.Nitro;
    public float teleportDistance = 50f;   
    public float respawnTime = 8f;       
    public float spinSpeed = 90f;          

    Renderer[] renderers;
    Collider[] colliders;
    bool active = true;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
    }

    void Update()
    {
        if (active) transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!active) return;

        CarController car = other.GetComponentInParent<CarController>();
        if (car == null) return;

        bool used = false;
        if (type == BonusType.Nitro)
        {
            // Calls "AddNitroBar" on the NitroSystem of the car (see the method to add in NitroSystem)
            car.gameObject.SendMessage("AddNitroBar", SendMessageOptions.DontRequireReceiver);
            used = true;
        }
        else
        {
            used = TrackPath.Teleport(car, teleportDistance);
        }

        if (used) Collect();
    }

    void Collect()
    {
        SetActive(false);
        Invoke(nameof(Respawn), respawnTime);
    }

    void Respawn()
    {
        SetActive(true);
    }

    void SetActive(bool value)
    {
        active = value;
        foreach (Renderer r in renderers) r.enabled = value;
        foreach (Collider c in colliders) c.enabled = value;
    }
}