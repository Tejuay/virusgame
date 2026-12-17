using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    public MachineTimer[] objectiveTimerSpeed;

    [Header("Object Pool")]
    public ObjectPool objectPool;
    public GameObject powerSpotPrefab;
    public List<GameObject> activePowerUps;
    public List<GameObject> powerSpotList;

    [Header("Power Spots")]
    public float powerSpotSpawnTimer;
    private Vector3 spawnPoint1 = new Vector3(-2.03f, -12.87f, 0f);
    private Vector3 spawnPoint2 = new Vector3(-18.19f, -31.94f, 0f);
    private Vector3 spawnPoint3 = new Vector3(-28.08f, -0.23f, 0f);

    [Header("Power-Ups")]
    private NavMeshAgent[] lilWeirdos;
    private bool speedUpActive, freezeActive;
    public float speedDuration;
    public float freezeDuration;
    public float speedUpTimer;
    public float freezeTimer;
    public List<float> originalObjectiveSpeeds;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        lilWeirdos = FindObjectsByType<NavMeshAgent>(FindObjectsSortMode.None);
    }

    void Start()
    {
        objectiveTimerSpeed = FindObjectsByType<MachineTimer>(FindObjectsSortMode.None);
        StartCoroutine(RandomNegativeEvent());
        StartCoroutine(RandomNegativeEvent2());

        objectPool.InitializePool(powerSpotPrefab, 4);

        powerSpotSpawnTimer = Random.Range(5f, 11f);

        for (int i = 0; i < objectiveTimerSpeed.Count(); i++)
        {
            originalObjectiveSpeeds.Add(objectiveTimerSpeed[i].speed);
        }
    }

    void Update()
    {
        powerSpotSpawnTimer -= Time.deltaTime;
        speedUpTimer -= Time.deltaTime;
        freezeTimer -= Time.deltaTime;

        if (speedUpTimer < 0)
        {
            SpeedOff();
        }

        if (freezeTimer < 0)
        {
            FreezeOff();
        }

        if (powerSpotSpawnTimer < 0)
        {
            PowerSpotSpawner();
        }
    }

    private void PowerSpotSpawner()
    {
        if (activePowerUps.Count <= 4)
        {
            powerSpotSpawnTimer = Random.Range(10, 20);

            for (int i = 0; i < 1; i++)
            {
                int randomSpawn = Random.Range(1, 4);

                switch (randomSpawn)
                {
                    case 1:
                        activePowerUps.Add(objectPool.GetObject(spawnPoint1, Quaternion.Euler(0, 0, 0)));
                        break;
                    
                    case 2:
                        activePowerUps.Add(objectPool.GetObject(spawnPoint2, Quaternion.Euler(0, 0, 0)));
                        break;
                    
                    case 3:
                        activePowerUps.Add(objectPool.GetObject(spawnPoint3, Quaternion.Euler(0, 0, 0)));
                        break;
                }
            }
        }

        else
        {
            powerSpotSpawnTimer = Random.Range(5, 10);
            return;
        }
    }

    public void SpeedOn()
    {
        speedUpActive = true;
        speedUpTimer = speedDuration;

        foreach(NavMeshAgent weirdo in lilWeirdos)
        {
            weirdo.speed = 20f;
            weirdo.angularSpeed = 240f;
            weirdo.acceleration = 20f;
            weirdo.GetComponent<MoveToMouse>().speedBoosted = true;
            weirdo.GetComponent<MoveToMouse>().weirdoAnimator.SetBool("IsWalking", false);
        }
    }

    public void SpeedOff()
    {
        if (speedUpActive)
        {
            speedUpActive = false;

            foreach (NavMeshAgent weirdo in lilWeirdos)
            {
                weirdo.speed = 10f;
                weirdo.angularSpeed = 120f;
                weirdo.acceleration = 10f;
                weirdo.GetComponent<MoveToMouse>().speedBoosted = false;
                weirdo.GetComponent<MoveToMouse>().weirdoAnimator.SetBool("IsRunning", false);
            }
        }
    }

    public void FreezeOn()
    {
        freezeActive = true;
        freezeTimer = freezeDuration;

        foreach (MachineTimer objective in objectiveTimerSpeed)
        {
            objective.speed = 0f;
            objective.gameObject.GetComponent<SpriteRenderer>().color = Color.lightBlue;
        }

        StopCoroutine(RandomNegativeEvent());
        StopCoroutine(RandomNegativeEvent2());
    }

    public void FreezeOff()
    {
        if (freezeActive)
        {
            freezeActive = false;

            for (int i = 0; i < objectiveTimerSpeed.Count(); i++)
            {
                objectiveTimerSpeed[i].speed = originalObjectiveSpeeds[i];
                objectiveTimerSpeed[i].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            }

            StartCoroutine(RandomNegativeEvent());
            StartCoroutine(RandomNegativeEvent2());
        }
    }

    IEnumerator RandomNegativeEvent()
    {
        while(true)
        {
            yield return new WaitForSeconds(10f);

            //Selecting faster drain vs. instant damage event
            int randomEvent = 0;
            randomEvent = UnityEngine.Random.Range(1, 3);

            switch (randomEvent)
            {
                // faster drain event
                case 1:
                    int randomObjective = 0;
                    randomObjective = UnityEngine.Random.Range(1, 6);
                
                    switch (randomObjective)
                    {
                        case 1:
                            objectiveTimerSpeed[0].speed = objectiveTimerSpeed[0].speed * 2;
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(12.5f);
                            objectiveTimerSpeed[0].speed = objectiveTimerSpeed[0].speed / 2;
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 2:
                            objectiveTimerSpeed[1].speed = objectiveTimerSpeed[1].speed * 2;
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(12.5f);
                            objectiveTimerSpeed[1].speed = objectiveTimerSpeed[1].speed / 2;
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 3:
                            objectiveTimerSpeed[2].speed = objectiveTimerSpeed[2].speed * 2;
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(12.5f);
                            objectiveTimerSpeed[2].speed = objectiveTimerSpeed[2].speed / 2;
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 4:
                            objectiveTimerSpeed[3].speed = objectiveTimerSpeed[3].speed * 2;
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(12.5f);
                            objectiveTimerSpeed[3].speed = objectiveTimerSpeed[3].speed / 2;
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 5:
                            objectiveTimerSpeed[4].speed = objectiveTimerSpeed[4].speed * 2;
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(12.5f);
                            objectiveTimerSpeed[4].speed = objectiveTimerSpeed[4].speed / 2;
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                    }
                    break;

                // instant damage event
                case 2:
                    randomObjective = UnityEngine.Random.Range(1, 6);
                
                    switch (randomObjective)
                    {
                        case 1:
                            objectiveTimerSpeed[0].currentTimer = objectiveTimerSpeed[0].currentTimer - 20f;
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(15f);
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 2:
                            objectiveTimerSpeed[1].currentTimer = objectiveTimerSpeed[1].currentTimer - 20f;
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(15f);
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 3:
                            objectiveTimerSpeed[2].currentTimer = objectiveTimerSpeed[2].currentTimer - 20f;
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(15f);
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 4:
                            objectiveTimerSpeed[3].currentTimer = objectiveTimerSpeed[3].currentTimer - 20f;
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(15f);
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 5:
                            objectiveTimerSpeed[4].currentTimer = objectiveTimerSpeed[4].currentTimer - 20f;
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(15f);
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                    }
                    break;
            }
        }
    }


    IEnumerator RandomNegativeEvent2()
    {
        while(true)
        {
            yield return new WaitForSeconds(6.5f);

            //Selecting faster drain vs. instant damage event
            int randomEvent = 0;
            randomEvent = UnityEngine.Random.Range(1, 3);

            switch (randomEvent)
            {
                // faster drain event
                case 1:
                    int randomObjective = 0;
                    randomObjective = UnityEngine.Random.Range(1, 6);
                
                    switch (randomObjective)
                    {
                        case 1:
                            objectiveTimerSpeed[0].speed = objectiveTimerSpeed[0].speed * 1.5f;
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(7f);
                            objectiveTimerSpeed[0].speed = objectiveTimerSpeed[0].speed / 1.5f;
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 2:
                            objectiveTimerSpeed[1].speed = objectiveTimerSpeed[1].speed * 1.5f;
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(7f);
                            objectiveTimerSpeed[1].speed = objectiveTimerSpeed[1].speed / 1.5f;
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 3:
                            objectiveTimerSpeed[2].speed = objectiveTimerSpeed[2].speed * 1.5f;
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(7f);
                            objectiveTimerSpeed[2].speed = objectiveTimerSpeed[2].speed / 1.5f;
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 4:
                            objectiveTimerSpeed[3].speed = objectiveTimerSpeed[3].speed * 1.5f;
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(7f);
                            objectiveTimerSpeed[3].speed = objectiveTimerSpeed[3].speed / 1.5f;
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 5:
                            objectiveTimerSpeed[4].speed = objectiveTimerSpeed[4].speed * 1.5f;
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(7f);
                            objectiveTimerSpeed[4].speed = objectiveTimerSpeed[4].speed / 1.5f;
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                    }
                    break;

                // instant damage event
                case 2:
                    randomObjective = UnityEngine.Random.Range(1, 6);
                
                    switch (randomObjective)
                    {
                        case 1:
                            objectiveTimerSpeed[0].currentTimer = objectiveTimerSpeed[0].currentTimer - 10f;
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(4f);
                            objectiveTimerSpeed[0].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 2:
                            objectiveTimerSpeed[1].currentTimer = objectiveTimerSpeed[1].currentTimer - 10f;
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(4f);
                            objectiveTimerSpeed[1].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 3:
                            objectiveTimerSpeed[2].currentTimer = objectiveTimerSpeed[2].currentTimer - 10f;
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(4f);
                            objectiveTimerSpeed[2].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                        
                        case 4:
                            objectiveTimerSpeed[3].currentTimer = objectiveTimerSpeed[3].currentTimer - 10f;
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(4f);
                            objectiveTimerSpeed[3].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;

                        case 5:
                            objectiveTimerSpeed[4].currentTimer = objectiveTimerSpeed[4].currentTimer - 10f;
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.red;
                            yield return new WaitForSeconds(4f);
                            objectiveTimerSpeed[4].gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            break;
                    }
                    break;
            }
        }
    }
}
