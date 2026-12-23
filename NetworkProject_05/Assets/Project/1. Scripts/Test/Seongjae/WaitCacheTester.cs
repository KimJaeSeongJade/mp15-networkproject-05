using System.Collections;
using UnityEngine;

public class WaitCacheTester : MonoBehaviour
{
    [Header("꺼낼 시간")][Range(0, 5)][SerializeField] private int _seconds;

    private void Start() => StartCoroutine(TestRoutine());

    private IEnumerator TestRoutine()
    {
        Debug.Log($"{name} : 코루틴 시작");
        yield return WaitCache.GetWaitForSeconds(_seconds);
        Debug.Log($"{name} : {_seconds} 경과");
    }
}
