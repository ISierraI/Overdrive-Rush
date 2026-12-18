using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [System.NonSerialized] public int index;

    void OnTriggerEnter(Collider other)
    {
        RacerProgress racer = other.GetComponentInParent<RacerProgress>();
        if (racer != null && RaceManager.Instance != null)
            RaceManager.Instance.CheckpointPassed(racer, index);
    }
}
