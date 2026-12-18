using UnityEngine;

public class RacerProgress : MonoBehaviour
{
    public string racerName = "Racer";

    [System.NonSerialized] public int lap = 0;
    [System.NonSerialized] public int nextCheckpoint = 1;
    [System.NonSerialized] public int checkpointsDone = 0;
    [System.NonSerialized] public int startSlot = 0;
    [System.NonSerialized] public bool finished = false;
    [System.NonSerialized] public int finalPosition = 0;
    [System.NonSerialized] public float finishTime = 0f;
    [System.NonSerialized] public float lapStartTime = 0f;
    [System.NonSerialized] public float lastLapTime = 0f;
    [System.NonSerialized] public float bestLapTime = float.MaxValue;

    [System.NonSerialized] public bool pathReady = false;
    [System.NonSerialized] public int pathIndex = 0;
    [System.NonSerialized] public float pathLocal = 0f;
    [System.NonSerialized] public float progress = 0f;
    [System.NonSerialized] public float startProgress = 0f;
}