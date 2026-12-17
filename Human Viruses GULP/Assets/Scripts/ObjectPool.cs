using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    private readonly Queue<GameObject> pool = new Queue<GameObject>();
    private GameObject objectPrefab;

    public bool autoExpand = true;

    public void InitializePool(GameObject prefab, int count)
    {
        objectPrefab = prefab;

        for (int i = 0; i < count; i++)
        {
            GameObject newObject = Instantiate(objectPrefab, transform);

            newObject.SetActive(false);
            pool.Enqueue(newObject);
        }
    }

    public GameObject GetObject(Vector3 position, Quaternion rotation, bool enabled = true)
    {
        GameObject newObject;
        if (pool.Count == 0)
        {
            Debug.LogWarning("Pool count exceeded.");
            if (!autoExpand) return null;

            Debug.LogWarning("Auto-Expanding pool count");
            newObject = Instantiate(objectPrefab);
            newObject.transform.SetParent(transform);
            newObject.SetActive(false);
            pool.Enqueue(newObject);
        }

        newObject = pool.Dequeue();
        newObject.transform.SetPositionAndRotation(position, rotation);
        newObject.SetActive(enabled);
        return newObject;
    }

    public void ReturnObject(GameObject objectToReturn)
    {
        objectToReturn.transform.position = transform.position;
        objectToReturn.SetActive(false);
        pool.Enqueue(objectToReturn);
    }
}