using Unity.Netcode;
using UnityEngine;

public struct NetworkPlayerState : INetworkSerializable
{
    public int Tick;
    public Vector3 Position;
    public Vector3 Forward;

    public NetworkPlayerState(int tick, Vector3 position, Vector3 forward)
    {
        Tick = tick;
        Position = position;
        Forward = forward;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Tick);
        serializer.SerializeValue(ref Position);
        serializer.SerializeValue(ref Forward);
    }

    public void Print()
    {
        Debug.Log($"Tick : {Tick}, Position : {Position}, Forward : {Forward}");
    }
}