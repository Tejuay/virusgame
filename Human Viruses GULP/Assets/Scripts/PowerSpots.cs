using System.Collections.Generic;
using UnityEngine;

public class PowerSpots : MonoBehaviour
{
    [Header("Power Ups")]
    public GameObject speedPowerPrefab;
    public GameObject freezePowerPrefab;

    public List<GameObject> activePowers;
    public List<GameObject> selectedPower = new List<GameObject>(); 

    void Start()
    {
        if (GameManager.Instance.activePowerUps.Count <= 1)
        {
            float randomPower = Random.Range(1, 3);

            switch (randomPower)
            {
                case 1:
                    PopulateSpot(speedPowerPrefab);
                    break;
                case 2:
                    PopulateSpot(freezePowerPrefab);
                    break;
            }
        }

        else
        {
            for (int i = 0; i < GameManager.Instance.activePowerUps.Count; i++)
            {
                if (GameManager.Instance.activePowerUps[i].GetComponentInChildren<PowerSpots>().selectedPower[0].gameObject.tag == "Speed")
                {
                    PopulateSpot(freezePowerPrefab);
                    break;
                }

                else if (GameManager.Instance.activePowerUps[i].GetComponentInChildren<PowerSpots>().selectedPower[0].gameObject.tag == "Freeze")
                {
                    PopulateSpot(speedPowerPrefab);
                    break;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (activePowers.Count <= 0)
        {
            GameManager.Instance.activePowerUps.Remove(gameObject);
            GameManager.Instance.objectPool.ReturnObject(gameObject);
            RespawnPowerUp();
        }
    }


    private void PopulateSpot(GameObject prefab, bool enabled = true)
    {
        GameObject newPower = Instantiate(prefab, transform.position, transform.rotation, transform);
        newPower.SetActive(enabled);
        activePowers.Add(newPower);
        selectedPower.Add(newPower);
    }

    private void RespawnPowerUp()
    {
        foreach (GameObject power in selectedPower)
        {
            activePowers.Add(power);
            power.SetActive(enabled);
        }
    }
}
