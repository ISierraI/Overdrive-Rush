using TMPro;
using UnityEngine;

public class CarSelection : MonoBehaviour
{
    public string[] carNames;           
    public GameObject[] previewModels;  
    public TMP_Text carNameText;

    int index = 0;

    void Start()
    {
        index = GameSettings.selectedCar;
        Show();
    }

    public void Next()
    {
        index = (index + 1) % carNames.Length;
        Show();
    }

    public void Previous()
    {
        index = (index - 1 + carNames.Length) % carNames.Length;
        Show();
    }

    void Show()
    {
        GameSettings.selectedCar = index;
        if (carNameText != null) carNameText.text = carNames[index];
        for (int i = 0; i < previewModels.Length; i++)
            previewModels[i].SetActive(i == index);
    }
}
