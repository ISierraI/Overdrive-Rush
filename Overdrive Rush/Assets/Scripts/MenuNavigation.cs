using UnityEngine;


public class MenuNavigation : MonoBehaviour
{
    public GameObject titlePanel;
    public GameObject carPanel;
    public GameObject mapPanel;

    public GameObject carPreviewRoot; 

    void Start()
    {
        ShowTitle();
    }

    public void ShowTitle()
    {
        Show(titlePanel);
    }

    public void ShowCarSelect()
    {
        Show(carPanel);
    }

    public void ShowMapSelect()
    {
        Show(mapPanel);
    }

    void Show(GameObject panelToShow)
    {
        if (titlePanel != null) titlePanel.SetActive(panelToShow == titlePanel);
        if (carPanel != null) carPanel.SetActive(panelToShow == carPanel);
        if (mapPanel != null) mapPanel.SetActive(panelToShow == mapPanel);
        if (carPreviewRoot != null) carPreviewRoot.SetActive(panelToShow == carPanel);
    }
}
