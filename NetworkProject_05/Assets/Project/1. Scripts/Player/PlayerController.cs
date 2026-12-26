using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private PlayerMovement _movement;
    [SerializeField] private PlayerAttack _attack;
    [SerializeField] private PlayerVisual _visual;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private PlayerDetection _detection;
    private List<ulong> _killList = new();

    public PlayerDetection Detection => _detection;

    public override void OnNetworkSpawn()
    {
        BindNetworkEvents();
        _visual.ShowMesh(IsOwner);

        if (!IsOwner)
        {
            _fieldOfView.gameObject.SetActive(false);
            _detection.gameObject.SetActive(false);
        }

        if (IsServer)
        {
            PlayerHistoryManager.Instance.RegisterPlayer(OwnerClientId, this);
        }
    }

    public override void OnNetworkDespawn()
    {
        UnbindNetworkEvents();
        CleanUpPlayer();

        if (IsServer)
        {
            PlayerHistoryManager.Instance.UnregisterPlayer(OwnerClientId);
        }
    }

    [Rpc(SendTo.Everyone)]
    public void AddKillListRpc(ulong clientId)
    {
        _killList.Add(clientId);
        Debug.Log($"'{OwnerClientId}' killed {_killList.Count} players");
    }

    private void CleanUpPlayer()
    {
        if (IsServer)
        {
            PlayerHistoryManager.Instance.CleanUpPlayer(transform);
        }
        else
        {
            if (NetworkManager.Singleton.LocalClient.PlayerObject != null &&
            NetworkManager.Singleton.LocalClient.PlayerObject.TryGetComponent(out PlayerController player))
            {
                player.Detection.RemoveTarget(transform);
            }
        }
    }

    private void SendPlayerInput()
    {
        NetworkPlayerInput playerInput = new NetworkPlayerInput(NetworkManager.Singleton.LocalTime.Tick, /*_movement.MoveDirection, _movement.MouseWorldPosition,*/ _attack.IsAttacking);
        SendPlayerInputRpc(playerInput);
    }

    // Client authority이므로, 클라이언트의 player state를 신뢰
    private void SendPlayerState()
    {
        NetworkPlayerState playerState = new NetworkPlayerState(NetworkManager.Singleton.LocalTime.Tick, transform.position, _fieldOfView.transform.forward);
        SendPlayerStateRpc(playerState);
    }

    [Rpc(SendTo.Server)]
    private void SendPlayerInputRpc(NetworkPlayerInput playerInput, RpcParams rpcParams = default)
    {
        PlayerHistoryManager.Instance.SetPlayerInput(rpcParams.Receive.SenderClientId, playerInput);
    }

    [Rpc(SendTo.Server)]
    private void SendPlayerStateRpc(NetworkPlayerState playerState, RpcParams rpcParams = default)
    {
        PlayerHistoryManager.Instance.SetPlayerState(rpcParams.Receive.SenderClientId, playerState);
    }

    private void BindNetworkEvents()
    {
        if (!IsOwner) return;
        NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerInput;
        NetworkManager.Singleton.NetworkTickSystem.Tick += SendPlayerState;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsOwner) return;
        NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerInput;
        NetworkManager.Singleton.NetworkTickSystem.Tick -= SendPlayerState;
    }
}
