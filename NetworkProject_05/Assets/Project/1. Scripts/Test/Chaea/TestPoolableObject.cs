using UnityEngine;

public class TestPoolableObject : MonoBehaviour, IPoolable
{
    private ObjectPool<TestPoolableObject> _pool;

    public void Activate()
    {
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public void SetObjectPool(ObjectPool<TestPoolableObject> pool)
    {
        _pool = pool;
    }

    public void ReturnToPool()
    {
        _pool.Return(this);
    }
}
