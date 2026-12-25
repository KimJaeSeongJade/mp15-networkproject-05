using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [SerializeField] private int _initialHealth;
    [SerializeField] private int _initialAttack;
    [SerializeField] private int _initialArmor;
    [SerializeField] private NetworkVariable<int> _health;
    [SerializeField] private NetworkVariable<int> _attack;
    [SerializeField] private NetworkVariable<int> _armor;

    public NetworkVariable<int> Health => _health;
    public NetworkVariable<int> Attack => _attack;
    public NetworkVariable<int> Armor => _armor;

    public event Action OnDead;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        InitStats();
    }

    public void InitStats()
    {
        _health.Value = _initialHealth;
        _attack.Value = _initialAttack;
        _armor.Value = _initialArmor;
    }

    public void AddHealth(int amount)
    {
        _health.Value = Mathf.Clamp(_health.Value + amount, 0, _initialHealth);
    }

    public void TakeDamage(int damage)
    {
        _health.Value = Mathf.Clamp(_health.Value - damage, 0, _initialHealth);
        // Debug.Log($"플레이어 데미지 입음, 체력 : {_health.Value}");
        if (_health.Value <= 0) OnDead?.Invoke();
    }
}
