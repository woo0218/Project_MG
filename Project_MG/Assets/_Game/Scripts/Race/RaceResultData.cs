using System;

[Serializable]
public class LapData
{
    public int lap;
    public int lapTimeMs;
    public int sector1Ms;
    public int sector2Ms;
    public int sector3Ms;
}

[Serializable]
public class RaceResultData
{
    public string clientRaceId;
    public string carColor;
    public int totalTimeMs;
    public LapData[] laps;
    public string clientVersion;
}
