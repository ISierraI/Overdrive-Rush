using System;
using TMPro;
using UnityEngine;

public class RaceOptionsMenu : MonoBehaviour
{
    public TMP_Text difficultyText;
    public TMP_Text timeText;
    public TMP_Text weatherText;
    public TMP_Text lapsText;
    public TMP_Text aiCountText;
    public TMP_Text startPositionText;

    void Start()
    {
        Refresh();
    }

    public void NextDifficulty() { RaceOptions.difficulty = Cycle(RaceOptions.difficulty, 1); Refresh(); }
    public void PreviousDifficulty() { RaceOptions.difficulty = Cycle(RaceOptions.difficulty, -1); Refresh(); }
    public void NextTime() { RaceOptions.timeOfDay = Cycle(RaceOptions.timeOfDay, 1); Refresh(); }
    public void PreviousTime() { RaceOptions.timeOfDay = Cycle(RaceOptions.timeOfDay, -1); Refresh(); }
    public void NextWeather() { RaceOptions.weather = Cycle(RaceOptions.weather, 1); Refresh(); }
    public void PreviousWeather() { RaceOptions.weather = Cycle(RaceOptions.weather, -1); Refresh(); }

    public void NextLaps() { RaceOptions.laps = Wrap(RaceOptions.laps + 1, RaceOptions.MinLaps, RaceOptions.MaxLaps); Refresh(); }
    public void PreviousLaps() { RaceOptions.laps = Wrap(RaceOptions.laps - 1, RaceOptions.MinLaps, RaceOptions.MaxLaps); Refresh(); }
    public void NextAiCount() { RaceOptions.aiCount = Wrap(RaceOptions.aiCount + 1, 0, RaceOptions.MaxAi); Refresh(); }
    public void PreviousAiCount() { RaceOptions.aiCount = Wrap(RaceOptions.aiCount - 1, 0, RaceOptions.MaxAi); Refresh(); }
    public void NextStartPosition() { RaceOptions.startPosition = Wrap(RaceOptions.startPosition + 1, 1, RaceOptions.aiCount + 1); Refresh(); }
    public void PreviousStartPosition() { RaceOptions.startPosition = Wrap(RaceOptions.startPosition - 1, 1, RaceOptions.aiCount + 1); Refresh(); }

    static T Cycle<T>(T value, int step) where T : Enum
    {
        Array values = Enum.GetValues(typeof(T));
        int index = (Array.IndexOf(values, value) + step + values.Length) % values.Length;
        return (T)values.GetValue(index);
    }

    static int Wrap(int value, int min, int max)
    {
        if (value > max) return min;
        if (value < min) return max;
        return value;
    }

    void Refresh()
    {
        if (difficultyText != null) difficultyText.text = DifficultyName(RaceOptions.difficulty);
        if (timeText != null) timeText.text = TimeName(RaceOptions.timeOfDay);
        if (weatherText != null) weatherText.text = WeatherName(RaceOptions.weather);
        if (lapsText != null) lapsText.text = RaceOptions.laps.ToString();
        if (aiCountText != null) aiCountText.text = RaceOptions.aiCount.ToString();
        if (startPositionText != null) startPositionText.text = RaceOptions.startPosition.ToString();
    }

    static string DifficultyName(RaceOptions.Difficulty value)
    {
        switch (value)
        {
            case RaceOptions.Difficulty.Easy: return "Easy";
            case RaceOptions.Difficulty.Hard: return "Difficult";
            default: return "Normal";
        }
    }

    static string TimeName(RaceOptions.TimeOfDay value)
    {
        switch (value)
        {
            case RaceOptions.TimeOfDay.Sunset: return "Sunset";
            case RaceOptions.TimeOfDay.Night: return "Night";
            default: return "Day";
        }
    }

    static string WeatherName(RaceOptions.Weather value)
    {
        switch (value)
        {
            case RaceOptions.Weather.Cloudy: return "Cloudy";
            case RaceOptions.Weather.Rain: return "Rain";
            case RaceOptions.Weather.Fog: return "Fog";
            default: return "Clear";
        }
    }
}