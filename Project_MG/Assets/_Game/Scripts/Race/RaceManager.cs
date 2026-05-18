using System;
using UnityEngine;

public enum RaceState
{
    Ready,
    Countdown,
    Racing,
    LapComplete,
    Finished
}

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance { get; private set; }

    public const int LAP_COUNT = 3;
    public const int FINISH_COOLDOWN_MS = 5000;

    public RaceState state = RaceState.Ready;
    public CheckpointManager checkpointManager;
    public LapTimer lapTimer;
    public CarColorSelector carColorSelector;
    public string clientVersion = "unity-mvp";
    public bool startImmediately = true;
    public bool disableCarOnFinish;
    public event Action<string> WarningRaised;
    public event Action<RaceResultData> RaceFinished;

    private int currentLap = 1;
    private float lastFinishTime = -999f;
    private string clientRaceId;
    private RaceResultData finalResult;
    private bool raceResultSent;

    public int CurrentLap => currentLap;
    public RaceResultData FinalResult => finalResult;
    public RaceState State => state;
    public int TotalLaps => LAP_COUNT;
    public bool IsRacing => state == RaceState.Racing;
    public bool CanDrive => state == RaceState.Racing || state == RaceState.LapComplete;

    private void Awake()
    {
        Instance = this;
        if (!lapTimer) lapTimer = GetComponentInChildren<LapTimer>();
        if (!checkpointManager) checkpointManager = GetComponentInChildren<CheckpointManager>();
    }

    private void Start()
    {
        if (startImmediately) StartRace();
    }

    public void StartRace()
    {
        clientRaceId = Guid.NewGuid().ToString();
        currentLap = 1;
        finalResult = null;
        raceResultSent = false;
        state = RaceState.Racing;
        lastFinishTime = -999f;

        if (lapTimer) lapTimer.ResetTimer();
        if (checkpointManager) checkpointManager.ResetForLap();

        Debug.Log("[Race] Start");
    }

    public void OnCheckpointPassed(int checkpointIndex)
    {
        if (state != RaceState.Racing) return;
        if (!checkpointManager) return;

        bool accepted = checkpointManager.TryPassCheckpoint(checkpointIndex);
        if (accepted)
        {
            Debug.Log($"[Race] Checkpoint {checkpointIndex} passed. Next {checkpointManager.NextExpectedCheckpointIndex}");
        }
        else
        {
            RaiseWarning($"Wrong checkpoint {checkpointIndex}. Expected {checkpointManager.NextExpectedCheckpointIndex}");
        }
    }

    public void PassCheckpoint(int checkpointIndex)
    {
        OnCheckpointPassed(checkpointIndex);
    }

    public void OnSectorPassed(int sectorIndex)
    {
        if (state != RaceState.Racing || !lapTimer) return;

        int sectorMs = lapTimer.MarkSector(sectorIndex);
        if (sectorMs > 0)
        {
            Debug.Log($"[Race] Sector {sectorIndex} completed: {sectorMs}ms");
        }
    }

    public void OnFinishLinePassed()
    {
        if (state == RaceState.Finished)
        {
            RaiseWarning("Race already finished");
            return;
        }

        if (state != RaceState.Racing)
        {
            RaiseWarning($"Finish ignored while state is {state}");
            return;
        }

        float elapsedSinceLastFinishMs = (Time.time - lastFinishTime) * 1000f;
        if (elapsedSinceLastFinishMs < FINISH_COOLDOWN_MS)
        {
            RaiseWarning("Finish trigger ignored due to cooldown");
            return;
        }

        if (!checkpointManager || !checkpointManager.HasCompletedAllCheckpoints)
        {
            RaiseWarning("Finish crossed before checkpoints complete");
            return;
        }

        lastFinishTime = Time.time;
        CompleteCurrentLap();
    }

    public void PassFinishLine()
    {
        OnFinishLinePassed();
    }

    private void CompleteCurrentLap()
    {
        if (!lapTimer) return;

        state = RaceState.LapComplete;
        LapData lap = lapTimer.CompleteLap(currentLap);
        Debug.Log($"[Race] Lap {currentLap} completed: {lap.lapTimeMs}ms ({lap.sector1Ms}/{lap.sector2Ms}/{lap.sector3Ms})");

        if (currentLap >= LAP_COUNT)
        {
            FinishRace();
            return;
        }

        currentLap++;
        lapTimer.StartNextLap();
        if (checkpointManager) checkpointManager.ResetForLap();
        state = RaceState.Racing;
    }

    private void FinishRace()
    {
        state = RaceState.Finished;
        int total = 0;
        LapData[] laps = new LapData[lapTimer.CompletedLaps.Count];

        for (int i = 0; i < lapTimer.CompletedLaps.Count; i++)
        {
            laps[i] = lapTimer.CompletedLaps[i];
            total += laps[i].lapTimeMs;
        }

        string color = "red";
        if (carColorSelector) color = carColorSelector.selectedColor;

        finalResult = new RaceResultData
        {
            clientRaceId = clientRaceId,
            carColor = color,
            totalTimeMs = Mathf.Max(1, total),
            laps = laps,
            clientVersion = clientVersion
        };

        Debug.Log("[Race] Finished");
        string resultJson = JsonUtility.ToJson(finalResult);
        Debug.Log("[RaceResult] " + resultJson);
        if (!raceResultSent)
        {
            raceResultSent = true;
            WebGLBridge.SendRaceResult(resultJson);
        }
        RaceFinished?.Invoke(finalResult);

        if (disableCarOnFinish && carColorSelector)
        {
            CarController controller = carColorSelector.GetComponent<CarController>();
            if (controller) controller.enabled = false;
        }
    }

    private void RaiseWarning(string message)
    {
        Debug.LogWarning("[Race] " + message);
        WarningRaised?.Invoke(message);
    }
}
