using System;
using UnityEngine;

public class TestManager : SingletonBehaviour<TestManager>
{
    private void Awake()
    {
        SetSingleton();
    }
}
