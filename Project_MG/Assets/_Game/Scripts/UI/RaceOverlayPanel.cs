using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class RaceOverlayPanel : MonoBehaviour
{
    public Text leaderboardText;
    public Text currentRecordText;
    public RaceManager raceManager;
    public LapTimer lapTimer;

    private readonly string[] names = { "HAMSTER", "TUB_GOD", "HORSEMAN", "SOFA_99", "YOU" };
    private readonly int[] times = { 184320, 188940, 193120, 198600, 0 };
    private float startedAt;

    private void Awake()
    {
        startedAt = Time.time;
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (!raceManager) raceManager = FindFirstObjectByType<RaceManager>();
        if (!lapTimer) lapTimer = FindFirstObjectByType<LapTimer>();

        if (leaderboardText)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("LEADERBOARD");
            for (int i = 0; i < Mathf.Min(5, names.Length); i++)
            {
                string time = times[i] > 0 ? FormatMs(times[i]) : "--:--.---";
                builder.AppendLine((i + 1).ToString() + ". " + names[i] + "  " + time);
            }
            leaderboardText.text = builder.ToString();
        }

        if (currentRecordText)
        {
            int currentMs = lapTimer ? lapTimer.CurrentLapTimeMs : Mathf.Max(0, Mathf.RoundToInt((Time.time - startedAt) * 1000f));
            int currentLap = raceManager ? raceManager.CurrentLap : 1;
            string lap1 = GetLapText(1, currentLap, currentMs);
            string lap2 = GetLapText(2, currentLap, currentMs);
            string lap3 = GetLapText(3, currentLap, currentMs);
            string best = lapTimer && lapTimer.bestLapMs > 0 ? FormatMs(lapTimer.bestLapMs) : "--:--.---";
            currentRecordText.text = "CURRENT RUN\n" + lap1 + "\n" + lap2 + "\n" + lap3 + "\nBest   " + best;
        }
    }

    private string GetLapText(int lapNumber, int currentLap, int currentMs)
    {
        if (lapTimer != null)
        {
            foreach (LapData lap in lapTimer.CompletedLaps)
            {
                if (lap.lap == lapNumber) return "Lap " + lapNumber + "  " + FormatMs(lap.lapTimeMs);
            }
        }

        if (lapNumber == currentLap) return "Lap " + lapNumber + "  " + FormatMs(currentMs);
        return "Lap " + lapNumber + "  --:--.---";
    }

    private string FormatMs(int ms)
    {
        int minutes = ms / 60000;
        int seconds = (ms % 60000) / 1000;
        int millis = ms % 1000;
        return minutes + ":" + seconds.ToString("00") + "." + millis.ToString("000");
    }
}
