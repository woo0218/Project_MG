using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public int totalCheckpoints = 17;
    public int nextExpectedCheckpointIndex = 1;
    public int passedCheckpointsThisLap;
    public bool isLapValid = true;

    public int NextExpectedCheckpointIndex => nextExpectedCheckpointIndex;
    public bool HasCompletedAllCheckpoints => isLapValid && passedCheckpointsThisLap >= totalCheckpoints;

    public void ResetForLap()
    {
        nextExpectedCheckpointIndex = 1;
        passedCheckpointsThisLap = 0;
        isLapValid = true;
    }

    public bool TryPassCheckpoint(int checkpointIndex)
    {
        if (checkpointIndex == nextExpectedCheckpointIndex)
        {
            passedCheckpointsThisLap++;
            nextExpectedCheckpointIndex++;
            return true;
        }

        return false;
    }
}
