using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private LayerMask _playerLayerMask;
    [SerializeField] private float _attackCooldown;
    private GameObject _targetPlayer;
    private float _lastAttackTime;
    private bool _isAttacking;
    private bool _canAttack => Time.time - _lastAttackTime >= _attackCooldown;

    public bool IsAttacking => _isAttacking;

    public override void OnNetworkSpawn()
    {
        BindInputActions();
        BindNetworkEvents();
    }

    private void Update()
    {
        SimulateClientAttack();
        DrawRay();
    }

    public override void OnNetworkDespawn()
    {
        UnbindInputActions();
        UnbindNetworkEvents();
    }

    // µð¹ö±ë¿ë
    private void DrawRay()
    {
        Debug.DrawRay(_muzzlePoint.position, _fieldOfView.transform.forward * _fieldOfView.ViewOuterRadius, Color.red);
    }

    private void SimulateClientAttack()
    {
        if (IsServer || !IsOwner || !_isAttacking || !_canAttack) return;
        Debug.Log($"Client : Client {OwnerClientId} Attack");
        Vector3 position = transform.position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);
        _lastAttackTime = Time.time;
    }

    private void SimulateServerAttack()
    {
        int tick = NetworkManager.Singleton.ServerTime.Tick;
        NetworkPlayerInput playerInput = PlayerHistoryManager.Instance.GetPlayerInput(OwnerClientId, tick);
        if (!playerInput.IsAttacking || !_canAttack) return;
        Debug.Log($"Server : Client {OwnerClientId} Attack");
        _lastAttackTime = Time.time;

        NetworkPlayerState playerState = PlayerHistoryManager.Instance.GetPlayerState(OwnerClientId, tick);
        Vector3 position = playerState.Position + new Vector3(0f, _muzzlePoint.transform.position.y, 0f);

        Attack(position, playerState.Forward);
    }

    private void Attack(Vector3 attackPosition, Vector3 attackDirection)
    {
        Ray ray = new Ray(attackPosition, attackDirection);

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

    private void BindNetworkEvents()
    {
        if (IsServer)
            NetworkManager.Singleton.NetworkTickSystem.Tick += SimulateServerAttack;
    }

    private void UnbindNetworkEvents()
    {
        if (IsServer)
            NetworkManager.Singleton.NetworkTickSystem.Tick += SimulateServerAttack;
    }
}
