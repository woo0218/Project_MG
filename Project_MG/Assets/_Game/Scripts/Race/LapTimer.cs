using System.Collections.Generic;
using UnityEngine;

public class LapTimer : MonoBehaviour
{
    public float raceStartTime { get; private set; }
    public float lapStartTime { get; private set; }
    public int bestLapMs { get; private set; }
    public int currentSector { get; private set; } = 1;
    public int lastSectorMs { get; private set; }

    private readonly List<LapData> completedLaps = new List<LapData>();
    private int sector1Ms;
    private int sector2Ms;

    public IReadOnlyList<LapData> CompletedLaps => completedLaps;
    public int CurrentLapTimeMs => Mathf.Max(1, Mathf.RoundToInt((Time.time - lapStartTime) * 1000f));
    public int TotalRaceTimeMs => Mathf.Max(1, Mathf.RoundToInt((Time.time - raceStartTime) * 1000f));
    public int CurrentSectorTimeMs
    {
        get
        {
            int elapsed = CurrentLapTimeMs;
            if (sector1Ms <= 0) return elapsed;
            if (sector2Ms <= 0) return Mathf.Max(1, elapsed - sector1Ms);
            return Mathf.Max(1, elapsed - sector1Ms - sector2Ms);
        }
    }

    public void ResetTimer()
    {
        completedLaps.Clear();
        bestLapMs = 0;
        raceStartTime = Time.time;
        lapStartTime = Time.time;
        sector1Ms = 0;
        sector2Ms = 0;
        currentSector = 1;
        lastSectorMs = 0;
    }

    public void StartNextLap()
    {
        lapStartTime = Time.time;
        sector1Ms = 0;
        sector2Ms = 0;
        currentSector = 1;
        lastSectorMs = 0;
    }

    public int MarkSector(int sectorIndex)
    {
        int elapsed = CurrentLapTimeMs;
        if (sectorIndex == 1)
        {
            sector1Ms = Mathf.Max(1, elapsed);
            lastSectorMs = sector1Ms;
            currentSector = 2;
            return sector1Ms;
        }

        if (sectorIndex == 2)
        {
            if (sector1Ms <= 0) sector1Ms = Mathf.Max(1, elapsed);
            sector2Ms = Mathf.Max(1, elapsed - sector1Ms);
            lastSectorMs = sector2Ms;
            currentSector = 3;
            return sector2Ms;
        }

        return 0;
    }

    public LapData CompleteLap(int lapNumber)
    {
        int lapTimeMs = CurrentLapTimeMs;
        if (sector1Ms <= 0) sector1Ms = Mathf.Max(1, lapTimeMs / 3);
        if (sector2Ms <= 0) sector2Ms = Mathf.Max(1, lapTimeMs / 3);
        if (sector1Ms + sector2Ms >= lapTimeMs) lapTimeMs = sector1Ms + sector2Ms + 1;
        int sector3Ms = Mathf.Max(1, lapTimeMs - sector1Ms - sector2Ms);
        lastSectorMs = sector3Ms;

        LapData lap = new LapData
        {
            lap = lapNumber,
            lapTimeMs = lapTimeMs,
            sector1Ms = sector1Ms,
            sector2Ms = sector2Ms,
            sector3Ms = sector3Ms
        };

        completedLaps.Add(lap);
        if (bestLapMs == 0 || lapTimeMs < bestLapMs) bestLapMs = lapTimeMs;
        return lap;
    }
}
