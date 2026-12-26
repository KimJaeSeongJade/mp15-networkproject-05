using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerHistoryManager : SingletonBehaviour<PlayerHistoryManager>
{
    private Dictionary<ulong, PlayerHistory> _playerHistoryDictionary = new();
    public Dictionary<ulong, PlayerHistory> PlayerHistoryDictionary => _playerHistoryDictionary;

    public NetworkPlayerInput GetPlayerInput(ulong clientId, int tick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerInput(tick);
    }

    public NetworkPlayerState GetPlayerState(ulong clientId, int tick)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return default;
        return playerHistory.GetPlayerState(tick);
    }

    public void SetPlayerInput(ulong clientId, NetworkPlayerInput playerInput)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return;
        playerHistory.SetPlayerInput(playerInput);
    }

    public void SetPlayerState(ulong clientId, NetworkPlayerState playerState)
    {
        if (!_playerHistoryDictionary.TryGetValue(clientId, out PlayerHistory playerHistory)) return;
        playerHistory.SetPlayerState(playerState);
    }

    public void RegisterPlayer(ulong clientId)
    {
        if (_playerHistoryDictionary.ContainsKey(clientId)) return;
        _playerHistoryDictionary.Add(clientId, new PlayerHistory());
    }

    public void UnregisterPlayer(ulong clientId)
    {
        if (!_playerHistoryDictionary.ContainsKey(clientId)) return;
        _playerHistoryDictionary.Remove(clientId);
    }
}
