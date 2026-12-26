using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerStats : NetworkBehaviour
{
    [SerializeField] private float _initialHealth;
    [SerializeField] private float _initialAttack;
    [SerializeField] private float _initialArmor;
    [SerializeField] private NetworkVariable<float> _health;
    [SerializeField] private NetworkVariable<float> _attack;
    [SerializeField] private NetworkVariable<float> _armor;

    public NetworkVariable<float> Health => _health;
    public NetworkVariable<float> Attack => _attack;
    public NetworkVariable<float> Armor => _armor;

    public event Action OnDead;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        InitRandom();
        InitStats();
    }

    public void InitStats()
    {
        _health.Value = _initialHealth;
        _attack.Value = _initialAttack;
        _armor.Value = _initialArmor;
    }

    public void AddHealth(float amount)
    {
        _health.Value = Mathf.Clamp(_health.Value + amount, 0, _initialHealth);
    }

    public void TakeDamage(ulong attackerId, float damage)
    {
        _health.Value = Mathf.Clamp(_health.Value - CalculateDamage(damage), 0, _initialHealth);
        Debug.Log($"플레이어 {OwnerClientId} 데미지 입음, 체력 : {_health.Value}");
        if (_health.Value <= 0)
        {
            PlayerDiedRpc(attackerId, OwnerClientId);
            PlayerHistoryManager.Instance.GetPlayer(attackerId).AddKillListRpc(OwnerClientId);
            NetworkObject.Despawn(true);
        }
    }

    [Rpc(SendTo.Everyone)]
    private void PlayerDiedRpc(ulong killerId, ulong victimId)
    {
        OnDead?.Invoke();
        Debug.Log($"'{killerId}' killed '{victimId}'");
    }

    private void InitRandom()
    {
        int seed = DateTime.UtcNow.Millisecond;
        UnityEngine.Random.InitState(seed);
    }

    private float CalculateDamage(float attackValue)
    {
        float damage = Mathf.Clamp(attackValue - _armor.Value, attackValue / 20, attackValue);
        float random = UnityEngine.Random.Range(0f, 1f);

        damage = Mathf.Lerp(damage * 0.85f, damage, random);

        return damage;
    }
}
