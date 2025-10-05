using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Simple generic object pool for GameObjects.
/// Usage:
/// - Create an empty GameObject in the scene and attach this script.
/// - Configure the prefab and initial size, call Spawn(position, rotation).
/// - Returned objects should call pool.ReturnToPool(gameObject) when disabled/expired.
/// </summary>
public class ObjectPool : MonoBehaviour
{
    public GameObject prefab;
    public int initialSize = 20;
    private Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        if (prefab == null)
        {
            Debug.LogWarning("ObjectPool: prefab is not assigned on " + gameObject.name);
            return;
        }
        for (int i = 0; i < initialSize; i++)
        {
            var go = Instantiate(prefab);
            go.SetActive(false);
            pool.Enqueue(go);
        }
    }

    public GameObject Spawn(Vector3 position, Quaternion rotation)
    {
        GameObject obj;
        if (pool.Count > 0)
        {
            obj = pool.Dequeue();
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
        }
        else
        {
            obj = Instantiate(prefab, position, rotation);
        }

        // If pooled object has IPoolable, call OnSpawned
        var poolable = obj.GetComponent<IPoolable>();
        if (poolable != null) poolable.OnSpawned();

        return obj;
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}

public interface IPoolable
{
    void OnSpawned();
}