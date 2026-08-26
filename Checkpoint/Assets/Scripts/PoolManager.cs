using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public GameObject groundPrefab;
    public List<GameObject> pooledObjects;
    public int amount;
    void Awake()
    {
        StartPool();
    }
    void StartPool()
    {
        for (int i = 0; i < amount; i++)
        {
            var obj = Instantiate(groundPrefab, transform);
            obj.SetActive(false);
            pooledObjects.Add(obj);
        }
    }
    public GameObject PooledGameObject()
    {
        for (int i = 0; i < amount; i++)
        {
            if (!pooledObjects[i].activeInHierarchy)
                return pooledObjects[i];
        }
        return null;
    }
}
