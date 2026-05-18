using System;
using UnityEngine;
using UnityEngine.UI;

public class RaceHUD : MonoBehaviour
{
    public RaceManager raceManager;
    public LapTimer lapTimer;
    public CarController carController;
    public ResultPanel resultPanel;

    public Text lapText;
    public Text currentLapTimeText;
    public Text totalTimeText;
    public Text currentSectorText;
    public Text lastSectorText;
    public Text bestLapText;
    public Text warningText;
    public Text countdownText;

    public float warningDuration = 2.2f;

    private double warningUntil;
    private string activeWarning;
    private float nextOffTrackWarningTime;
    private Rigidbody carBody;

    private void Awake()
    {
        ResolveReferences();
        if (warningText) warningText.gameObject.SetActive(false);
        if (countdownText) countdownText.gameObject.SetActive(false);
        if (resultPanel) resultPanel.Hide();
    }

    private void OnEnable()
    {
        ResolveReferences();
        if (raceManager != null)
        {
            raceManager.WarningRaised += ShowWarning;
            raceManager.RaceFinished += OnRaceFinished;
        }
    }

    private void OnDisable()
    {
        if (raceManager != null)
        {
            raceManager.WarningRaised -= ShowWarning;
            raceManager.RaceFinished -= OnRaceFinished;
        }
    }

    private void Update()
    {
        ResolveReferences();
        UpdateHudText();
        UpdateWarningVisibility();
        PollOffTrackWarning();
    }

    public void ShowWarning(string message)
    {
        activeWarning = message;
        warningUntil = NowSeconds() + warningDuration;
        if (warningText)
        {
            warningText.text = message;
            warningText.gameObject.SetActive(true);
        }
    }

    public static string FormatMilliseconds(int ms)
    {
        if (ms <= 0) return "--:--.---";
        int minutes = ms / 60000;
        int seconds = (ms % 60000) / 1000;
        int millis = ms % 1000;
        return minutes + ":" + seconds.ToString("00") + "." + millis.ToString("000");
    }

    private void ResolveReferences()
    {
        if (!raceManager) raceManager = FindFirstObjectByType<RaceManager>();
        if (!lapTimer) lapTimer = FindFirstObjectByType<LapTimer>();
        if (!carController) carController = FindFirstObjectByType<CarController>();
        if (!carBody && carController) carBody = carController.GetComponent<Rigidbody>();
    }

    private void UpdateHudText()
    {
        int currentLap = raceManager ? raceManager.CurrentLap : 1;
        int totalLaps = raceManager ? raceManager.TotalLaps : 3;
        int lapMs = lapTimer ? lapTimer.CurrentLapTimeMs : 0;
        int totalMs = lapTimer ? lapTimer.TotalRaceTimeMs : 0;
        int sector = lapTimer ? lapTimer.currentSector : 1;
        int lastSectorMs = lapTimer ? lapTimer.lastSectorMs : 0;
        int bestLapMs = lapTimer ? lapTimer.bestLapMs : 0;

        if (lapText) lapText.text = "LAP " + currentLap + "/" + totalLaps;
        if (currentLapTimeText) currentLapTimeText.text = "LAP TIME " + FormatMilliseconds(lapMs);
        if (totalTimeText) totalTimeText.text = "TOTAL " + FormatMilliseconds(totalMs);
        if (currentSectorText) currentSectorText.text = "SECTOR " + sector;
        if (lastSectorText) lastSectorText.text = "LAST SECTOR " + FormatMilliseconds(lastSectorMs);
        if (bestLapText) bestLapText.text = "BEST LAP " + FormatMilliseconds(bestLapMs);
    }

    private void UpdateWarningVisibility()
    {
        if (!warningText) return;
        if (!string.IsNullOrEmpty(activeWarning) && NowSeconds() >= warningUntil)
        {
            activeWarning = null;
            warningText.text = string.Empty;
            warningText.gameObject.SetActive(false);
        }
    }

    private void PollOffTrackWarning()
    {
        if (!carController || !raceManager || !raceManager.IsRacing) return;
        if (carController.isOnTrack) return;
        if (!string.IsNullOrEmpty(activeWarning)) return;
        if (carBody && carBody.linearVelocity.magnitude < 1.5f) return;
        if (Time.time < nextOffTrackWarningTime) return;

        nextOffTrackWarningTime = Time.time + 1.5f;
        ShowWarning("Off track");
    }

    private static double NowSeconds()
    {
        return DateTime.UtcNow.Subtract(DateTime.UnixEpoch).TotalSeconds;
    }

    private void OnRaceFinished(RaceResultData result)
    {
        ShowWarning("Race complete");
        if (resultPanel) resultPanel.ShowResult(result, lapTimer ? lapTimer.bestLapMs : 0);
    }
}
