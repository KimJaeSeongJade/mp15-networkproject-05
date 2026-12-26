using System.Collections.Generic;
using UnityEngine;

public class PlayerDetection : MonoBehaviour
{
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private SphereCollider _collider;
    private float _radius => _fieldOfView.ViewOuterRadius;
    private LayerMask _playerLayerMask => _fieldOfView.PlayerLayerMask;
    private List<Transform> _detectedTargets = new();

    public List<Transform> DetectedTargets => _detectedTargets;

    private void Start() => SetRadius();

    private void OnTriggerEnter(Collider other)
    {
        LayerMask colliderLayerMask = 1 << other.gameObject.layer;
        if ((colliderLayerMask & _playerLayerMask) != 0) _detectedTargets.Add(other.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        LayerMask colliderLayerMask = 1 << other.gameObject.layer;
        if ((colliderLayerMask & _playerLayerMask) != 0 && _detectedTargets.Contains(other.transform)) _detectedTargets.Remove(other.transform);
    }

    public void RemoveTarget(Transform target)
    {
        if (_detectedTargets.Contains(target))
        {
            _detectedTargets.Remove(target);
        }
    }

    private void SetRadius()
    {
        _collider.radius = _radius;
    }
}
