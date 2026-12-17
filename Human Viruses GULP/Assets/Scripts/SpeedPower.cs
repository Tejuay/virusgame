using UnityEngine;

public class SpeedPower : MonoBehaviour
{
    public PowerSpots parentPowerSpot;

    void Start()
    {
        parentPowerSpot = GetComponentInParent<PowerSpots>();
    }
}
