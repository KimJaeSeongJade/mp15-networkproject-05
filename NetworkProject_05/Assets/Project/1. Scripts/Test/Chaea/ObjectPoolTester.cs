using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectPoolTester : MonoBehaviour
{
    [SerializeField] private InputActionReference _press1Action;
    [SerializeField] private InputActionReference _press2Action;
    [SerializeField] private TestPoolableObject _poolablePrefab;
    private ObjectPool<TestPoolableObject> _objectPool;
    private Queue<TestPoolableObject> _pooledObjects = new();

    private void OnEnable()
    {
        ActivateInputActions();
        BindInputActions();
    }

    private void Start()
    {
        _objectPool = new ObjectPool<TestPoolableObject>(_poolablePrefab, transform);
    }

    private void OnDisable()
    {
        DeactivateInputActions();
        UnbindInputActions();
    }
    
    private void Take(InputAction.CallbackContext context)
    {
        TestPoolableObject poolableObject = _objectPool.Take();
        poolableObject.SetObjectPool(_objectPool);
        _pooledObjects.Enqueue(poolableObject);
    }

    private void Return(InputAction.CallbackContext context)
    {
        if (_pooledObjects.Count == 0) return;
        TestPoolableObject poolableObject = _pooledObjects.Dequeue();
        poolableObject.ReturnToPool();
    }

    private void ActivateInputActions()
    {
        _press1Action.action.Enable();
        _press2Action.action.Enable();
    }

    private void DeactivateInputActions()
    {
        _press1Action.action.Disable();
        _press2Action.action.Disable();
    }

    private void BindInputActions()
    {
        _press1Action.action.performed += Take;
        _press2Action.action.performed += Return;
    }

    private void UnbindInputActions()
    {
        _press1Action.action.performed -= Take;
        _press2Action.action.performed -= Return;
    }
}
