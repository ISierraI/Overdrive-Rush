using UnityEngine;

public class TrackPath : MonoBehaviour
{
    public static TrackPath Instance { get; private set; }

    [HideInInspector] public Vector3[] points;

    void Awake()
    {
        Instance = this;
    }

    public static bool Teleport(CarController car, float distance)
    {
        TrackPath path = Instance;
        if (path == null || path.points == null || path.points.Length < 3) return false;

        Vector3[] p = path.points;
        int m = p.Length;

        int closest = 0;
        float best = float.MaxValue;
        Vector3 carPos = car.transform.position;
        for (int i = 0; i < m; i++)
        {
            float d = (p[i] - carPos).sqrMagnitude;
            if (d < best) { best = d; closest = i; }
        }

        Vector3 tangent = (p[(closest + 1) % m] - p[(closest - 1 + m) % m]).normalized;
        Vector3 rightHere = Vector3.Cross(Vector3.up, tangent).normalized;
        float lateral = Mathf.Clamp(Vector3.Dot(carPos - p[closest], rightHere), -3f, 3f);

        float remaining = distance;
        int index = closest;
        Vector3 position = p[closest];
        Vector3 direction = tangent;
        int safety = 0;
        int steps = 0;
        while (safety++ < m * 2)
        {
            int next = (index + 1) % m;
            float segment = Vector3.Distance(p[index], p[next]);
            direction = (p[next] - p[index]).normalized;
            if (segment >= remaining)
            {
                position = Vector3.Lerp(p[index], p[next], segment > 0f ? remaining / segment : 0f);
                break;
            }
            remaining -= segment;
            index = next;
            steps++;
            position = p[next];
        }

        Vector3 rightThere = Vector3.Cross(Vector3.up, direction).normalized;
        position += rightThere * lateral + Vector3.up * 1.2f;
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);

        PassSkippedCheckpoints(car, p, closest, steps);
        car.TeleportTo(position, rotation);
        return true;
    }

    static void PassSkippedCheckpoints(CarController car, Vector3[] p, int start, int steps)
    {
        RaceManager race = RaceManager.Instance;
        RacerProgress racer = car.GetComponent<RacerProgress>();
        if (race == null || racer == null || race.checkpoints == null) return;

        int m = p.Length;
        int[] checkpointPoint = new int[race.checkpoints.Length];
        for (int i = 0; i < checkpointPoint.Length; i++)
        {
            Vector3 cp = race.checkpoints[i].transform.position;
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int k = 0; k < m; k++)
            {
                float d = (p[k] - cp).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = k; }
            }
            checkpointPoint[i] = best;
        }

        for (int s = 0; s <= steps; s++)
        {
            int point = (start + s) % m;
            for (int i = 0; i < checkpointPoint.Length; i++)
                if (checkpointPoint[i] == point) race.CheckpointPassed(racer, i);
        }
    }
}