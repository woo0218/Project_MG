using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SectorTrigger : MonoBehaviour
{
    public int sectorIndex = 1;
    private int lastLapTriggered = -1;

    private void Reset()
    {
        Collider triggerCollider = GetComponent<Collider>();
        triggerCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;
        if (!RaceManager.Instance) return;
        if (lastLapTriggered == RaceManager.Instance.CurrentLap) return;
        lastLapTriggered = RaceManager.Instance.CurrentLap;
        RaceManager.Instance.OnSectorPassed(sectorIndex);
    }

    private bool IsPlayer(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        return other.GetComponentInParent<CarController>() != null;
    }
}
