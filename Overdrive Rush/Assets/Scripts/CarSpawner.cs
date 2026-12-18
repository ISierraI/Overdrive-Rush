using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public GameObject[] playerCarPrefabs;
    public GameObject aiCarPrefab;
    public Transform[] spawnPoints;
    public Transform waypointsParent;

    public FollowCamera followCamera;

    public float extraSpawnHeight = 1.5f;
    public float fallbackRowSpacing = 12f;

    Vector3[] gridPositions;
    Quaternion[] gridRotations;

    void Start()
    {
        RaceManager race = RaceManager.Instance;
        race.SetWaypoints(waypointsParent);
        race.totalLaps = RaceOptions.laps;

        int wanted = RaceOptions.aiCount + 1;
        int carCount = BuildGrid(wanted);
        if (carCount < 1)
        {
            Debug.LogError("CarSpawner: no spawn points. Generate the track first.");
            return;
        }
        if (carCount < wanted)
            Debug.LogWarning("CarSpawner: only " + carCount + " spawn points, so " + (wanted - carCount) + " AI cars were removed.");

        int playerSlot = Mathf.Clamp(RaceOptions.startPosition - 1, 0, carCount - 1);

        int index = Mathf.Clamp(GameSettings.selectedCar, 0, playerCarPrefabs.Length - 1);
        GameObject playerCar = Instantiate(playerCarPrefabs[index], gridPositions[playerSlot] + Vector3.up * extraSpawnHeight, gridRotations[playerSlot]);

        RacerProgress playerProgress = playerCar.GetComponent<RacerProgress>();
        if (playerProgress == null || playerCar.GetComponent<CarController>() == null)
        {
            Debug.LogError("CarSpawner: the prefab '" + playerCarPrefabs[index].name + "' is missing scripts. A playable car needs: Rigidbody, CarController, RacerProgress (and NitroSystem for the nitro).");
            Destroy(playerCar);
            return;
        }
        playerProgress.racerName = "You";
        playerProgress.startSlot = playerSlot;
        race.Register(playerProgress, true);

        followCamera.target = playerCar.transform;
        followCamera.nitro = playerCar.GetComponent<NitroSystem>();

        int aiNumber = 0;
        for (int slot = 0; slot < carCount; slot++)
        {
            if (slot == playerSlot) continue;
            aiNumber++;

            GameObject aiCar = Instantiate(aiCarPrefab, gridPositions[slot] + Vector3.up * extraSpawnHeight, gridRotations[slot]);

            WaypointAI ai = aiCar.GetComponent<WaypointAI>();
            CarController aiController = aiCar.GetComponent<CarController>();
            RacerProgress aiProgress = aiCar.GetComponent<RacerProgress>();
            if (ai == null || aiController == null || aiProgress == null)
            {
                Debug.LogError("CarSpawner: the AI prefab '" + aiCarPrefab.name + "' is missing scripts. An AI car needs: Rigidbody, CarController, RacerProgress, WaypointAI.");
                Destroy(aiCar);
                break;
            }

            ai.SetWaypoints(waypointsParent);
            Vector2 speedRange = RaceOptions.AiSpeedRange;
            aiController.maxSpeedMultiplier = Random.Range(speedRange.x, speedRange.y);

            aiProgress.racerName = "AI " + aiNumber;
            aiProgress.startSlot = slot;
            race.Register(aiProgress, false);
        }
    }

    int BuildGrid(int needed)
    {
        int existing = spawnPoints != null ? spawnPoints.Length : 0;
        int count = Mathf.Min(needed, existing);
        if (needed > existing && existing >= 2) count = needed;

        gridPositions = new Vector3[count];
        gridRotations = new Quaternion[count];

        for (int i = 0; i < count && i < existing; i++)
        {
            gridPositions[i] = spawnPoints[i].position;
            gridRotations[i] = spawnPoints[i].rotation;
        }
        if (count <= existing) return count;

        float rowSpacing = existing >= 4 ? Vector3.Distance(spawnPoints[0].position, spawnPoints[2].position) : fallbackRowSpacing;
        float sideOffset = Vector3.Distance(spawnPoints[0].position, spawnPoints[1].position) * 0.5f;

        for (int i = existing; i < count; i++)
        {
            int row = i / 2;
            int side = i % 2 == 0 ? -1 : 1;
            int previous = (row - 1) * 2;

            Vector3 previousCenter = (gridPositions[previous] + gridPositions[previous + 1]) * 0.5f;
            Vector3 forward = gridRotations[previous] * Vector3.forward;
            forward.y = 0f;
            forward.Normalize();
            Vector3 candidate = previousCenter - forward * rowSpacing;

            Vector3 roadPosition;
            Quaternion roadRotation;
            if (RaceManager.Instance.GetRoadPoint(candidate, out roadPosition, out roadRotation))
            {
                Vector3 right = roadRotation * Vector3.right;
                gridPositions[i] = roadPosition + right * side * sideOffset;
                gridRotations[i] = roadRotation;
            }
            else
            {
                Vector3 right = Vector3.Cross(Vector3.up, forward);
                gridPositions[i] = candidate + right * side * sideOffset;
                gridRotations[i] = gridRotations[previous];
            }
        }
        return count;
    }
}