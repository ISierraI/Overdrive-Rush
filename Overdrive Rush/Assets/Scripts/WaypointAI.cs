using UnityEngine;

[RequireComponent(typeof(CarController))]
public class WaypointAI : MonoBehaviour
{
    [Header("Waypoints")]
    public float waypointRadius = 6f;

    [Header("Steering")]
    public float steerLookAheadBase = 4f;
    public float steerLookAheadPerSpeed = 0.25f;

    [Header("Own racing line")]
    public float maxLineOffset = 1f;
    public float straightenCurvature = 0.06f;

    [Header("Avoiding walls")]
    public float sensorRange = 5f;
    public float sensorRangePerSpeed = 0.3f;
    public float sensorAngle = 35f;
    public float avoidStrength = 0.8f;

    [Header("Avoiding cars")]
    public float carLength = 4.5f;
    public float carWidth = 2.2f;
    public float carAvoidStrength = 0.6f;
    public float stuckSeconds = 3f;

    [Header("Speed control")]
    public float cornerGrip = 6f;
    public float brakeDeceleration = 7f;
    public int brakeLookAheadWaypoints = 25;
    public float minCornerSpeed = 8f;
    public float slideSpeedLimit = 3f;

    [Header("Nitro")]
    public bool useNitro = true;
    [Range(0f, 1f)] public float nitroMinCharge = 0.3f;

    Transform[] waypoints;
    Vector3[] rightDirection;
    float[] curvature;
    float[] segmentLength;
    int current = 0;

    float baseOffset;

    CarController car;
    Rigidbody rb;
    NitroSystem nitro;
    RacerProgress progress;
    RacerProgress[] racers = new RacerProgress[0];
    float stuckTimer = 0f;
    float baseMultiplier = -1f;
    float rubberTimer;

    void Awake()
    {
        car = GetComponent<CarController>();
        rb = GetComponent<Rigidbody>();
        nitro = GetComponent<NitroSystem>();
        progress = GetComponent<RacerProgress>();
        car.isPlayer = false;

        useNitro = RaceOptions.AiUseNitro;
        cornerGrip *= RaceOptions.CornerGripFactor * 0.8f;
        brakeDeceleration *= 0.7f;
        brakeLookAheadWaypoints = Mathf.Max(brakeLookAheadWaypoints, 25);

        baseOffset = Random.Range(-maxLineOffset, maxLineOffset);
    }

    public void SetWaypoints(Transform parent)
    {
        int count = parent.childCount;
        waypoints = new Transform[count];
        for (int i = 0; i < count; i++)
            waypoints[i] = parent.GetChild(i);

        rightDirection = new Vector3[count];
        curvature = new float[count];
        segmentLength = new float[count];
        if (count < 3) return;

        for (int i = 0; i < count; i++)
        {
            Vector3 a = waypoints[(i - 1 + count) % count].position;
            Vector3 b = waypoints[i].position;
            Vector3 c = waypoints[(i + 1) % count].position;

            Vector3 d1 = b - a; d1.y = 0f;
            Vector3 d2 = c - b; d2.y = 0f;

            float angle = Vector3.Angle(d1, d2) * Mathf.Deg2Rad;
            float arc = (d1.magnitude + d2.magnitude) * 0.5f;
            curvature[i] = angle / Mathf.Max(arc, 0.01f);
            segmentLength[i] = d2.magnitude;

            Vector3 forward = (c - a); forward.y = 0f; forward.Normalize();
            rightDirection[i] = new Vector3(forward.z, 0f, -forward.x);
        }
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length < 3) return;

        if (baseMultiplier < 0f) baseMultiplier = car.maxSpeedMultiplier;
        rubberTimer -= Time.deltaTime;
        if (rubberTimer <= 0f)
        {
            rubberTimer = 0.5f;
            racers = FindObjectsByType<RacerProgress>(FindObjectsSortMode.None);
            UpdateRubberBand();
        }

        int count = waypoints.Length;
        float speed = rb.linearVelocity.magnitude;

        Vector3 aim = AimPoint(current);
        Vector3 local = transform.InverseTransformPoint(aim);
        float distance = FlatDistance(transform.position, aim);

        if (local.z < 0f && distance > waypointRadius * 3f)
        {
            current = (ClosestWaypointIndex() + 1) % count;
            aim = AimPoint(current);
            local = transform.InverseTransformPoint(aim);
            distance = FlatDistance(transform.position, aim);
        }

        if (distance < waypointRadius || (local.z < 0f && distance < waypointRadius * 3f))
        {
            current = (current + 1) % count;
            aim = AimPoint(current);
            distance = FlatDistance(transform.position, aim);
        }

        float lookDistance = steerLookAheadBase + speed * steerLookAheadPerSpeed;
        int steerIndex = current;
        for (int n = 0; n < 6; n++)
        {
            if (FlatDistance(transform.position, AimPoint(steerIndex)) >= lookDistance) break;
            steerIndex = (steerIndex + 1) % count;
        }
        Vector3 steerLocal = transform.InverseTransformPoint(AimPoint(steerIndex));
        float angleToTarget = Mathf.Atan2(steerLocal.x, steerLocal.z) * Mathf.Rad2Deg;

        float carSteer;
        float carSpeedLimit;
        AvoidCars(speed, out carSteer, out carSpeedLimit);

        float steerLimit = Mathf.Lerp(1f, car.highSpeedSteerFactor, Mathf.Clamp01(speed / car.stats.maxSpeed));
        float steer = angleToTarget / (car.stats.maxSteerAngle * steerLimit);
        steer += AvoidanceSteer(speed) * avoidStrength;
        steer += carSteer * carAvoidStrength;
        car.steerInput = Mathf.Clamp(steer, -1f, 1f);

        float topSpeed = car.stats.maxSpeed * car.maxSpeedMultiplier;
        float boostSpeed = (car.stats.maxSpeed + car.stats.nitroMaxSpeedBonus) * car.maxSpeedMultiplier;
        float targetSpeed = boostSpeed;
        float distanceAhead = distance;
        for (int n = 0; n < brakeLookAheadWaypoints; n++)
        {
            int j = (current + n) % count;
            if (n > 0) distanceAhead += segmentLength[(j - 1 + count) % count];

            float safe = SafeSpeed(j);
            float allowed = Mathf.Sqrt(safe * safe + 2f * brakeDeceleration * distanceAhead);
            targetSpeed = Mathf.Min(targetSpeed, allowed);
        }

        bool straight = targetSpeed >= boostSpeed * 0.98f;
        bool wantNitro = useNitro && nitro != null && straight && Mathf.Abs(car.steerInput) < 0.2f
                         && carSpeedLimit >= boostSpeed
                         && (nitro.IsBoosting || nitro.Normalized > nitroMinCharge);
        if (!wantNitro)
            targetSpeed = Mathf.Min(targetSpeed, topSpeed);

        float sideSpeed = Mathf.Abs(transform.InverseTransformDirection(rb.linearVelocity).x);
        if (sideSpeed > slideSpeedLimit) targetSpeed *= 0.6f;

        targetSpeed = Mathf.Min(targetSpeed, carSpeedLimit);

        float error = targetSpeed - speed;
        if (error > 0f)
        {
            car.throttleInput = Mathf.Clamp01(error / 2f);
        }
        else if (error < -0.5f)
        {
            car.throttleInput = -Mathf.Clamp01(-error / 3f);
        }
        else
        {
            car.throttleInput = 0f;
        }

        car.handbrakeInput = 0f;
        car.nitroInput = wantNitro;

        if (RaceManager.Instance != null && RaceManager.Instance.RaceStarted && speed < 1.5f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > stuckSeconds)
            {
                car.ResetCar();
                stuckTimer = 0f;
            }
        }
        else
        {
            stuckTimer = 0f;
        }
    }

    void AvoidCars(float speed, out float steer, out float speedLimit)
    {
        steer = 0f;
        speedLimit = float.MaxValue;
        float range = 12f + speed * 0.6f;

        foreach (RacerProgress other in racers)
        {
            if (other == null || other == progress) continue;

            Vector3 delta = other.transform.position - transform.position;
            if (Mathf.Abs(delta.y) > 3f) continue;

            float ahead = Vector3.Dot(delta, transform.forward);
            float side = Vector3.Dot(delta, transform.right);

            if (Mathf.Abs(ahead) < carLength && Mathf.Abs(side) < carWidth + 0.3f)
                steer -= Mathf.Sign(side) * 0.25f;

            if (ahead <= 0f || ahead > range || Mathf.Abs(side) > carWidth) continue;

            Rigidbody body = other.GetComponent<Rigidbody>();
            if (body == null) continue;

            float otherSpeed = Vector3.Dot(body.linearVelocity, transform.forward);
            float gap = ahead - carLength;
            float limit = Mathf.Max(2f, otherSpeed + (gap - 2f) * 0.8f);
            speedLimit = Mathf.Min(speedLimit, limit);
        }

        steer = Mathf.Clamp(steer, -0.5f, 0.5f);
    }

    void UpdateRubberBand()
    {
        RaceManager race = RaceManager.Instance;
        if (race == null || race.player == null || progress == null || !race.RaceStarted) return;

        int difference = race.GetPosition(progress) - race.GetPosition(race.player);
        float adjust = Mathf.Clamp(difference * 0.015f * RaceOptions.RubberBandStrength, -0.05f, 0.05f);
        car.maxSpeedMultiplier = baseMultiplier + adjust;
    }

    int ClosestWaypointIndex()
    {
        int best = 0;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < waypoints.Length; i++)
        {
            float d = (waypoints[i].position - transform.position).sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                best = i;
            }
        }
        return best;
    }

    Vector3 AimPoint(int i)
    {
        return waypoints[i].position + rightDirection[i] * LineOffset(i);
    }

    float LineOffset(int i)
    {
        float offset = Mathf.Clamp(baseOffset, -1f, 1f);
        float straightness = 1f - Mathf.Clamp01(curvature[i] / straightenCurvature);
        return offset * straightness;
    }

    float AvoidanceSteer(float speed)
    {
        float range = sensorRange + speed * sensorRangePerSpeed;

        Vector3 origin = transform.position + transform.up * 0.5f;
        Vector3 leftRay = Quaternion.AngleAxis(-sensorAngle, transform.up) * transform.forward;
        Vector3 rightRay = Quaternion.AngleAxis(sensorAngle, transform.up) * transform.forward;

        float result = 0f;
        RaycastHit hit;
        if (Physics.Raycast(origin, leftRay, out hit, range, ~0, QueryTriggerInteraction.Ignore) && IsWall(hit))
            result += 1f - hit.distance / range;
        if (Physics.Raycast(origin, rightRay, out hit, range, ~0, QueryTriggerInteraction.Ignore) && IsWall(hit))
            result -= 1f - hit.distance / range;
        return result;
    }

    bool IsWall(RaycastHit hit)
    {
        return hit.normal.y <= 0.7f && hit.collider.GetComponentInParent<RacerProgress>() == null;
    }

    float SafeSpeed(int i)
    {
        float curv = Mathf.Max(curvature[i], 0.0001f);
        float v = Mathf.Sqrt(cornerGrip / curv) * car.maxSpeedMultiplier;
        return Mathf.Max(v, minCornerSpeed);
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}