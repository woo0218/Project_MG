using UnityEngine;

public class RaceCheckpoint : MonoBehaviour
{
    public int checkpointIndex;
    public bool isFinishLine;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponentInParent<SimpleRacingCar>()) return;
        if (RaceManager.Instance == null) return;

        if (isFinishLine)
        {
            RaceManager.Instance.PassFinishLine();
        }
        else
        {
            RaceManager.Instance.PassCheckpoint(checkpointIndex);
        }
    }
}
