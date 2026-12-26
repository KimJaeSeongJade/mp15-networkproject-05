using System.Collections.Generic;
using UnityEngine;

public class PlayerHistoryManager : SingletonBehaviour<PlayerHistoryManager>
{
    private Dictionary<ulong, PlayerController> _playerDictionary = new();
    private Dictionary<ulong, PlayerHistory> _playerHistoryDictionary = new();

    public PlayerController GetPlayer(ulong clientId)
    {
        if (!_playerDictionary.TryGetValue(clientId, out PlayerController player)) return null;
        return player;
    }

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

    public void RegisterPlayer(ulong clientId, PlayerController controller)
    {
        if (_playerDictionary.ContainsKey(clientId)) return;
        _playerDictionary.Add(clientId, controller);
        _playerHistoryDictionary.Add(clientId, new PlayerHistory());
    }

    public void UnregisterPlayer(ulong clientId)
    {
        if (!_playerHistoryDictionary.ContainsKey(clientId)) return;
        _playerDictionary.Remove(clientId);
        _playerHistoryDictionary.Remove(clientId);
    }

    public void CleanUpPlayer(Transform targetTransform)
    {
        foreach (PlayerController player in _playerDictionary.Values)
        {
            player.Detection.RemoveTarget(targetTransform);
        }
    }
}
