using System.Collections.Generic;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance;

    public int totalLaps = 3;
    public float countdownSeconds = 3f;
    public int maxSkippedCheckpoints = 2;

    public Checkpoint[] checkpoints;

    [System.NonSerialized] public List<RacerProgress> racers = new List<RacerProgress>();
    [System.NonSerialized] public RacerProgress player;
    [System.NonSerialized] public Transform[] waypoints;

    public float audioOffset = 0f;
    public float gridOrderBias = 1.5f;
    public float gridFadeDistance = 40f;

    float[] arc;
    float[] segmentLength;
    float pathLength;

    float clock;
    float countdownEnd;

    public bool RaceStarted { get; private set; }
    public float CountdownRemaining { get; private set; }

    public float RaceTime
    {
        get { return player != null && player.finished ? player.finishTime : clock; }
    }

    void Awake()
    {
        Instance = this;
        CountdownRemaining = countdownSeconds;
        for (int i = 0; i < checkpoints.Length; i++)
            checkpoints[i].index = i;
    }

    void Start()
    {
        countdownEnd = Time.realtimeSinceStartup + countdownSeconds + audioOffset;
        SoundEffects.Play(SoundEffects.Sfx.RaceStart);
    }

    public static bool IsPlayer(Component car)
    {
        if (Instance == null || Instance.player == null || car == null) return false;
        return car.GetComponentInParent<RacerProgress>() == Instance.player;
    }

    public void Register(RacerProgress racer, bool isPlayer)
    {
        racers.Add(racer);
        if (isPlayer) player = racer;
        CarController car = racer.GetComponent<CarController>();
        if (car != null) car.canDrive = false;
        if (isPlayer && racer.GetComponent<CrashSound>() == null) racer.gameObject.AddComponent<CrashSound>();
        if (isPlayer && racer.GetComponent<NitroSound>() == null) racer.gameObject.AddComponent<NitroSound>();
    }

    public void SetWaypoints(Transform parent)
    {
        if (parent == null) return;
        waypoints = new Transform[parent.childCount];
        for (int i = 0; i < parent.childCount; i++)
            waypoints[i] = parent.GetChild(i);
        if (waypoints.Length >= 3) BuildPath();
    }

    public bool GetRoadPoint(Vector3 from, out Vector3 position, out Quaternion rotation)
    {
        position = from;
        rotation = Quaternion.identity;
        if (waypoints == null || waypoints.Length < 2) return false;

        int count = waypoints.Length;

        int best = 0;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Vector3 d = waypoints[i].position - from;
            d.y = 0f;
            float sqr = d.sqrMagnitude;
            if (sqr < bestDistance)
            {
                bestDistance = sqr;
                best = i;
            }
        }

        Vector3 pointBefore, directionBefore, pointAfter, directionAfter;
        float distanceBefore = ProjectOnSegment(from, waypoints[(best - 1 + count) % count].position, waypoints[best].position, out pointBefore, out directionBefore);
        float distanceAfter = ProjectOnSegment(from, waypoints[best].position, waypoints[(best + 1) % count].position, out pointAfter, out directionAfter);

        Vector3 point = distanceBefore < distanceAfter ? pointBefore : pointAfter;
        Vector3 direction = distanceBefore < distanceAfter ? directionBefore : directionAfter;

        position = point + Vector3.up * 1f;
        rotation = Quaternion.LookRotation(direction, Vector3.up);
        return true;
    }

    float ProjectOnSegment(Vector3 from, Vector3 a, Vector3 b, out Vector3 point, out Vector3 direction)
    {
        Vector3 ab = b - a;
        float lengthSqr = Mathf.Max(ab.sqrMagnitude, 0.0001f);
        float t = Mathf.Clamp01(Vector3.Dot(from - a, ab) / lengthSqr);
        point = a + ab * t;

        direction = ab;
        direction.y = 0f;
        direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;

        Vector3 d = point - from;
        d.y = 0f;
        return d.magnitude;
    }

    void Update()
    {
        if (!RaceStarted)
        {
            CountdownRemaining = Mathf.Max(0f, countdownEnd - Time.realtimeSinceStartup);
            if (CountdownRemaining <= 0f) StartRace();
        }
        else
        {
            clock += Time.deltaTime;
        }

        UpdateProgress();
    }

    void StartRace()
    {
        RaceStarted = true;
        clock = 0f;
        foreach (RacerProgress r in racers)
        {
            r.lapStartTime = 0f;
            CarController car = r.GetComponent<CarController>();
            if (car != null) car.canDrive = true;
        }
    }

    public void CheckpointPassed(RacerProgress racer, int index)
    {
        if (!RaceStarted || racer.finished) return;

        int length = checkpoints.Length;
        int ahead = (index - racer.nextCheckpoint + length) % length;
        if (ahead > maxSkippedCheckpoints) return;

        int lapBefore = racer.lap;
        for (int i = 0; i <= ahead && !racer.finished; i++)
            AdvanceCheckpoint(racer);

        if (racer == player)
        {
            if (racer.finished) SoundEffects.Play(SoundEffects.Sfx.Finish);
            else if (racer.lap > lapBefore) SoundEffects.Play(SoundEffects.Sfx.Lap);
            else SoundEffects.Play(SoundEffects.Sfx.Checkpoint);
        }
    }

    void AdvanceCheckpoint(RacerProgress racer)
    {
        int index = racer.nextCheckpoint;
        racer.checkpointsDone++;

        if (index == 0)
        {
            racer.lap++;
            racer.lastLapTime = clock - racer.lapStartTime;
            racer.bestLapTime = Mathf.Min(racer.bestLapTime, racer.lastLapTime);
            racer.lapStartTime = clock;

            if (racer.lap >= totalLaps)
            {
                racer.finished = true;
                racer.finishTime = clock;
                racer.finalPosition = CountFinished();
            }
        }
        racer.nextCheckpoint = (index + 1) % checkpoints.Length;
    }

    public void ForceFinish(RacerProgress racer)
    {
        if (!RaceStarted || racer.finished) return;

        racer.lap = totalLaps;
        racer.lastLapTime = clock - racer.lapStartTime;
        racer.bestLapTime = Mathf.Min(racer.bestLapTime, racer.lastLapTime);
        racer.finished = true;
        racer.finishTime = clock;
        racer.finalPosition = CountFinished();

        if (racer == player) SoundEffects.Play(SoundEffects.Sfx.Finish);
    }

    int CountFinished()
    {
        int count = 0;
        foreach (RacerProgress r in racers)
            if (r.finished) count++;
        return count;
    }

    void BuildPath()
    {
        int n = waypoints.Length;
        arc = new float[n];
        segmentLength = new float[n];
        float total = 0f;
        for (int i = 0; i < n; i++)
        {
            arc[i] = total;
            Vector3 a = waypoints[i].position;
            Vector3 b = waypoints[(i + 1) % n].position;
            float dx = b.x - a.x;
            float dz = b.z - a.z;
            segmentLength[i] = Mathf.Sqrt(dx * dx + dz * dz);
            total += segmentLength[i];
        }
        pathLength = total;
    }

    float ProjectOnPath(Vector3 p, int i, out float distance)
    {
        int n = waypoints.Length;
        Vector3 a = waypoints[i].position;
        Vector3 b = waypoints[(i + 1) % n].position;
        float abx = b.x - a.x;
        float abz = b.z - a.z;
        float len2 = abx * abx + abz * abz;
        float t = len2 > 0.0001f ? Mathf.Clamp01(((p.x - a.x) * abx + (p.z - a.z) * abz) / len2) : 0f;
        float dx = p.x - (a.x + abx * t);
        float dz = p.z - (a.z + abz * t);
        distance = Mathf.Sqrt(dx * dx + dz * dz);
        return arc[i] + t * segmentLength[i];
    }

    float Locate(RacerProgress r, bool searchAll, out float bestDistance)
    {
        int n = waypoints.Length;
        Vector3 p = r.transform.position;
        float bestLocal = 0f;
        int bestIndex = r.pathIndex;
        bestDistance = float.MaxValue;

        int first = searchAll ? 0 : -2;
        int last = searchAll ? n - 1 : 8;
        for (int offset = first; offset <= last; offset++)
        {
            int i = searchAll ? offset : ((r.pathIndex + offset) % n + n) % n;
            float distance;
            float local = ProjectOnPath(p, i, out distance);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestLocal = local;
                bestIndex = i;
            }
        }

        r.pathIndex = bestIndex;
        return bestLocal;
    }

    void UpdateProgress()
    {
        if (waypoints == null || waypoints.Length < 3 || arc == null) return;

        foreach (RacerProgress r in racers)
        {
            if (r == null) continue;

            float distance;
            if (!r.pathReady)
            {
                float first = Locate(r, true, out distance);
                r.pathLocal = first;
                r.progress = first > pathLength * 0.5f ? first - pathLength : first;
                r.startProgress = r.progress;
                r.pathReady = true;
                continue;
            }

            float located = Locate(r, false, out distance);
            if (distance > 30f) located = Locate(r, true, out distance);

            float delta = located - r.pathLocal;
            if (delta > pathLength * 0.5f) delta -= pathLength;
            else if (delta < -pathLength * 0.5f) delta += pathLength;

            r.progress += delta;
            r.pathLocal = located;
        }
    }

    float Score(RacerProgress r)
    {
        if (r.finished) return 1000000f - r.finishTime;

        if (r.pathReady)
        {
            float fade = Mathf.Clamp01(1f - (r.progress - r.startProgress) / Mathf.Max(1f, gridFadeDistance));
            return r.progress - r.startSlot * gridOrderBias * fade;
        }

        float dist = Vector3.Distance(r.transform.position, checkpoints[r.nextCheckpoint].transform.position);
        return r.checkpointsDone * 1000f - Mathf.Min(dist, 999f);
    }

    public int GetPosition(RacerProgress racer)
    {
        if (racer.finished) return racer.finalPosition;
        int position = 1;
        float myScore = Score(racer);
        foreach (RacerProgress other in racers)
            if (other != racer && Score(other) > myScore) position++;
        return position;
    }
}