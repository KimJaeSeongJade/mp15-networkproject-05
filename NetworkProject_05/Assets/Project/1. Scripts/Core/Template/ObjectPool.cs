using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component, IPoolable
{
    private T _prefab;
    private Transform _parent;
    private Transform _poolParent;
    private Queue<T> _queue = new();
    private int _poolCount;
    private int _initialPoolSize;
    private bool _hasPoolParent;

    public ObjectPool(T prefab, Transform parent, bool hasPoolParent = true, int initialPoolSize = 1)
    {
        _prefab = prefab;
        _parent = parent;
        _hasPoolParent = hasPoolParent;
        _initialPoolSize = initialPoolSize;
        CreatePool();
    }

    /// <summary>
    /// 오브젝트를 풀에서 꺼냄
    /// </summary>
    /// <returns> 오브젝트 </returns>
    public T Take()
    {
        if (_queue.Count > 0)
        {
            T obj = _queue.Dequeue();
            obj.Activate();
            return obj;
        }
        else
        {
            T newObj = Object.Instantiate(_prefab, _poolParent);
            _poolCount = _poolCount + 1;
            newObj.gameObject.name = $"{newObj.gameObject.name} {_poolCount}";
            newObj.Activate();
            return newObj;
        }
    }

    /// <summary>
    /// 오브젝트를 풀에 반환
    /// </summary>
    /// <param name="obj"> 반환할 오브젝트 </param>
    public void Return(T obj)
    {
        _queue.Enqueue(obj);

        obj.transform.SetParent(_poolParent);
        obj.Deactivate();
    }

    private void CreatePool()
    {
        if (_hasPoolParent)
        {
            GameObject poolParentGameObject = new GameObject
            {
                name = $"{_prefab.name} Pool"
            };

            _poolParent = poolParentGameObject.transform;
            _poolParent.SetParent(_parent);
        }

        for (int i = 0; i < _initialPoolSize; i++)
        {
            T newObj = Object.Instantiate(_prefab, _poolParent);
            newObj.Deactivate();
            newObj.name = $"{newObj.name} {i + 1}";
            _queue.Enqueue(newObj);
        }
        _poolCount = _initialPoolSize;
    }
}
