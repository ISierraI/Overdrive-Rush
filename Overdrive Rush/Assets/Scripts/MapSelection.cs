using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapSelection : MonoBehaviour
{
    public string[] mapNames;
    public string[] sceneNames;
    public Sprite[] mapImages;    
    public TMP_Text mapNameText;
    public Image mapImage;          

    int index = 0;

    void Start()
    {
        if (mapNames == null || mapNames.Length == 0 || sceneNames == null || sceneNames.Length < mapNames.Length)
        {
            Debug.LogWarning("MapSelection: fill Map Names and Scene Names (same number of elements).");
            return;
        }
        index = Mathf.Clamp(GameSettings.selectedMap, 0, mapNames.Length - 1);
        Show();
    }

    public void Next()
    {
        if (mapNames.Length == 0) return;
        index = (index + 1) % mapNames.Length;
        Show();
    }

    public void Previous()
    {
        if (mapNames.Length == 0) return;
        index = (index - 1 + mapNames.Length) % mapNames.Length;
        Show();
    }

    void Show()
    {
        GameSettings.selectedMap = index;
        if (mapNameText != null) mapNameText.text = mapNames[index];

        if (mapImage != null)
        {
            bool hasImage = mapImages != null && index < mapImages.Length && mapImages[index] != null;
            mapImage.enabled = hasImage;
            if (hasImage) mapImage.sprite = mapImages[index];
        }
    }

    public void StartRace()
    {
        if (mapNames == null || mapNames.Length == 0) return;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(sceneNames[index]);
    }
}
