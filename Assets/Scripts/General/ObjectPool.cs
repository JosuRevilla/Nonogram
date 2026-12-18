
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    private Dictionary<GameObject, Stack<Transform>> pools = new Dictionary<GameObject, Stack<Transform>>();
    private Dictionary<Transform, GameObject> prefabByInstance = new Dictionary<Transform, GameObject>();
    private HashSet<Transform> pooledObjects = new HashSet<Transform>();

    public static ObjectPool Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public Transform GetObject(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogError("El prefab recibido es null.");
            return null;
        }

        if (!pools.TryGetValue(prefab, out Stack<Transform> pool))
        {
            pool = new Stack<Transform>();
            pools.Add(prefab, pool);
        }

        Transform obj = null;

        while (pool.Count > 0 && obj == null)
        {
            obj = pool.Pop();

            if (obj != null)
                pooledObjects.Remove(obj);
        }

        if (obj == null)
        {
            GameObject instance = Instantiate(prefab);
            obj = instance.transform;

            prefabByInstance.Add(obj, prefab);
        }

        obj.gameObject.SetActive(true);

        return obj;
    }


    public void ReturnObject(Transform obj)
    {
        if (obj == null)
            return;

        if (!prefabByInstance.TryGetValue(obj, out GameObject prefab))
        {
            Debug.LogWarning("Este objeto no pertenece a este ObjectPool.");
            return;
        }

        if (pooledObjects.Contains(obj))
            return;

        if (!pools.TryGetValue(prefab, out Stack<Transform> pool))
        {
            pool = new Stack<Transform>();
            pools.Add(prefab, pool);
        }

        obj.gameObject.SetActive(false);

        obj.SetParent(transform);

        pools[prefab].Push(obj);
        pooledObjects.Add(obj);
    }
}
