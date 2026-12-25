using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private LayerMask _playerLayerMask;
    [SerializeField] private float _errorThreshold;
    [SerializeField] private float _attackCooldown;
    private GameObject _targetPlayer;
    private float _lastAttackTime;
    private bool _canAttack => Time.time - _lastAttackTime >= _attackCooldown;

    public override void OnNetworkSpawn() => BindInputActions();
    public override void OnNetworkDespawn() => UnbindInputActions();

    private void Update() => Debug.DrawRay(_muzzlePoint.position, _fieldOfView.transform.forward * _fieldOfView.ViewOuterRadius, Color.red);

    [Rpc(SendTo.Server)]
    private void AttackRpc(Vector3 attackPosition, Vector3 attackDirection)
    {
        if (!_canAttack) return;
        Vector3 serverPosition = transform.position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);

        Ray ray;
        if (Vector3.Distance(attackPosition, serverPosition) > _errorThreshold)
        {
            Debug.LogWarning("PlayerAttack : Host and Client position mismatch");
            ray = new Ray(serverPosition, _fieldOfView.transform.forward);
        }
        else
        {
            ray = new Ray(attackPosition, attackDirection);
        }

        _lastAttackTime = Time.time;
        RaycastHit hit;

        if (!Physics.Raycast(ray, out hit, _fieldOfView.ViewOuterRadius, _playerLayerMask)) return;

        GameObject player = hit.collider.gameObject;
        float distance = hit.distance;

        if (Physics.Raycast(ray, out hit, distance, _fieldOfView.ObstacleLayerMask)) return;
        _targetPlayer = player;

        AttackTargetPlayer();
    }

    private void AttackTargetPlayer()
    {
        _targetPlayer.GetComponent<PlayerStats>().TakeDamage(_playerStats.Attack.Value);
    }

    private void HandleAttackAction(InputAction.CallbackContext context)
    {
        if (_canAttack)
        {
            Vector3 position = transform.position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);
            AttackRpc(position, _fieldOfView.transform.forward);
            _lastAttackTime = Time.time;
        }
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed += HandleAttackAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed -= HandleAttackAction;
    }
}
