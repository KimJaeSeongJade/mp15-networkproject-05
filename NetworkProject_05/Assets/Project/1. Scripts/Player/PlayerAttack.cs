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
    [SerializeField] private float _attackCooldownThreshold;
    private GameObject _targetPlayer;
    private float _lastAttackTime;
    private bool _isAttacking;
    private bool _canAttack => Time.time - _lastAttackTime >= _attackCooldown;
    private bool _canAttackInServer => Time.time - _lastAttackTime >= _attackCooldown - _attackCooldownThreshold;

    public override void OnNetworkSpawn() => BindInputActions();
    public override void OnNetworkDespawn() => UnbindInputActions();

    private void Update()
    {
        DrawRay();
        TryAttack();
    }

    private void DrawRay()
    {
        Debug.DrawRay(_muzzlePoint.position, _fieldOfView.transform.forward * _fieldOfView.ViewOuterRadius, Color.red);
    }

    private void TryAttack()
    {
        if (!IsOwner || !_isAttacking || !_canAttack) return;
        Vector3 position = transform.position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);
        _lastAttackTime = Time.time;
        AttackRpc(position, _fieldOfView.transform.forward);
    }

    [Rpc(SendTo.Server)]
    private void AttackRpc(Vector3 attackPosition, Vector3 attackDirection)
    {
        if (!_canAttackInServer) return;

        _lastAttackTime = Time.time;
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

    private void HandleAttackActionPerformed(InputAction.CallbackContext context)
    {
        _isAttacking = true;
    }

    private void HandleAttackActionCanceled(InputAction.CallbackContext context)
    {
        _isAttacking = false;
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed += HandleAttackActionPerformed;
        _attackAction.action.canceled += HandleAttackActionCanceled;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;
        _attackAction.action.performed -= HandleAttackActionPerformed;
        _attackAction.action.canceled -= HandleAttackActionCanceled;
    }
}
