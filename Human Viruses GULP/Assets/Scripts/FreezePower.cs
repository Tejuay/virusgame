using UnityEngine;

public class FreezePower : MonoBehaviour
{
    public PowerSpots parentPowerSpot;

    void Start()
    {
        parentPowerSpot = GetComponentInParent<PowerSpots>();
    }
}
