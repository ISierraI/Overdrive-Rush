using UnityEngine;

public static class RaceOptions
{
    public enum Difficulty { Easy, Normal, Hard }
    public enum TimeOfDay { Day, Sunset, Night }
    public enum Weather { Clear, Cloudy, Rain, Fog }

    public const int MinLaps = 1;
    public const int MaxLaps = 10;
    public const int MaxAi = 9;

    public static Difficulty difficulty
    {
        get { return (Difficulty)PlayerPrefs.GetInt("RaceDifficulty", (int)Difficulty.Normal); }
        set { PlayerPrefs.SetInt("RaceDifficulty", (int)value); PlayerPrefs.Save(); }
    }

    public static TimeOfDay timeOfDay
    {
        get { return (TimeOfDay)PlayerPrefs.GetInt("RaceTimeOfDay", (int)TimeOfDay.Day); }
        set { PlayerPrefs.SetInt("RaceTimeOfDay", (int)value); PlayerPrefs.Save(); }
    }

    public static Weather weather
    {
        get { return (Weather)PlayerPrefs.GetInt("RaceWeather", (int)Weather.Clear); }
        set { PlayerPrefs.SetInt("RaceWeather", (int)value); PlayerPrefs.Save(); }
    }

    public static int laps
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt("RaceLaps", 3), MinLaps, MaxLaps); }
        set { PlayerPrefs.SetInt("RaceLaps", Mathf.Clamp(value, MinLaps, MaxLaps)); PlayerPrefs.Save(); }
    }

    public static int aiCount
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt("RaceAiCount", 5), 0, MaxAi); }
        set
        {
            int clamped = Mathf.Clamp(value, 0, MaxAi);
            PlayerPrefs.SetInt("RaceAiCount", clamped);
            PlayerPrefs.SetInt("RaceStartPosition", Mathf.Min(PlayerPrefs.GetInt("RaceStartPosition", 1), clamped + 1));
            PlayerPrefs.Save();
        }
    }

    public static int startPosition
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt("RaceStartPosition", 1), 1, aiCount + 1); }
        set { PlayerPrefs.SetInt("RaceStartPosition", Mathf.Clamp(value, 1, aiCount + 1)); PlayerPrefs.Save(); }
    }

    public static Vector2 AiSpeedRange
    {
        get
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return new Vector2(0.72f, 0.85f);
                case Difficulty.Hard: return new Vector2(0.95f, 1.03f);
                default: return new Vector2(0.85f, 0.97f);
            }
        }
    }

    public static float CornerGripFactor
    {
        get
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return 0.85f;
                case Difficulty.Hard: return 1.2f;
                default: return 1f;
            }
        }
    }

    public static float RubberBandStrength
    {
        get
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return 0.5f;
                case Difficulty.Hard: return 1.5f;
                default: return 1f;
            }
        }
    }

    public static bool AiUseNitro
    {
        get { return difficulty != Difficulty.Easy; }
    }
}