using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MinimapExporter : MonoBehaviour
{
    public Camera minimapCamera;
    public KeyCode saveKey = KeyCode.F9;
    public string folder = "Textures/Maps";

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(saveKey)) Save();
#endif
    }

    RenderTexture FindRenderTexture()
    {
        if (minimapCamera != null && minimapCamera.targetTexture != null)
            return minimapCamera.targetTexture;

        MinimapTracker tracker = FindFirstObjectByType<MinimapTracker>();
        if (tracker != null && tracker.minimapCamera != null && tracker.minimapCamera.targetTexture != null)
            return tracker.minimapCamera.targetTexture;

        return null;
    }

    void Save()
    {
        RenderTexture renderTexture = FindRenderTexture();
        if (renderTexture == null)
        {
            Debug.LogWarning("MinimapExporter: no Render Texture found. Check the Minimap Tracker (Map Rect and Minimap Camera must be filled).");
            return;
        }

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = renderTexture;

        Texture2D texture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
        texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        texture.Apply();
        RenderTexture.active = previous;

        string directory = Path.Combine(Application.dataPath, folder);
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, SceneManager.GetActiveScene().name + ".png");
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Destroy(texture);

        Debug.Log("Minimap saved: " + path);
    }
}