using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RaceUI : MonoBehaviour
{
    public TMP_Text speedText;
    public TMP_Text lapText;
    public TMP_Text positionText;
    public TMP_Text timerText;
    public TMP_Text countdownText;
    public Slider nitroBar;

    public GameObject resultsPanel;
    public TMP_Text resultsText;

    CarController playerCar;
    NitroSystem playerNitro;

    void Start()
    {
        if (resultsPanel != null) resultsPanel.SetActive(false);
    }

    void Update()
    {
        RaceManager race = RaceManager.Instance;
        if (race == null || race.player == null) return;

        if (playerCar == null)
        {
            playerCar = race.player.GetComponent<CarController>();
            playerNitro = race.player.GetComponent<NitroSystem>();
        }

        if (!race.RaceStarted)
        {
            countdownText.text = Mathf.CeilToInt(race.CountdownRemaining).ToString();
        }
        else if (race.RaceTime < 1f)
        {
            countdownText.text = "GO!";
        }
        else
        {
            countdownText.text = "";
        }

        speedText.text = Mathf.RoundToInt(playerCar.SpeedKmh) + " km/h";
        int lapToShow = Mathf.Min(race.player.lap + 1, race.totalLaps);
        lapText.text = "Lap " + lapToShow + "/" + race.totalLaps;
        positionText.text = "Position " + race.GetPosition(race.player) + "/" + race.racers.Count;
        timerText.text = FormatTime(race.RaceTime);
        if (nitroBar != null && playerNitro != null) nitroBar.value = playerNitro.Normalized;

        if (race.player.finished && resultsPanel != null && !resultsPanel.activeSelf)
        {
            resultsPanel.SetActive(true);
            resultsText.text =
                "Race finished!\n" +
                "Position: " + race.player.finalPosition + "/" + race.racers.Count + "\n" +
                "Total time: " + FormatTime(race.player.finishTime) + "\n" +
                "Best lap: " + FormatTime(race.player.bestLapTime);
        }
    }

    string FormatTime(float t)
    {
        if (t >= float.MaxValue) return "--:--.---";
        int minutes = (int)(t / 60f);
        int seconds = (int)(t % 60f);
        int millis = (int)((t * 1000f) % 1000f);
        return string.Format("{0:00}:{1:00}.{2:000}", minutes, seconds, millis);
    }
}
