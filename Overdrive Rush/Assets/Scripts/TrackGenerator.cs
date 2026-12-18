using System.Collections.Generic;
using UnityEngine;

public class TrackGenerator : MonoBehaviour
{
    [System.Serializable]
    public class DecorationItem
    {
        public GameObject prefab;
        public float weight = 1f;
    }

    [Header("Shape")]
    public Transform controlPointsParent;
    public int samplesPerSegment = 16;

    [Header("Random shape")]
    public int randomPointsMin = 24;
    public int randomPointsMax = 34;
    public float randomRadiusMin = 120f;
    public float randomRadiusMax = 200f;
    [Range(0f, 1f)] public float randomWobble = 0.6f;
    [Range(2, 12)] public int randomMaxHarmonic = 8;
    [Range(2, 8)] public int randomHarmonicCount = 5;
    [Range(0f, 0.4f)] public float randomJitter = 0.12f;
    public int randomSeed = 0;

    [Header("Road")]
    public float roadWidth = 12f;
    public float wallHeight = 1.2f;
    public float wallThickness = 1f;
    public float uvTiling = 1f;

    [Header("Race")]
    public int checkpointCount = 10;
    public int waypointCount = 80;
    public int gridSize = 6;
    public float gridFirstRowDistance = 6f;
    public float gridRowSpacing = 12f;
    public float gridSideOffset = 3.5f;

    [Header("Links (optional but recommended)")]
    public RaceManager raceManager;
    public CarSpawner carSpawner;

    [Header("Minimap")]
    public string groundLayerName = "Ground";

    [Header("Terrain (montagne sous la route)")]
    public float groundCellSize = 3f;
    public float groundMargin = 150f;
    public float groundShoulder = 4f;
    public float groundDepth = 0.3f;
    public float roadUnderDepth = 1.5f;
    public float slopeRunPerMeter = 2.5f;
    public float minSlopeRun = 30f;
    public float terrainNoiseHeight = 3f;
    public float terrainNoiseScale = 0.02f;
    public float groundUvTiling = 10f;

    [Header("Sea and stilts")]
    public bool seaMode = false;
    public float roadLift = 6f;
    public float seaLevelOffset = -0.1f;
    public Color seaColor = new Color(0.05f, 0.35f, 0.6f);
    public float deckThickness = 1f;
    public float stiltSpacing = 25f;
    public float stiltRadius = 0.8f;
    public float stiltExtraDepth = 3f;
    public Material stiltMaterial;

    [Header("Sand seabed and islands (sea mode)")]
    public bool sandSeabed = true;
    public Material sandMaterial;
    public float seabedDepth = 7f;
    public float islandHeight = 3f;
    public float islandNoiseScale = 0.015f;
    public float seabedCellSize = 4f;
    public bool randomIslets = false;

    [Header("Road island (sea mode with sand): the road comes down onto a real island")]
    public bool roadIsland = true;
    [Range(0f, 1f)] public float roadIslandCenter = 0.5f;
    [Range(0.05f, 0.8f)] public float roadIslandLength = 0.3f;
    public float roadIslandRamp = 80f;
    public float roadIslandHeight = 2.5f;
    public float roadIslandFlatWidth = 18f;
    public float roadIslandBeach = 35f;

    [Header("Water (sand seabed and island modes)")]
    public Color waterColor = new Color(0.55f, 0.88f, 0.95f);
    public bool waterPulse = true;
    [Range(0f, 1f)] public float waterAlphaMin = 0.2f;
    [Range(0f, 1f)] public float waterAlphaMax = 0.85f;
    public float waterPulseSpeed = 0.12f;

    [Header("Sea life (sea mode with sand seabed)")]
    public int coralCount = 220;
    public int seaweedCount = 160;
    public int fishSchools = 8;
    public int fishPerSchool = 6;
    public float fishRoamRadius = 12f;
    public Vector2 fishSizeRange = new Vector2(0.6f, 1.4f);
    public Vector2 fishSpeedRange = new Vector2(2f, 4.5f);
    public Vector2 coralScaleRange = new Vector2(0.8f, 2f);
    public Vector2 seaweedHeightRange = new Vector2(1.5f, 3.5f);
    public float seaLifeMinDistance = 4f;
    public float seaLifeMaxDistance = 90f;
    public float coralSpacing = 3f;
    public int seaLifeSeed = 0;

    [Header("Small island mode (sand island in the sea, no stilts)")]
    public bool islandMode = false;
    public float islandFreeboard = 2.5f;
    public float islandDepth = 9f;
    public float islandSlopeRun = 30f;

    [Header("Environment (prefabs scattered around the track)")]
    public DecorationItem[] decorations;
    public int decorationCount = 150;
    public float decorationMinDistance = 12f;
    public float decorationMaxDistance = 120f;
    public float decorationSpacing = 5f;
    public Vector2 decorationScaleRange = new Vector2(0.8f, 1.3f);
    public int decorationSeed = 0;

    [Header("Bonus boxes")]
    public int bonusRowCount = 5;
    public int bonusBoxesPerRow = 2;
    public float bonusBoxSize = 1.8f;
    public float bonusBoxHeight = 1.2f;
    [Range(0f, 1f)] public float teleportChance = 0.12f;
    public float teleportDistance = 50f;
    public float bonusRespawnTime = 8f;

    [Header("Speed pads")]
    public int boostPadCount = 6;
    public float boostPadLength = 7f;
    [Range(0.2f, 0.8f)] public float boostPadWidthRatio = 0.4f;
    public float boostMultiplier = 1.5f;
    public float boostDuration = 2.5f;
    public float boostImpulse = 6f;
    public float boostAcceleration = 10f;

    [Header("Street lamps")]
    public float lampSpacing = 35f;
    public float lampHeight = 7f;
    public float lampArmLength = 2.2f;
    public float lampDistanceFromWall = 1.5f;
    public float lampRange = 35f;
    public float lampIntensity = 120f;

    [Header("Materials (optional, simple colors are used if empty)")]
    public Material roadMaterial;
    public Material wallMaterialA;
    public Material wallMaterialB;
    public Material groundMaterial;
    public Material lineMaterial;

    float seaBaseY;
    float[] moundX;
    float[] moundZ;
    float[] moundTop;

    bool StiltedRoad
    {
        get { return seaMode && !islandMode; }
    }

    [ContextMenu("1. Create Default Control Points")]
    public void CreateDefaultControlPoints()
    {
        Transform old = transform.Find("ControlPoints");
        if (old != null) DestroyImmediate(old.gameObject);

        GameObject parent = new GameObject("ControlPoints");
        parent.transform.SetParent(transform, false);
        controlPointsParent = parent.transform;

        Vector2[] pts =
        {
            new Vector2(0, -90),   new Vector2(90, -90),  new Vector2(150, -60),
            new Vector2(170, 0),   new Vector2(140, 60),  new Vector2(80, 80),
            new Vector2(40, 40),   new Vector2(0, 70),    new Vector2(-60, 100),
            new Vector2(-130, 70), new Vector2(-150, 0),  new Vector2(-110, -50),
            new Vector2(-60, -80)
        };

        for (int i = 0; i < pts.Length; i++)
        {
            GameObject p = new GameObject("CP_" + i.ToString("00"));
            p.transform.SetParent(parent.transform, false);
            p.transform.position = new Vector3(pts[i].x, 0f, pts[i].y);
        }
        MarkDirty(this);
    }

    [ContextMenu("3. Randomize Control Points")]
    public void RandomizeControlPoints()
    {
        int seed = randomSeed != 0 ? randomSeed : System.Environment.TickCount;
        System.Random rng = new System.Random(seed);

        Transform old = transform.Find("ControlPoints");
        if (old != null) DestroyImmediate(old.gameObject);

        GameObject parent = new GameObject("ControlPoints");
        parent.transform.SetParent(transform, false);
        controlPointsParent = parent.transform;

        int count = rng.Next(Mathf.Min(randomPointsMin, randomPointsMax), Mathf.Max(randomPointsMin, randomPointsMax) + 1);
        count = Mathf.Max(Mathf.Max(6, randomMaxHarmonic * 3), count);
        float baseRadius = Mathf.Lerp(randomRadiusMin, randomRadiusMax, (float)rng.NextDouble());
        float stretch = Mathf.Lerp(0.6f, 1f, (float)rng.NextDouble());
        float rotation = (float)rng.NextDouble() * Mathf.PI * 2f;

        int harmonics = Mathf.Max(1, randomHarmonicCount);
        int maxHarmonic = Mathf.Max(2, randomMaxHarmonic);
        int[] frequency = new int[harmonics];
        float[] phase = new float[harmonics];
        float[] amplitude = new float[harmonics];
        float amplitudeSum = 0f;
        for (int h = 0; h < harmonics; h++)
        {
            frequency[h] = rng.Next(2, maxHarmonic + 1);
            phase[h] = (float)rng.NextDouble() * Mathf.PI * 2f;
            amplitude[h] = randomWobble * Mathf.Lerp(0.4f, 1f, (float)rng.NextDouble()) / Mathf.Sqrt(frequency[h] - 1f);
            amplitudeSum += amplitude[h];
        }
        float maxTotal = 0.65f;
        if (amplitudeSum > maxTotal)
        {
            for (int h = 0; h < harmonics; h++)
                amplitude[h] *= maxTotal / amplitudeSum;
        }

        for (int i = 0; i < count; i++)
        {
            float angleJitter = ((float)rng.NextDouble() - 0.5f) * randomJitter * 0.5f;
            float angle = ((i + angleJitter) / count) * Mathf.PI * 2f;

            float radius = 1f;
            for (int h = 0; h < harmonics; h++)
                radius += amplitude[h] * Mathf.Sin(frequency[h] * angle + phase[h]);
            radius += ((float)rng.NextDouble() - 0.5f) * randomJitter;
            radius = Mathf.Max(0.4f, radius) * baseRadius;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius * stretch;
            float rx = x * Mathf.Cos(rotation) - z * Mathf.Sin(rotation);
            float rz = x * Mathf.Sin(rotation) + z * Mathf.Cos(rotation);

            GameObject p = new GameObject("CP_" + i.ToString("00"));
            p.transform.SetParent(parent.transform, false);
            p.transform.position = transform.position + new Vector3(rx, 0f, rz);
        }

        Debug.Log("TrackGenerator: random shape created (" + count + " points, seed " + seed + ").");
        MarkDirty(this);
    }

    [ContextMenu("4. Randomize And Generate")]
    public void RandomizeAndGenerate()
    {
        RandomizeControlPoints();
        GenerateTrack();
    }

    [ContextMenu("2. Generate Track")]
    public void GenerateTrack()
    {
        List<Vector3> controlPoints = GetControlPoints();
        if (controlPoints.Count < 4)
        {
            Debug.LogError("TrackGenerator: you need at least 4 control points. Use '1. Create Default Control Points'.");
            return;
        }

        ClearTrack();

        List<Vector3> c = BuildCenterline(controlPoints);
        int m = c.Count;

        Vector3[] tan = new Vector3[m];
        Vector3[] right = new Vector3[m];
        float totalLength = 0f;
        for (int k = 0; k < m; k++)
        {
            tan[k] = (c[(k + 1) % m] - c[(k - 1 + m) % m]).normalized;
            right[k] = Vector3.Cross(Vector3.up, tan[k]).normalized;
            totalLength += Vector3.Distance(c[k], c[(k + 1) % m]);
        }
        float averageSpacing = totalLength / m;

        GameObject container = new GameObject("Generated");
        container.transform.SetParent(transform, false);

        Material baseMat = GetDefaultMaterial();
        Material road = roadMaterial != null ? roadMaterial : MakeMaterial(baseMat, new Color(0.12f, 0.12f, 0.14f), "RoadAuto");
        Material wallA = wallMaterialA != null ? wallMaterialA : MakeMaterial(baseMat, new Color(0.85f, 0.1f, 0.1f), "WallRedAuto");
        Material wallB = wallMaterialB != null ? wallMaterialB : MakeMaterial(baseMat, new Color(0.95f, 0.95f, 0.95f), "WallWhiteAuto");
        Material ground = groundMaterial != null ? groundMaterial : MakeMaterial(baseMat, StiltedRoad ? seaColor : new Color(0.25f, 0.5f, 0.2f), StiltedRoad ? "SeaAuto" : "GroundAuto");
        Material stilts = stiltMaterial != null ? stiltMaterial : MakeMaterial(baseMat, new Color(0.45f, 0.4f, 0.35f), "StiltAuto");
        Material line = lineMaterial != null ? lineMaterial : MakeMaterial(baseMat, Color.white, "LineAuto");

        TrackPath trackPath = container.AddComponent<TrackPath>();
        trackPath.points = c.ToArray();

        CreateRoad(container.transform, c, right, road);
        CreateWalls(container.transform, c, right, wallA, wallB);
        if (islandMode)
        {
            Material islandSand = sandMaterial != null ? sandMaterial : MakeMaterial(baseMat, new Color(0.87f, 0.79f, 0.55f), "SandAuto");
            Material water = groundMaterial != null ? groundMaterial : MakeWater(baseMat);
            CreateGround(container.transform, c, islandSand);
            CreateSea(container.transform, c, water);
            CreateSeaLife(container.transform, c, baseMat);
        }
        else if (StiltedRoad)
        {
            Material water = !sandSeabed ? ground : (groundMaterial != null ? groundMaterial : MakeWater(baseMat));
            CreateSea(container.transform, c, water);
            if (sandSeabed)
            {
                Material sand = sandMaterial != null ? sandMaterial : MakeMaterial(baseMat, new Color(0.87f, 0.79f, 0.55f), "SandAuto");
                CreateSeabed(container.transform, c, sand);
            }
            CreateStilts(container.transform, c, right, stilts);
            if (sandSeabed) CreateSeaLife(container.transform, c, baseMat);
        }
        else
        {
            CreateGround(container.transform, c, ground);
        }
        CreateDecorations(container.transform, c);
        CreateStartLine(container.transform, c, tan, line);
        CreateBonusBoxes(container.transform, c, right, baseMat);
        CreateBoostPads(container.transform, c, tan, right, baseMat, averageSpacing);
        CreateStreetLamps(container.transform, c, right, baseMat);
        Checkpoint[] checkpoints = CreateCheckpoints(container.transform, c, tan);
        Transform waypoints = CreateWaypoints(container.transform, c);
        Transform[] spawns = CreateSpawnPoints(container.transform, c, tan, right, averageSpacing);

        if (raceManager != null)
        {
            raceManager.checkpoints = checkpoints;
            MarkDirty(raceManager);
        }
        if (carSpawner != null)
        {
            carSpawner.spawnPoints = spawns;
            carSpawner.waypointsParent = waypoints;
            MarkDirty(carSpawner);
        }

        Debug.Log("Track generated. Length: " + Mathf.RoundToInt(totalLength) + " m, "
                  + checkpoints.Length + " checkpoints, " + waypoints.childCount + " waypoints.");
        MarkDirty(this);
    }

    [ContextMenu("Clear Track")]
    public void ClearTrack()
    {
        Transform generated = transform.Find("Generated");
        if (generated != null) DestroyImmediate(generated.gameObject);
    }

    List<Vector3> GetControlPoints()
    {
        List<Vector3> list = new List<Vector3>();
        Transform parent = controlPointsParent != null ? controlPointsParent : transform.Find("ControlPoints");
        if (parent == null) return list;
        for (int i = 0; i < parent.childCount; i++)
            list.Add(parent.GetChild(i).position);
        return list;
    }

    List<Vector3> BuildCenterline(List<Vector3> cps)
    {
        List<Vector3> pts = new List<Vector3>();
        moundX = null;
        moundZ = null;
        moundTop = null;
        int n = cps.Count;
        if (n < 4) return pts;
        int samples = Mathf.Max(2, samplesPerSegment);
        for (int i = 0; i < n; i++)
        {
            Vector3 p0 = cps[(i - 1 + n) % n];
            Vector3 p1 = cps[i];
            Vector3 p2 = cps[(i + 1) % n];
            Vector3 p3 = cps[(i + 2) % n];
            for (int s = 0; s < samples; s++)
                pts.Add(CatmullRom(p0, p1, p2, p3, (float)s / samples));
        }

        int m = pts.Count;
        float minBase = float.MaxValue;
        foreach (Vector3 q in pts) minBase = Mathf.Min(minBase, q.y);
        seaBaseY = minBase;

        if (!StiltedRoad) return pts;

        bool useIsland = sandSeabed && roadIsland;
        float[] blend = new float[m];
        if (useIsland)
        {
            float[] along = new float[m];
            float total = 0f;
            for (int k = 0; k < m; k++)
            {
                along[k] = total;
                total += Vector3.Distance(pts[k], pts[(k + 1) % m]);
            }
            float centerS = roadIslandCenter * total;
            float half = roadIslandLength * total * 0.5f;
            float ramp = Mathf.Max(1f, roadIslandRamp);
            for (int k = 0; k < m; k++)
            {
                float d = Mathf.Abs(along[k] - centerS);
                d = Mathf.Min(d, total - d);
                float b = 1f - Mathf.Clamp01((d - half) / ramp);
                blend[k] = Mathf.SmoothStep(0f, 1f, b);
            }
        }

        for (int k = 0; k < m; k++)
            pts[k] += Vector3.up * Mathf.Lerp(roadLift, roadIslandHeight, blend[k]);

        if (useIsland)
        {
            float sea = minBase + seaLevelOffset;
            List<float> xs = new List<float>();
            List<float> zs = new List<float>();
            List<float> tops = new List<float>();
            for (int k = 0; k < m; k++)
            {
                if (blend[k] <= 0.02f) continue;
                xs.Add(pts[k].x);
                zs.Add(pts[k].z);
                tops.Add(Mathf.Lerp(sea - seabedDepth, pts[k].y - 0.4f, blend[k]));
            }
            moundX = xs.ToArray();
            moundZ = zs.ToArray();
            moundTop = tops.ToArray();
        }
        return pts;
    }

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * ((2f * p1)
                     + (-p0 + p2) * t
                     + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2
                     + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    void CreateRoad(Transform parent, List<Vector3> c, Vector3[] right, Material mat)
    {
        int m = c.Count;
        GameObject go = new GameObject("Road");
        go.transform.SetParent(parent, false);

        Vector3[] vertices = new Vector3[(m + 1) * 2];
        Vector2[] uvs = new Vector2[(m + 1) * 2];
        float distance = 0f;

        for (int k = 0; k <= m; k++)
        {
            int i = k % m;
            Vector3 leftPoint = c[i] - right[i] * roadWidth * 0.5f;
            Vector3 rightPoint = c[i] + right[i] * roadWidth * 0.5f;
            vertices[2 * k] = go.transform.InverseTransformPoint(leftPoint);
            vertices[2 * k + 1] = go.transform.InverseTransformPoint(rightPoint);

            float v = distance / roadWidth * uvTiling;
            uvs[2 * k] = new Vector2(0f, v);
            uvs[2 * k + 1] = new Vector2(1f, v);
            distance += Vector3.Distance(c[i], c[(i + 1) % m]);
        }

        int[] triangles = new int[m * 6];
        for (int k = 0; k < m; k++)
        {
            int a = 2 * k;
            int b = 2 * k + 1;
            int a2 = 2 * k + 2;
            int b2 = 2 * k + 3;
            triangles[6 * k] = a;
            triangles[6 * k + 1] = a2;
            triangles[6 * k + 2] = b;
            triangles[6 * k + 3] = b;
            triangles[6 * k + 4] = a2;
            triangles[6 * k + 5] = b2;
        }

        Mesh mesh = new Mesh();
        mesh.name = "RoadMesh";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        go.AddComponent<MeshCollider>().sharedMesh = mesh;
        go.isStatic = true;
    }

    void CreateWalls(Transform parent, List<Vector3> c, Vector3[] right, Material matA, Material matB)
    {
        int m = c.Count;
        Transform walls = new GameObject("Walls").transform;
        walls.SetParent(parent, false);
        float offset = roadWidth * 0.5f + wallThickness * 0.5f;
        float deck = StiltedRoad ? deckThickness : 0f;

        for (int k = 0; k < m; k++)
        {
            int next = (k + 1) % m;
            Vector3 middle = (c[k] + c[next]) * 0.5f;
            Vector3 direction = (c[next] - c[k]).normalized;
            Vector3 sideDir = (right[k] + right[next]).normalized;
            float length = Vector3.Distance(c[k], c[next]) * 1.3f;

            for (int side = -1; side <= 1; side += 2)
            {
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "Wall";
                wall.transform.SetParent(walls, false);
                wall.transform.position = middle + sideDir * offset * side + Vector3.up * (wallHeight - deck) * 0.5f;
                wall.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
                wall.transform.localScale = new Vector3(wallThickness, wallHeight + deck, length);
                wall.GetComponent<MeshRenderer>().sharedMaterial = (k % 2 == 0) ? matA : matB;
                wall.isStatic = true;
            }
        }
    }

    void CreateDecorations(Transform parent, List<Vector3> c)
    {
        List<DecorationItem> items = new List<DecorationItem>();
        float totalWeight = 0f;
        if (decorations != null)
        {
            foreach (DecorationItem item in decorations)
            {
                if (item == null || item.prefab == null || item.weight <= 0f) continue;
                items.Add(item);
                totalWeight += item.weight;
            }
        }
        if (items.Count == 0 || decorationCount <= 0) return;

        System.Random random = new System.Random(decorationSeed != 0 ? decorationSeed : System.Environment.TickCount);

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        float minY = float.MaxValue;
        foreach (Vector3 p in c)
        {
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
            minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
            minY = Mathf.Min(minY, p.y);
        }
        float margin = decorationMaxDistance;

        Transform group = new GameObject("Decorations").transform;
        group.SetParent(parent, false);
        int layer = LayerMask.NameToLayer(groundLayerName);

        List<Vector3> placed = new List<Vector3>();
        int attempts = 0;
        int maxAttempts = decorationCount * 40;

        while (placed.Count < decorationCount && attempts < maxAttempts)
        {
            attempts++;

            float x = Mathf.Lerp(minX - margin, maxX + margin, (float)random.NextDouble());
            float z = Mathf.Lerp(minZ - margin, maxZ + margin, (float)random.NextDouble());

            float roadDistance, roadHeight;
            SampleRoad(x, z, c, out roadDistance, out roadHeight);
            if (roadDistance < decorationMinDistance || roadDistance > decorationMaxDistance) continue;

            float groundHeight;
            if (StiltedRoad && sandSeabed)
            {
                float seaNow = SeaLevel(c);
                groundHeight = SeabedHeight(x, z, seaNow);
                if (groundHeight < seaNow + 0.15f) continue;
            }
            else
            {
                groundHeight = StiltedRoad ? SeaLevel(c) : TerrainHeight(x, z, c, GroundBase(minY));
            }
            if (islandMode && groundHeight < SeaLevel(c) + 0.15f) continue;
            Vector3 position = new Vector3(x, groundHeight, z);

            bool tooClose = false;
            foreach (Vector3 other in placed)
            {
                if (FlatDistance(position, other) < decorationSpacing)
                {
                    tooClose = true;
                    break;
                }
            }
            if (tooClose) continue;

            GameObject prefab = PickPrefab(items, totalWeight, random);
            GameObject instance = InstantiateDecoration(prefab, group);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
            float scale = Mathf.Lerp(decorationScaleRange.x, decorationScaleRange.y, (float)random.NextDouble());
            instance.transform.localScale = prefab.transform.localScale * scale;

            foreach (Transform t in instance.GetComponentsInChildren<Transform>(true))
            {
                if (layer >= 0) t.gameObject.layer = layer;
                t.gameObject.isStatic = true;
            }

            placed.Add(position);
        }

        Debug.Log("TrackGenerator: " + placed.Count + " decorations placed.");
    }

    GameObject PickPrefab(List<DecorationItem> items, float totalWeight, System.Random random)
    {
        float roll = (float)random.NextDouble() * totalWeight;
        foreach (DecorationItem item in items)
        {
            roll -= item.weight;
            if (roll <= 0f) return item.prefab;
        }
        return items[items.Count - 1].prefab;
    }

    GameObject InstantiateDecoration(GameObject prefab, Transform parent)
    {
#if UNITY_EDITOR
        GameObject linked = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
        if (linked != null) return linked;
#endif
        return Instantiate(prefab, parent);
    }

    float DistanceToRoad(Vector3 position, List<Vector3> c)
    {
        float best = float.MaxValue;
        foreach (Vector3 p in c)
            best = Mathf.Min(best, FlatDistance(position, p));
        return best;
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    void CreateGround(Transform parent, List<Vector3> c, Material mat)
    {
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        foreach (Vector3 p in c)
        {
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
            minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
            minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y);
        }

        float baseY = GroundBase(minY);
        float margin = Mathf.Max(groundMargin, (maxY - baseY) * slopeRunPerMeter + roadWidth + 40f);
        if (islandMode) margin = Mathf.Max(margin, 300f);
        minX -= margin; maxX += margin;
        minZ -= margin; maxZ += margin;

        float cell = Mathf.Max(0.5f, groundCellSize);
        int nx = Mathf.Clamp(Mathf.CeilToInt((maxX - minX) / cell), 2, 400);
        int nz = Mathf.Clamp(Mathf.CeilToInt((maxZ - minZ) / cell), 2, 400);

        Vector3[] vertices = new Vector3[(nx + 1) * (nz + 1)];
        Vector2[] uvs = new Vector2[vertices.Length];

        for (int iz = 0; iz <= nz; iz++)
        {
            for (int ix = 0; ix <= nx; ix++)
            {
                float x = Mathf.Lerp(minX, maxX, (float)ix / nx);
                float z = Mathf.Lerp(minZ, maxZ, (float)iz / nz);
                float y = TerrainHeight(x, z, c, baseY);
                int idx = iz * (nx + 1) + ix;
                vertices[idx] = new Vector3(x, y, z);
                uvs[idx] = new Vector2(x / groundUvTiling, z / groundUvTiling);
            }
        }

        int[] triangles = new int[nx * nz * 6];
        int t = 0;
        for (int iz = 0; iz < nz; iz++)
        {
            for (int ix = 0; ix < nx; ix++)
            {
                int v00 = iz * (nx + 1) + ix;
                int v10 = v00 + 1;
                int v01 = v00 + (nx + 1);
                int v11 = v01 + 1;
                triangles[t++] = v00; triangles[t++] = v01; triangles[t++] = v10;
                triangles[t++] = v10; triangles[t++] = v01; triangles[t++] = v11;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "TerrainMesh";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject ground = new GameObject("Ground");
        ground.transform.SetParent(parent, false);
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        ground.AddComponent<MeshRenderer>().sharedMaterial = mat;
        ground.AddComponent<MeshCollider>().sharedMesh = mesh;
        ground.isStatic = true;

        int groundLayer = LayerMask.NameToLayer(groundLayerName);
        if (groundLayer >= 0)
            ground.layer = groundLayer;
        else
            Debug.LogWarning("TrackGenerator: the layer '" + groundLayerName + "' does not exist. Create it (Layers > Edit Layers) to hide the ground on the minimap, then Generate Track again.");
    }

    float SeaLevel(List<Vector3> c)
    {
        if (StiltedRoad) return seaBaseY + seaLevelOffset;
        float minY = float.MaxValue;
        foreach (Vector3 p in c) minY = Mathf.Min(minY, p.y);
        if (islandMode) return minY - islandFreeboard;
        return minY - roadLift + seaLevelOffset;
    }

    void CreateSea(Transform parent, List<Vector3> c, Material mat)
    {
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        foreach (Vector3 p in c)
        {
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
            minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
        }
        float margin = Mathf.Max(groundMargin, 300f);
        float sizeX = (maxX - minX) + 2f * margin;
        float sizeZ = (maxZ - minZ) + 2f * margin;

        GameObject sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
        sea.name = "Ground";
        sea.transform.SetParent(parent, false);
        sea.transform.position = new Vector3((minX + maxX) * 0.5f, SeaLevel(c), (minZ + maxZ) * 0.5f);
        sea.transform.localScale = new Vector3(sizeX / 10f, 1f, sizeZ / 10f);
        sea.GetComponent<MeshRenderer>().sharedMaterial = mat;

        if (waterPulse && groundMaterial == null && (sandSeabed || islandMode))
        {
            WaterPulse pulse = sea.AddComponent<WaterPulse>();
            pulse.alphaMin = waterAlphaMin;
            pulse.alphaMax = waterAlphaMax;
            pulse.speed = waterPulseSpeed;
        }
        sea.isStatic = true;

        int groundLayer = LayerMask.NameToLayer(groundLayerName);
        if (groundLayer >= 0)
            sea.layer = groundLayer;
        else
            Debug.LogWarning("TrackGenerator: the layer '" + groundLayerName + "' does not exist. Create it (Layers > Edit Layers) to hide the sea on the minimap, then Generate Track again.");
    }

    void CreateStilts(Transform parent, List<Vector3> c, Vector3[] right, Material mat)
    {
        float sea = SeaLevel(c);
        float bottomY = sea - stiltExtraDepth;
        int layer = LayerMask.NameToLayer(groundLayerName);

        Transform group = new GameObject("Stilts").transform;
        group.SetParent(parent, false);

        int m = c.Count;
        float travelled = 0f;
        float nextStation = 0f;
        float sideOffset = roadWidth * 0.5f - stiltRadius - 0.3f;

        for (int k = 0; k < m; k++)
        {
            if (travelled >= nextStation)
            {
                nextStation += Mathf.Max(2f, stiltSpacing);

                float topY = c[k].y - deckThickness - 0.05f;
                float height = topY - bottomY;
                bool buried = sandSeabed && SeabedHeight(c[k].x, c[k].z, sea) > topY - 0.2f;
                if (height > 0.1f && !buried)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Vector3 horizontal = c[k] + right[k] * side * sideOffset;
                        float pillarBottom = sandSeabed ? SeabedHeight(horizontal.x, horizontal.z, sea) - 0.5f : bottomY;
                        float pillarHeight = topY - pillarBottom;
                        if (pillarHeight < 0.1f) continue;
                        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        pillar.name = "Stilt";
                        pillar.transform.SetParent(group, false);
                        pillar.transform.position = new Vector3(horizontal.x, (topY + pillarBottom) * 0.5f, horizontal.z);
                        pillar.transform.localScale = new Vector3(stiltRadius * 2f, pillarHeight * 0.5f, stiltRadius * 2f);
                        FinishStiltPart(pillar, mat, layer);
                    }

                    GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    beam.name = "StiltBeam";
                    beam.transform.SetParent(group, false);
                    beam.transform.position = new Vector3(c[k].x, topY - 0.3f, c[k].z);
                    beam.transform.rotation = Quaternion.LookRotation(Vector3.Cross(right[k], Vector3.up), Vector3.up);
                    beam.transform.localScale = new Vector3(roadWidth, 0.6f, stiltRadius * 2f);
                    FinishStiltPart(beam, mat, layer);
                }
            }
            travelled += Vector3.Distance(c[k], c[(k + 1) % m]);
        }
    }

    void FinishStiltPart(GameObject part, Material mat, int layer)
    {
        part.GetComponent<MeshRenderer>().sharedMaterial = mat;
        DestroyImmediate(part.GetComponent<Collider>());
        if (layer >= 0) part.layer = layer;
        part.isStatic = true;
    }

    float GroundBase(float roadMinY)
    {
        return islandMode ? roadMinY - islandDepth : roadMinY - 0.1f;
    }

    float BedHeight(float x, float z, List<Vector3> c, float sea, float baseY)
    {
        if (islandMode) return TerrainHeight(x, z, c, baseY);
        return SeabedHeight(x, z, sea);
    }

    float MoundHeight(float x, float z, float sea)
    {
        if (moundX == null) return float.MinValue;
        float flatEnd = roadWidth * 0.5f + wallThickness + roadIslandFlatWidth;
        float beach = Mathf.Max(1f, roadIslandBeach);
        float outer = flatEnd + beach;
        float flat2 = flatEnd * flatEnd;
        float outer2 = outer * outer;
        float floorY = sea - seabedDepth;
        float best = float.MinValue;
        for (int i = 0; i < moundX.Length; i++)
        {
            float dx = x - moundX[i];
            float dz = z - moundZ[i];
            float d2 = dx * dx + dz * dz;
            if (d2 >= outer2) continue;
            float h;
            if (d2 <= flat2)
            {
                h = moundTop[i];
            }
            else
            {
                float t = Mathf.Clamp01((Mathf.Sqrt(d2) - flatEnd) / beach);
                float sm = t * t * (3f - 2f * t);
                h = Mathf.Lerp(moundTop[i], floorY, sm);
            }
            if (h > best) best = h;
        }
        return best;
    }

    float SeabedHeight(float x, float z, float sea)
    {
        float n1 = Mathf.PerlinNoise(x * islandNoiseScale + 500f, z * islandNoiseScale + 500f);
        float n2 = Mathf.PerlinNoise(x * islandNoiseScale * 3.1f + 900f, z * islandNoiseScale * 3.1f + 900f);
        float n = n1 * 0.85f + n2 * 0.15f;
        float top = randomIslets ? Mathf.Max(0.5f, Mathf.Min(islandHeight, roadLift - 1.5f)) : -0.6f;
        float t = Mathf.Clamp01(Mathf.InverseLerp(0.28f, 0.78f, n));
        float noiseHeight = sea + Mathf.Lerp(-seabedDepth, top, t);
        return Mathf.Max(noiseHeight, MoundHeight(x, z, sea));
    }

    void CreateSeabed(Transform parent, List<Vector3> c, Material mat)
    {
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        foreach (Vector3 p in c)
        {
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
            minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
        }
        float margin = Mathf.Max(groundMargin, 300f);
        minX -= margin; maxX += margin;
        minZ -= margin; maxZ += margin;

        float sea = SeaLevel(c);
        float cell = Mathf.Max(1f, seabedCellSize);
        int nx = Mathf.Clamp(Mathf.CeilToInt((maxX - minX) / cell), 2, 400);
        int nz = Mathf.Clamp(Mathf.CeilToInt((maxZ - minZ) / cell), 2, 400);

        Vector3[] vertices = new Vector3[(nx + 1) * (nz + 1)];
        Vector2[] uvs = new Vector2[vertices.Length];

        for (int iz = 0; iz <= nz; iz++)
        {
            for (int ix = 0; ix <= nx; ix++)
            {
                float x = Mathf.Lerp(minX, maxX, (float)ix / nx);
                float z = Mathf.Lerp(minZ, maxZ, (float)iz / nz);
                int idx = iz * (nx + 1) + ix;
                vertices[idx] = new Vector3(x, SeabedHeight(x, z, sea), z);
                uvs[idx] = new Vector2(x / groundUvTiling, z / groundUvTiling);
            }
        }

        int[] triangles = new int[nx * nz * 6];
        int t = 0;
        for (int iz = 0; iz < nz; iz++)
        {
            for (int ix = 0; ix < nx; ix++)
            {
                int v00 = iz * (nx + 1) + ix;
                int v10 = v00 + 1;
                int v01 = v00 + (nx + 1);
                int v11 = v01 + 1;
                triangles[t++] = v00; triangles[t++] = v01; triangles[t++] = v10;
                triangles[t++] = v10; triangles[t++] = v01; triangles[t++] = v11;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "SeabedMesh";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject seabed = new GameObject("Seabed");
        seabed.transform.SetParent(parent, false);
        seabed.AddComponent<MeshFilter>().sharedMesh = mesh;
        seabed.AddComponent<MeshRenderer>().sharedMaterial = mat;
        seabed.AddComponent<MeshCollider>().sharedMesh = mesh;
        seabed.isStatic = true;

        int groundLayer = LayerMask.NameToLayer(groundLayerName);
        if (groundLayer >= 0) seabed.layer = groundLayer;
    }

    static float Rand(System.Random rng, float min, float max)
    {
        return Mathf.Lerp(min, max, (float)rng.NextDouble());
    }

    Material[] MakePalette(Material baseMat, Color[] colors, string prefix)
    {
        Material[] result = new Material[colors.Length];
        for (int i = 0; i < colors.Length; i++)
            result[i] = MakeMaterial(baseMat, colors[i], prefix + i);
        return result;
    }

    GameObject NewPart(PrimitiveType type, Transform parent, Material mat, int layer, bool isStatic)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.transform.SetParent(parent, false);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        DestroyImmediate(go.GetComponent<Collider>());
        if (layer >= 0) go.layer = layer;
        go.isStatic = isStatic;
        return go;
    }

    List<Vector3> ScatterUnderwater(List<Vector3> c, System.Random rng, int count, float spacing, float minRoadDistance, float maxRoadDistance, float minDepth, float clearRadius)
    {
        List<Vector3> result = new List<Vector3>();
        if (count <= 0) return result;

        float sea = SeaLevel(c);
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        foreach (Vector3 p in c)
        {
            minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x);
            minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
        }
        float margin = maxRoadDistance;
        float roadMinY = float.MaxValue;
        foreach (Vector3 rp in c) roadMinY = Mathf.Min(roadMinY, rp.y);
        float baseY = GroundBase(roadMinY);

        int attempts = 0;
        int maxAttempts = count * 60;
        while (result.Count < count && attempts < maxAttempts)
        {
            attempts++;

            float x = Rand(rng, minX - margin, maxX + margin);
            float z = Rand(rng, minZ - margin, maxZ + margin);

            float roadDistance, roadHeight;
            SampleRoad(x, z, c, out roadDistance, out roadHeight);
            if (roadDistance < minRoadDistance || roadDistance > maxRoadDistance) continue;

            float y = BedHeight(x, z, c, sea, baseY);
            if (sea - y < minDepth) continue;

            if (clearRadius > 0f)
            {
                bool shallow = false;
                for (int i = 0; i < 4; i++)
                {
                    float a = i * Mathf.PI * 0.5f;
                    float sy = BedHeight(x + Mathf.Cos(a) * clearRadius, z + Mathf.Sin(a) * clearRadius, c, sea, baseY);
                    if (sea - sy < minDepth * 0.5f)
                    {
                        shallow = true;
                        break;
                    }
                }
                if (shallow) continue;
            }

            Vector3 position = new Vector3(x, y, z);
            if (spacing > 0f)
            {
                bool tooClose = false;
                foreach (Vector3 other in result)
                {
                    if (FlatDistance(position, other) < spacing)
                    {
                        tooClose = true;
                        break;
                    }
                }
                if (tooClose) continue;
            }

            result.Add(position);
        }
        return result;
    }

    void CreateSeaLife(Transform parent, List<Vector3> c, Material baseMat)
    {
        System.Random rng = new System.Random(seaLifeSeed != 0 ? seaLifeSeed : System.Environment.TickCount);
        float sea = SeaLevel(c);
        int layer = LayerMask.NameToLayer(groundLayerName);

        Transform group = new GameObject("SeaLife").transform;
        group.SetParent(parent, false);

        Material[] coralPalette = MakePalette(baseMat, new Color[]
        {
            new Color(1f, 0.35f, 0.45f), new Color(1f, 0.55f, 0.15f), new Color(0.7f, 0.3f, 0.9f),
            new Color(0.95f, 0.85f, 0.2f), new Color(0.2f, 0.8f, 0.75f), new Color(1f, 0.5f, 0.7f)
        }, "CoralAuto");
        Material[] fishPalette = MakePalette(baseMat, new Color[]
        {
            new Color(1f, 0.6f, 0.1f), new Color(0.2f, 0.6f, 1f), new Color(1f, 0.9f, 0.2f),
            new Color(0.9f, 0.3f, 0.5f), new Color(0.4f, 0.9f, 0.6f), new Color(0.85f, 0.85f, 0.95f)
        }, "FishAuto");
        Material weedMat = MakeMaterial(baseMat, new Color(0.1f, 0.55f, 0.25f), "SeaweedAuto");
        Material eyeMat = MakeMaterial(baseMat, new Color(0.05f, 0.05f, 0.05f), "FishEyeAuto");

        List<Vector3> coralSpots = ScatterUnderwater(c, rng, coralCount, coralSpacing, seaLifeMinDistance, seaLifeMaxDistance, 0.5f, 0f);
        foreach (Vector3 spot in coralSpots)
            CreateCoral(group, spot, rng, coralPalette, layer);

        List<Vector3> weedSpots = ScatterUnderwater(c, rng, seaweedCount, 1.5f, seaLifeMinDistance, seaLifeMaxDistance, 1.2f, 0f);
        foreach (Vector3 spot in weedSpots)
            CreateSeaweed(group, spot, rng, weedMat, layer, sea - spot.y);

        List<Vector3> homes = ScatterUnderwater(c, rng, fishSchools, fishRoamRadius, seaLifeMinDistance, seaLifeMaxDistance, 3f, fishRoamRadius);
        int fishTotal = 0;
        foreach (Vector3 home in homes)
        {
            for (int i = 0; i < fishPerSchool; i++)
            {
                CreateFish(group, home, rng, fishPalette, eyeMat, layer, sea);
                fishTotal++;
            }
        }

        Debug.Log("TrackGenerator: " + coralSpots.Count + " corals, " + weedSpots.Count + " seaweeds, " + fishTotal + " fish.");
    }

    void CreateCoral(Transform parent, Vector3 position, System.Random rng, Material[] palette, int layer)
    {
        Material mat = palette[rng.Next(palette.Length)];
        float scale = Rand(rng, coralScaleRange.x, coralScaleRange.y);

        GameObject root = new GameObject("Coral");
        root.transform.SetParent(parent, false);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, Rand(rng, 0f, 360f), 0f);

        int type = rng.Next(3);
        if (type == 0)
        {
            int branches = rng.Next(4, 8);
            for (int i = 0; i < branches; i++)
            {
                float tilt = Rand(rng, 10f, 45f);
                float yaw = (float)i / branches * 360f + Rand(rng, 0f, 30f);
                float length = Rand(rng, 0.8f, 1.8f) * scale;

                GameObject pivot = new GameObject("Branch");
                pivot.transform.SetParent(root.transform, false);
                pivot.transform.localRotation = Quaternion.Euler(tilt, yaw, 0f);

                GameObject stem = NewPart(PrimitiveType.Capsule, pivot.transform, mat, layer, true);
                stem.transform.localPosition = new Vector3(0f, length * 0.5f, 0f);
                stem.transform.localScale = new Vector3(0.22f * scale, length * 0.5f, 0.22f * scale);

                GameObject tip = NewPart(PrimitiveType.Sphere, pivot.transform, mat, layer, true);
                tip.transform.localPosition = new Vector3(0f, length, 0f);
                tip.transform.localScale = Vector3.one * 0.32f * scale;
            }
        }
        else if (type == 1)
        {
            int domes = rng.Next(1, 4);
            for (int i = 0; i < domes; i++)
            {
                float width = Rand(rng, 0.7f, 1.5f) * scale;
                GameObject dome = NewPart(PrimitiveType.Sphere, root.transform, mat, layer, true);
                Vector3 local = i == 0
                    ? new Vector3(0f, width * 0.1f, 0f)
                    : new Vector3(Rand(rng, -1f, 1f) * scale, width * 0.05f, Rand(rng, -1f, 1f) * scale);
                dome.transform.localPosition = local;
                dome.transform.localScale = new Vector3(width, width * 0.6f, width);
            }
        }
        else
        {
            int tubes = rng.Next(3, 7);
            for (int i = 0; i < tubes; i++)
            {
                float height = Rand(rng, 0.6f, 1.6f) * scale;
                GameObject tube = NewPart(PrimitiveType.Cylinder, root.transform, mat, layer, true);
                tube.transform.localPosition = new Vector3(Rand(rng, -0.5f, 0.5f) * scale, height * 0.5f - 0.05f, Rand(rng, -0.5f, 0.5f) * scale);
                tube.transform.localScale = new Vector3(0.3f * scale, height * 0.5f, 0.3f * scale);
            }
        }
    }

    void CreateSeaweed(Transform parent, Vector3 position, System.Random rng, Material mat, int layer, float depth)
    {
        GameObject root = new GameObject("Seaweed");
        root.transform.SetParent(parent, false);
        root.transform.position = position;

        float maxHeight = Mathf.Max(0.5f, depth - 0.3f);
        int blades = rng.Next(3, 6);
        for (int i = 0; i < blades; i++)
        {
            float height = Mathf.Min(Rand(rng, seaweedHeightRange.x, seaweedHeightRange.y), maxHeight);

            GameObject pivot = new GameObject("Blade");
            pivot.transform.SetParent(root.transform, false);
            pivot.transform.localPosition = new Vector3(Rand(rng, -0.4f, 0.4f), 0f, Rand(rng, -0.4f, 0.4f));

            GameObject blade = NewPart(PrimitiveType.Capsule, pivot.transform, mat, layer, false);
            blade.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            blade.transform.localScale = new Vector3(0.18f, height * 0.5f, 0.06f);

            SeaweedSway sway = pivot.AddComponent<SeaweedSway>();
            sway.amount = Rand(rng, 6f, 14f);
            sway.speed = Rand(rng, 0.8f, 1.6f);
            sway.phase = Rand(rng, 0f, 10f);
        }
    }

    void CreateFish(Transform parent, Vector3 home, System.Random rng, Material[] palette, Material eyeMat, int layer, float sea)
    {
        Material mat = palette[rng.Next(palette.Length)];
        float size = Rand(rng, fishSizeRange.x, fishSizeRange.y);

        float minY = home.y + 1f;
        float maxY = Mathf.Max(minY + 0.5f, sea - 0.8f);

        GameObject fish = new GameObject("Fish");
        fish.transform.SetParent(parent, false);
        fish.transform.position = new Vector3(
            home.x + Rand(rng, -1f, 1f) * fishRoamRadius * 0.5f,
            Rand(rng, minY, maxY),
            home.z + Rand(rng, -1f, 1f) * fishRoamRadius * 0.5f);
        fish.transform.rotation = Quaternion.Euler(0f, Rand(rng, 0f, 360f), 0f);

        GameObject body = NewPart(PrimitiveType.Sphere, fish.transform, mat, layer, false);
        body.transform.localScale = new Vector3(0.3f * size, 0.45f * size, 1f * size);

        GameObject fin = NewPart(PrimitiveType.Cube, fish.transform, mat, layer, false);
        fin.transform.localPosition = new Vector3(0f, 0.25f * size, -0.05f * size);
        fin.transform.localScale = new Vector3(0.04f * size, 0.2f * size, 0.35f * size);

        for (int side = -1; side <= 1; side += 2)
        {
            GameObject eye = NewPart(PrimitiveType.Sphere, fish.transform, eyeMat, layer, false);
            eye.transform.localPosition = new Vector3(side * 0.13f * size, 0.1f * size, 0.35f * size);
            eye.transform.localScale = Vector3.one * 0.08f * size;
        }

        GameObject tailPivot = new GameObject("TailPivot");
        tailPivot.transform.SetParent(fish.transform, false);
        tailPivot.transform.localPosition = new Vector3(0f, 0f, -0.45f * size);

        GameObject tail = NewPart(PrimitiveType.Cube, tailPivot.transform, mat, layer, false);
        tail.transform.localPosition = new Vector3(0f, 0f, -0.15f * size);
        tail.transform.localScale = new Vector3(0.04f * size, 0.4f * size, 0.3f * size);

        FishSwim swim = fish.AddComponent<FishSwim>();
        swim.center = home;
        swim.radius = fishRoamRadius;
        swim.minY = minY;
        swim.maxY = maxY;
        swim.speed = Rand(rng, fishSpeedRange.x, fishSpeedRange.y);
        swim.turnSpeed = Rand(rng, 1.5f, 3f);
        swim.tail = tailPivot.transform;
    }

    Material MakeWater(Material baseMat)
    {
        Color col = waterColor;
        col.a = waterAlphaMax;
        Material water = MakeMaterial(baseMat, col, "WaterAuto");
        MakeTransparent(water, waterAlphaMax);
        return water;
    }

    void MakeTransparent(Material m, float alpha)
    {
        Color col = m.color;
        col.a = alpha;
        m.color = col;

        if (m.HasProperty("_Surface"))
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
        else if (m.HasProperty("_Mode"))
        {
            m.SetFloat("_Mode", 3f);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_ALPHABLEND_ON");
            m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
    }

    float TerrainHeight(float x, float z, List<Vector3> c, float baseY)
    {
        float dist, roadHeight;
        SampleRoad(x, z, c, out dist, out roadHeight);

        float roadHalf = roadWidth * 0.5f;
        float under = Mathf.Clamp01((roadHalf - 0.5f - dist) / 2f);
        float depth = Mathf.Lerp(groundDepth, Mathf.Max(groundDepth, roadUnderDepth), under);

        float roadY = roadHeight - depth;
        float flatEnd = roadHalf + wallThickness + groundShoulder;
        if (dist <= flatEnd) return roadY;

        float run = islandMode ? islandSlopeRun : Mathf.Max(minSlopeRun, Mathf.Max(0f, roadY - baseY) * slopeRunPerMeter);
        float t = Mathf.Clamp01((dist - flatEnd) / run);
        float s = t * t * (3f - 2f * t);

        float h = Mathf.Lerp(roadY, baseY, s);
        if (terrainNoiseHeight > 0f)
        {
            float n = Mathf.PerlinNoise(x * terrainNoiseScale + 1000f, z * terrainNoiseScale + 1000f) - 0.5f;
            h += n * 2f * terrainNoiseHeight * s;
        }
        return h;
    }

    void SampleRoad(float x, float z, List<Vector3> c, out float dist, out float y)
    {
        float best = float.MaxValue;
        y = 0f;
        int m = c.Count;
        for (int k = 0; k < m; k++)
        {
            Vector3 a = c[k];
            Vector3 b = c[(k + 1) % m];
            float abx = b.x - a.x, abz = b.z - a.z;
            float len2 = abx * abx + abz * abz;
            float t = len2 > 0f ? Mathf.Clamp01(((x - a.x) * abx + (z - a.z) * abz) / len2) : 0f;
            float dx = x - (a.x + abx * t);
            float dz = z - (a.z + abz * t);
            float d2 = dx * dx + dz * dz;
            if (d2 < best)
            {
                best = d2;
                y = Mathf.Lerp(a.y, b.y, t);
            }
        }
        dist = Mathf.Sqrt(best);
    }

    void CreateStartLine(Transform parent, List<Vector3> c, Vector3[] tan, Material mat)
    {
        GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "StartLine";
        line.transform.SetParent(parent, false);
        line.transform.position = c[0] + Vector3.up * 0.03f;
        line.transform.rotation = Quaternion.LookRotation(tan[0], Vector3.up);
        line.transform.localScale = new Vector3(roadWidth, 0.02f, 1.5f);
        line.GetComponent<MeshRenderer>().sharedMaterial = mat;
        DestroyImmediate(line.GetComponent<Collider>());
    }

    Checkpoint[] CreateCheckpoints(Transform parent, List<Vector3> c, Vector3[] tan)
    {
        int m = c.Count;
        int count = Mathf.Max(2, checkpointCount);
        Transform group = new GameObject("Checkpoints").transform;
        group.SetParent(parent, false);

        Checkpoint[] result = new Checkpoint[count];
        for (int i = 0; i < count; i++)
        {
            int k = Mathf.RoundToInt((float)i * m / count) % m;
            GameObject go = new GameObject("Checkpoint_" + i.ToString("00"));
            go.transform.SetParent(group, false);
            go.transform.position = c[k] + Vector3.up * 3f;
            go.transform.rotation = Quaternion.LookRotation(tan[k], Vector3.up);

            BoxCollider box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(roadWidth + 2f * wallThickness, 8f, 6f);

            result[i] = go.AddComponent<Checkpoint>();
        }
        return result;
    }

    Transform CreateWaypoints(Transform parent, List<Vector3> c)
    {
        int m = c.Count;
        int count = Mathf.Max(8, waypointCount);
        Transform group = new GameObject("Waypoints").transform;
        group.SetParent(parent, false);

        for (int i = 0; i < count; i++)
        {
            int k = Mathf.RoundToInt((float)(i + 1) * m / count) % m;
            GameObject go = new GameObject("WP_" + i.ToString("00"));
            go.transform.SetParent(group, false);
            go.transform.position = c[k];
        }
        return group;
    }

    Transform[] CreateSpawnPoints(Transform parent, List<Vector3> c, Vector3[] tan, Vector3[] right, float averageSpacing)
    {
        int m = c.Count;
        Transform group = new GameObject("SpawnPoints").transform;
        group.SetParent(parent, false);

        int firstRowBack = Mathf.Max(1, Mathf.RoundToInt(gridFirstRowDistance / averageSpacing));
        int rowStep = Mathf.Max(1, Mathf.RoundToInt(gridRowSpacing / averageSpacing));
        float sideOffset = Mathf.Min(gridSideOffset, roadWidth * 0.5f - 1.5f);

        int size = Mathf.Max(1, gridSize);
        Transform[] result = new Transform[size];
        for (int i = 0; i < size; i++)
        {
            int row = i / 2;
            int side = (i % 2 == 0) ? -1 : 1;
            int k = (((m - firstRowBack - row * rowStep) % m) + m) % m;

            GameObject go = new GameObject("Spawn_" + i);
            go.transform.SetParent(group, false);
            go.transform.position = c[k] + right[k] * side * sideOffset + Vector3.up * 1.2f;
            go.transform.rotation = Quaternion.LookRotation(tan[k], Vector3.up);
            result[i] = go.transform;
        }
        return result;
    }

    void CreateBonusBoxes(Transform parent, List<Vector3> c, Vector3[] right, Material baseMat)
    {
        if (bonusRowCount <= 0 || bonusBoxesPerRow <= 0) return;

        int m = c.Count;
        Transform group = new GameObject("BonusBoxes").transform;
        group.SetParent(parent, false);

        Material nitroMat = MakeGlowMaterial(baseMat, new Color(0.1f, 0.8f, 1f), "BoxNitroAuto");
        Material teleportMat = MakeGlowMaterial(baseMat, new Color(1f, 0.8f, 0.1f), "BoxTeleportAuto");

        int n = bonusBoxesPerRow;
        float usable = Mathf.Max(0f, roadWidth - 4f);

        for (int i = 0; i < bonusRowCount; i++)
        {
            int k = Mathf.RoundToInt((i + 0.5f) * m / bonusRowCount) % m;
            bool rowHasTeleport = false;
            for (int j = 0; j < n; j++)
            {
                float lateral = n == 1 ? 0f : (j / (float)(n - 1) - 0.5f) * usable;

                GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = "BonusBox";
                box.transform.SetParent(group, false);
                box.transform.position = c[k] + right[k] * lateral + Vector3.up * bonusBoxHeight;
                box.transform.localScale = Vector3.one * bonusBoxSize;
                box.GetComponent<BoxCollider>().isTrigger = true;

                bool teleport = !rowHasTeleport && Random.value < teleportChance;
                if (teleport) rowHasTeleport = true;
                BonusBox bonus = box.AddComponent<BonusBox>();
                bonus.type = teleport ? BonusBox.BonusType.Teleport : BonusBox.BonusType.Nitro;
                bonus.teleportDistance = teleportDistance;
                bonus.respawnTime = bonusRespawnTime;
                box.GetComponent<MeshRenderer>().sharedMaterial = teleport ? teleportMat : nitroMat;
            }
        }
    }

    void CreateBoostPads(Transform parent, List<Vector3> c, Vector3[] tan, Vector3[] right, Material baseMat, float averageSpacing)
    {
        if (boostPadCount <= 0) return;

        int m = c.Count;
        Transform group = new GameObject("BoostPads").transform;
        group.SetParent(parent, false);

        Material slabMat = MakeMaterial(baseMat, new Color(0.1f, 0.12f, 0.15f), "PadBaseAuto");
        Material arrowMat = MakeGlowMaterial(baseMat, new Color(1f, 0.55f, 0.05f), "PadArrowAuto");

        List<int> bonusIndices = new List<int>();
        for (int i = 0; i < bonusRowCount; i++)
            bonusIndices.Add(Mathf.RoundToInt((i + 0.5f) * m / Mathf.Max(1, bonusRowCount)) % m);
        int minGap = Mathf.Max(2, Mathf.RoundToInt(30f / Mathf.Max(0.1f, averageSpacing)));

        float width = roadWidth * boostPadWidthRatio;
        float armLength = width * 0.38f;
        float[] lateralSteps = { 0f, -0.25f, 0.25f };

        for (int j = 0; j < boostPadCount; j++)
        {
            int k = Mathf.RoundToInt((j + 0.25f) * m / boostPadCount) % m;
            for (int tries = 0; tries < 20; tries++)
            {
                bool near = false;
                foreach (int b in bonusIndices)
                {
                    int diff = Mathf.Abs(k - b);
                    diff = Mathf.Min(diff, m - diff);
                    if (diff < minGap)
                    {
                        near = true;
                        break;
                    }
                }
                if (!near) break;
                k = (k + Mathf.Max(1, minGap / 2)) % m;
            }

            GameObject pad = new GameObject("BoostPad_" + j.ToString("00"));
            pad.transform.SetParent(group, false);
            pad.transform.position = c[k] + right[k] * lateralSteps[j % 3] * roadWidth + Vector3.up * 0.03f;
            pad.transform.rotation = Quaternion.LookRotation(tan[k], Vector3.up);

            BoxCollider box = pad.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 1.5f, 0f);
            box.size = new Vector3(width, 3f, boostPadLength);

            GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.name = "Slab";
            slab.transform.SetParent(pad.transform, false);
            slab.transform.localPosition = Vector3.zero;
            slab.transform.localScale = new Vector3(width, 0.02f, boostPadLength);
            slab.GetComponent<MeshRenderer>().sharedMaterial = slabMat;
            DestroyImmediate(slab.GetComponent<Collider>());

            for (int a = 0; a < 3; a++)
            {
                float apexZ = (a - 1) * boostPadLength * 0.28f + armLength * 0.35f;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 dir = new Vector3(side * 0.7071f, 0f, -0.7071f);
                    GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    arm.name = "Arrow";
                    arm.transform.SetParent(pad.transform, false);
                    arm.transform.localPosition = new Vector3(0f, 0.02f, apexZ) + dir * armLength * 0.5f;
                    arm.transform.localRotation = Quaternion.LookRotation(dir, Vector3.up);
                    arm.transform.localScale = new Vector3(0.45f, 0.02f, armLength);
                    arm.GetComponent<MeshRenderer>().sharedMaterial = arrowMat;
                    DestroyImmediate(arm.GetComponent<Collider>());
                }
            }

            SpeedPad speedPad = pad.AddComponent<SpeedPad>();
            speedPad.speedMultiplier = boostMultiplier;
            speedPad.duration = boostDuration;
            speedPad.impulse = boostImpulse;
            speedPad.acceleration = boostAcceleration;
        }
    }

    Material MakeGlowMaterial(Material baseMat, Color color, string materialName)
    {
        Material m = MakeMaterial(baseMat, color, materialName);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        m.SetColor("_EmissionColor", color * 4f);
        return m;
    }

    void CreateStreetLamps(Transform parent, List<Vector3> c, Vector3[] right, Material baseMat)
    {
        if (lampSpacing <= 0f) return;

        Transform group = new GameObject("StreetLamps").transform;
        group.SetParent(parent, false);

        Color glow = new Color(1f, 0.85f, 0.55f);
        Material poleMat = MakeMaterial(baseMat, new Color(0.25f, 0.27f, 0.3f), "LampPoleAuto");
        Material headMat = MakeGlowMaterial(baseMat, glow, "LampHeadAuto");

        float side = StiltedRoad ? roadWidth * 0.5f + wallThickness * 0.5f : roadWidth * 0.5f + wallThickness + lampDistanceFromWall;
        int m = c.Count;
        float travelled = 0f;
        float next = lampSpacing * 0.5f;
        int count = 0;

        for (int k = 0; k < m; k++)
        {
            travelled += Vector3.Distance(c[k], c[(k + 1) % m]);
            if (travelled < next) continue;
            next += lampSpacing;

            int sign = count % 2 == 0 ? 1 : -1;
            CreateStreetLamp(group, c[k], right[k], sign, side, glow, poleMat, headMat);
            count++;
        }
    }

    void CreateStreetLamp(Transform parent, Vector3 roadPoint, Vector3 right, int sign, float side, Color glow, Material poleMat, Material headMat)
    {
        Vector3 basePosition = roadPoint + right * sign * side;
        basePosition.y = StiltedRoad ? roadPoint.y + wallHeight - 0.05f : roadPoint.y - groundDepth;
        Vector3 towardRoad = -right * sign;

        GameObject lamp = new GameObject("StreetLamp");
        lamp.transform.SetParent(parent, false);
        lamp.transform.position = basePosition;
        lamp.transform.rotation = Quaternion.LookRotation(towardRoad, Vector3.up);

        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "Pole";
        pole.transform.SetParent(lamp.transform, false);
        pole.transform.localPosition = new Vector3(0f, lampHeight * 0.5f, 0f);
        pole.transform.localScale = new Vector3(0.3f, lampHeight * 0.5f, 0.3f);
        pole.GetComponent<MeshRenderer>().sharedMaterial = poleMat;
        DestroyImmediate(pole.GetComponent<Collider>());

        GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
        arm.name = "Arm";
        arm.transform.SetParent(lamp.transform, false);
        arm.transform.localPosition = new Vector3(0f, lampHeight, lampArmLength * 0.5f);
        arm.transform.localScale = new Vector3(0.2f, 0.2f, lampArmLength);
        arm.GetComponent<MeshRenderer>().sharedMaterial = poleMat;
        DestroyImmediate(arm.GetComponent<Collider>());

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "Head";
        head.transform.SetParent(lamp.transform, false);
        head.transform.localPosition = new Vector3(0f, lampHeight - 0.1f, lampArmLength);
        head.transform.localScale = new Vector3(0.9f, 0.25f, 0.9f);
        MeshRenderer headRenderer = head.GetComponent<MeshRenderer>();
        headRenderer.sharedMaterial = headMat;
        DestroyImmediate(head.GetComponent<Collider>());

        GameObject lightObject = new GameObject("Light");
        lightObject.transform.SetParent(lamp.transform, false);
        lightObject.transform.localPosition = new Vector3(0f, lampHeight - 0.4f, lampArmLength);
        lightObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Spot;
        light.spotAngle = 120f;
        light.innerSpotAngle = 60f;
        light.range = lampRange;
        light.intensity = lampIntensity;
        light.color = glow;
        light.shadows = LightShadows.None;
        light.enabled = false;

        StreetLamp streetLamp = lamp.AddComponent<StreetLamp>();
        streetLamp.lampLight = light;
        streetLamp.head = headRenderer;
        streetLamp.glowColor = glow;
    }

    Material GetDefaultMaterial()
    {
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Material mat = temp.GetComponent<MeshRenderer>().sharedMaterial;
        DestroyImmediate(temp);
        return mat;
    }

    Material MakeMaterial(Material baseMat, Color color, string materialName)
    {
        Material m = new Material(baseMat);
        m.color = color;
        m.name = materialName;
        return m;
    }

    void MarkDirty(Object obj)
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(obj);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    void OnDrawGizmos()
    {
        List<Vector3> cps = GetControlPoints();
        if (cps.Count < 4) return;

        Gizmos.color = Color.yellow;
        foreach (Vector3 p in cps) Gizmos.DrawSphere(p, 2f);

        List<Vector3> c = BuildCenterline(cps);
        Gizmos.color = Color.cyan;
        for (int k = 0; k < c.Count; k++)
            Gizmos.DrawLine(c[k], c[(k + 1) % c.Count]);
    }
}