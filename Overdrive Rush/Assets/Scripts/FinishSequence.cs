using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishSequence : MonoBehaviour
{
    public KeyCode finishCheatKey = KeyCode.F8;
    public float cruiseSpeedMultiplier = 0.7f;
    public float cameraDistance = 10f;
    public float cameraHeight = 2.8f;
    public float cameraAngle = 25f;
    public float flyDuration = 2.5f;
    public float headingSmoothing = 4f;

    [Header("Autopilot")]
    public float advanceRadius = 6f;
    public float steerLookAheadBase = 5f;
    public float steerLookAheadPerSpeed = 0.3f;
    public float cornerSlowdown = 0.55f;
    public float sensorRange = 6f;
    public float sensorAngle = 35f;
    public float avoidStrength = 1f;

    [Header("Recovery")]
    public float stuckSpeed = 1.5f;
    public float stuckTime = 2f;
    public float flippedUpDot = 0.3f;
    public float offRoadDistance = 15f;
    public float offRoadTime = 1.5f;
    public float restartSpeed = 6f;

    CarController car;
    Rigidbody carBody;
    Camera cam;
    Transform[] waypoints;
    int current;
    bool started;
    float timer;
    float pickupTimer;
    float stuckTimer;
    float offRoadTimer;
    float resetCooldown;
    Quaternion heading;
    float startAngle;
    float startRadius;
    float startHeight;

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
        if (FindFirstObjectByType<FinishSequence>() != null) return;
        new GameObject("FinishSequence").AddComponent<FinishSequence>();
    }

    void Start()
    {
        Debug.Log("FinishSequence: ready, cheat key = " + finishCheatKey);
    }

    void Update()
    {
        RaceManager race = RaceManager.Instance;
        if (race == null || race.player == null) return;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (Input.GetKeyDown(finishCheatKey))
        {
            if (!race.RaceStarted) Debug.Log("FinishSequence: the race has not started yet");
            else if (race.player.finished) Debug.Log("FinishSequence: the player already finished");
            else race.ForceFinish(race.player);
        }
#endif

        if (!started && race.player.finished) Begin(race, race.player);
        if (started)
        {
            Autopilot();
            RecoverIfStuck(race);

            pickupTimer -= Time.deltaTime;
            if (pickupTimer <= 0f)
            {
                pickupTimer = 0.5f;
                BlockPickups();
            }
        }
    }

    void Begin(RaceManager race, RacerProgress player)
    {
        started = true;
        Debug.Log("FinishSequence: the player finished the race");

        car = player.GetComponent<CarController>();
        FollowCamera followCamera = FindFirstObjectByType<FollowCamera>();
        cam = Camera.main;
        if (cam == null && followCamera != null) cam = followCamera.GetComponentInChildren<Camera>();
        if (cam == null) cam = FindFirstObjectByType<Camera>();

        if (car == null || cam == null)
        {
            Debug.LogWarning("FinishSequence: missing car or camera");
            return;
        }

        if (followCamera != null) followCamera.enabled = false;

        SpeedBoostEffect boost = car.GetComponent<SpeedBoostEffect>();
        if (boost != null)
        {
            boost.enabled = false;
            Destroy(boost);
        }

        carBody = car.GetComponent<Rigidbody>();
        car.maxSpeedMultiplier = cruiseSpeedMultiplier;
        car.isPlayer = false;
        car.canDrive = true;

        waypoints = race.waypoints;
        current = FindNearestWaypointAhead();
        if (waypoints == null || waypoints.Length < 3)
            Debug.LogWarning("FinishSequence: no waypoints, the car will just stop");

        heading = Quaternion.Euler(0f, car.transform.eulerAngles.y, 0f);
        Vector3 relative = Quaternion.Inverse(heading) * (cam.transform.position - car.transform.position);
        startAngle = Mathf.Atan2(relative.x, relative.z);
        if (startAngle < 0f) startAngle += 2f * Mathf.PI;
        startRadius = new Vector2(relative.x, relative.z).magnitude;
        startHeight = relative.y;
        timer = 0f;

        pickupTimer = 0.5f;
        BlockPickups();
    }

    void RecoverIfStuck(RaceManager race)
    {
        if (car == null || carBody == null || timer < 1f) return;

        if (resetCooldown > 0f)
        {
            resetCooldown -= Time.deltaTime;
            return;
        }

        float speed = carBody.linearVelocity.magnitude;
        bool flipped = Vector3.Dot(car.transform.up, Vector3.up) < flippedUpDot;
        if (speed < stuckSpeed || flipped) stuckTimer += Time.deltaTime;
        else stuckTimer = 0f;

        Vector3 roadPosition;
        Quaternion roadRotation;
        bool offRoad = false;
        if (race.GetRoadPoint(car.transform.position, out roadPosition, out roadRotation))
        {
            float flat = FlatDistance(car.transform.position, roadPosition);
            float below = roadPosition.y - car.transform.position.y;
            offRoad = flat > offRoadDistance || below > 4f;
        }
        if (offRoad) offRoadTimer += Time.deltaTime;
        else offRoadTimer = 0f;

        if (stuckTimer >= stuckTime || offRoadTimer >= offRoadTime)
            ResetToRoad(race);
    }

    void ResetToRoad(RaceManager race)
    {
        Vector3 position;
        Quaternion rotation;
        if (!race.GetRoadPoint(car.transform.position, out position, out rotation)) return;

        carBody.linearVelocity = Vector3.zero;
        carBody.angularVelocity = Vector3.zero;
        carBody.position = position;
        carBody.rotation = rotation;
        car.transform.SetPositionAndRotation(position, rotation);
        Physics.SyncTransforms();
        carBody.linearVelocity = rotation * Vector3.forward * restartSpeed;

        stuckTimer = 0f;
        offRoadTimer = 0f;
        resetCooldown = 1f;
        current = FindNearestWaypointAhead();
    }

    void BlockPickups()
    {
        if (car == null) return;

        Collider[] carColliders = car.GetComponentsInChildren<Collider>();

        foreach (BonusBox box in FindObjectsByType<BonusBox>(FindObjectsSortMode.None))
            IgnoreAll(carColliders, box.GetComponentsInChildren<Collider>());

        foreach (SpeedPad pad in FindObjectsByType<SpeedPad>(FindObjectsSortMode.None))
            IgnoreAll(carColliders, pad.GetComponentsInChildren<Collider>());
    }

    static void IgnoreAll(Collider[] carColliders, Collider[] otherColliders)
    {
        foreach (Collider a in carColliders)
        {
            if (a == null) continue;
            foreach (Collider b in otherColliders)
            {
                if (b == null) continue;
                Physics.IgnoreCollision(a, b, true);
            }
        }
    }

    int FindNearestWaypointAhead()
    {
        if (waypoints == null || waypoints.Length == 0) return 0;

        Vector3 position = car.transform.position;
        Vector3 forward = car.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        int bestAhead = -1;
        float bestAheadDistance = float.MaxValue;
        int bestAny = 0;
        float bestAnyDistance = float.MaxValue;

        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector3 to = waypoints[i].position - position;
            to.y = 0f;
            float distance = to.magnitude;

            if (distance < bestAnyDistance)
            {
                bestAnyDistance = distance;
                bestAny = i;
            }
            if (Vector3.Dot(forward, to) > 0f && distance < bestAheadDistance)
            {
                bestAheadDistance = distance;
                bestAhead = i;
            }
        }
        return bestAhead >= 0 ? bestAhead : bestAny;
    }

    void Autopilot()
    {
        if (car == null || carBody == null) return;

        car.isPlayer = false;
        car.canDrive = true;
        car.handbrakeInput = 0f;
        car.nitroInput = false;

        if (waypoints == null || waypoints.Length < 3)
        {
            car.steerInput = 0f;
            car.throttleInput = -0.5f;
            return;
        }

        int count = waypoints.Length;
        Vector3 position = car.transform.position;
        float speed = carBody.linearVelocity.magnitude;

        for (int n = 0; n < 3; n++)
        {
            Vector3 local = car.transform.InverseTransformPoint(waypoints[current].position);
            float distance = FlatDistance(position, waypoints[current].position);
            if (distance < advanceRadius || (local.z < 0f && distance < advanceRadius * 3f))
                current = (current + 1) % count;
            else
                break;
        }

        float lookDistance = steerLookAheadBase + speed * steerLookAheadPerSpeed;
        int aim = current;
        for (int n = 0; n < 6; n++)
        {
            if (FlatDistance(position, waypoints[aim].position) >= lookDistance) break;
            aim = (aim + 1) % count;
        }

        Vector3 aimLocal = car.transform.InverseTransformPoint(waypoints[aim].position);
        float angle = Mathf.Atan2(aimLocal.x, aimLocal.z) * Mathf.Rad2Deg;

        float steerLimit = Mathf.Lerp(1f, car.highSpeedSteerFactor, Mathf.Clamp01(speed / car.stats.maxSpeed));
        float steer = angle / (car.stats.maxSteerAngle * steerLimit);
        steer += AvoidanceSteer() * avoidStrength;
        car.steerInput = Mathf.Clamp(steer, -1f, 1f);

        Vector3 nowDirection = waypoints[(current + 1) % count].position - waypoints[current].position;
        Vector3 laterDirection = waypoints[(current + 4) % count].position - waypoints[(current + 3) % count].position;
        nowDirection.y = 0f;
        laterDirection.y = 0f;
        float turn = Vector3.Angle(nowDirection, laterDirection);
        float cornerFactor = Mathf.Lerp(1f, cornerSlowdown, Mathf.Clamp01(turn / 60f));

        float targetSpeed = car.stats.maxSpeed * cruiseSpeedMultiplier * cornerFactor;
        float error = targetSpeed - speed;
        if (error > 0f)
            car.throttleInput = Mathf.Clamp01(error / 2f);
        else if (error < -1f)
            car.throttleInput = -Mathf.Clamp01(-error / 6f) * (1f - 0.5f * Mathf.Abs(car.steerInput));
        else
            car.throttleInput = 0f;
    }

    float AvoidanceSteer()
    {
        Vector3 forward = car.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 origin = car.transform.position + Vector3.up * 0.5f;
        Vector3 leftRay = Quaternion.AngleAxis(-sensorAngle, Vector3.up) * forward;
        Vector3 rightRay = Quaternion.AngleAxis(sensorAngle, Vector3.up) * forward;

        float result = 0f;
        RaycastHit hit;
        if (Physics.Raycast(origin, leftRay, out hit, sensorRange, ~0, QueryTriggerInteraction.Ignore))
            result += 1f - hit.distance / sensorRange;
        if (Physics.Raycast(origin, rightRay, out hit, sensorRange, ~0, QueryTriggerInteraction.Ignore))
            result -= 1f - hit.distance / sensorRange;
        return result;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    void LateUpdate()
    {
        if (!started || car == null || cam == null) return;

        Quaternion target = Quaternion.Euler(0f, car.transform.eulerAngles.y, 0f);
        heading = Quaternion.Slerp(heading, target, Time.deltaTime * headingSmoothing);

        timer += Time.deltaTime;
        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(timer / flyDuration));
        float angle = Mathf.Lerp(startAngle, cameraAngle * Mathf.Deg2Rad, t);
        float radius = Mathf.Lerp(startRadius, cameraDistance, t);
        float height = Mathf.Lerp(startHeight, cameraHeight, t);

        Vector3 offset = heading * new Vector3(Mathf.Sin(angle) * radius, height, Mathf.Cos(angle) * radius);
        Vector3 focus = car.transform.position + Vector3.up * 0.8f;
        cam.transform.position = car.transform.position + offset;
        cam.transform.rotation = Quaternion.LookRotation(focus - cam.transform.position, Vector3.up);
    }
}