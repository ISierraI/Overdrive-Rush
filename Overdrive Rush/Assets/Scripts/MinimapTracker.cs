using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Minimap that shows the WHOLE track and a dot for every car (player + AI).
// - A camera above the track draws the map into a Render Texture (shown by a Raw Image).
//   If you did not create a Render Texture asset, the script makes one by itself.
// - This script places that camera automatically, then moves one dot per car on top of the map.
// The dot is a small rectangle that turns with the car, so you can see where each car is heading.
public class MinimapTracker : MonoBehaviour
{
    public RectTransform mapRect;       // the Raw Image that shows the Render Texture (must be a square)
    public Camera minimapCamera;        // the camera above the track (its Output Texture = the Render Texture)

    [Header("Camera (placed automatically)")]
    public int textureSize = 512;       // size of the picture, used only if the camera has no Render Texture
    public float cameraHeight = 300f;
    public float margin = 1.15f;        // 1.15 = 15% of free space around the track

    [Header("Dots")]
    public Sprite dotSprite;            // optional: a circle looks nicer than a rectangle
    public Vector2 playerDotSize = new Vector2(14f, 20f);
    public Vector2 aiDotSize = new Vector2(10f, 14f);
    public Color playerColor = Color.yellow;
    public Color aiColor = Color.red;

    Dictionary<RacerProgress, RectTransform> dots = new Dictionary<RacerProgress, RectTransform>();
    bool cameraPlaced = false;
    RenderTexture createdTexture;       

    void Start()
    {
        if (minimapCamera == null || mapRect == null) return;

        if (minimapCamera.targetTexture == null)
        {
            createdTexture = new RenderTexture(textureSize, textureSize, 16);
            createdTexture.name = "MinimapRT (automatic)";
            minimapCamera.targetTexture = createdTexture;
        }

        RawImage rawImage = mapRect.GetComponent<RawImage>();
        if (rawImage != null) rawImage.texture = minimapCamera.targetTexture;
    }

    void OnDestroy()
    {
        if (createdTexture != null) createdTexture.Release();
    }

    void Update()
    {
        RaceManager race = RaceManager.Instance;
        if (race == null || mapRect == null || minimapCamera == null) return;

        if (!cameraPlaced) PlaceCamera(race);
        if (!cameraPlaced) return;

        foreach (RacerProgress racer in race.racers)
        {
            if (racer == null) continue;

            if (!dots.ContainsKey(racer))
                dots[racer] = CreateDot(racer == race.player);

            MoveDot(dots[racer], racer.transform);
        }

        if (race.player != null && dots.ContainsKey(race.player))
            dots[race.player].SetAsLastSibling();
    }

    void PlaceCamera(RaceManager race)
    {
        if (race.waypoints == null || race.waypoints.Length < 2) return;

        Bounds bounds = new Bounds(race.waypoints[0].position, Vector3.zero);
        foreach (Transform waypoint in race.waypoints)
            bounds.Encapsulate(waypoint.position);

        float half = Mathf.Max(bounds.extents.x, bounds.extents.z) * margin;

        minimapCamera.orthographic = true;
        minimapCamera.orthographicSize = half;
        minimapCamera.transform.position = new Vector3(bounds.center.x, cameraHeight, bounds.center.z);
        minimapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);  
        minimapCamera.farClipPlane = cameraHeight + 200f;
        cameraPlaced = true;
    }

    RectTransform CreateDot(bool isPlayer)
    {
        GameObject go = new GameObject(isPlayer ? "PlayerDot" : "AIDot", typeof(RectTransform), typeof(Image));
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(mapRect, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = isPlayer ? playerDotSize : aiDotSize;

        Image image = go.GetComponent<Image>();
        image.sprite = dotSprite;
        image.color = isPlayer ? playerColor : aiColor;
        image.raycastTarget = false;
        return rect;
    }

    void MoveDot(RectTransform dot, Transform car)
    {
        Vector3 view = minimapCamera.WorldToViewportPoint(car.position);
        dot.anchoredPosition = new Vector2((view.x - 0.5f) * mapRect.rect.width,
                                           (view.y - 0.5f) * mapRect.rect.height);
        dot.localRotation = Quaternion.Euler(0f, 0f, -car.eulerAngles.y);
    }
}