using UnityEngine;

public class LayerMaskExtensionsTester : MonoBehaviour
{
    [SerializeField] private LayerMask _targetLayer;

    private void OnTriggerEnter(Collider other)
    {
        if (_targetLayer.Contains(other))
        {
            Debug.Log($"{name} : `component` 검사 성공");
        }

        if (_targetLayer.Contains(other.gameObject))
        {
            Debug.Log($"{name} : `gameObject` 검사 성공");
        }

        if (_targetLayer.Contains(other.gameObject.layer))
        {
            Debug.Log($"{name} : `layer` 검사 성공");
        }
    }
}
