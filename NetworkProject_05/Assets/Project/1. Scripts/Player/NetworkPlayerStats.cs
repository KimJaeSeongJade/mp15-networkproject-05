using System;
using Unity.Netcode;
using UnityEngine;

[Serializable]
public struct NetworkPlayerStats : INetworkSerializable
{
    public int Health;
    public int Attack;
    public int Armor;

    public NetworkPlayerStats(int health, int attack, int armor)
    {
        Health = health;
        Attack = attack;
        Armor = armor;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Health);
        serializer.SerializeValue(ref Attack);
        serializer.SerializeValue(ref Armor);
    }
}
