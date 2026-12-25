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
}
