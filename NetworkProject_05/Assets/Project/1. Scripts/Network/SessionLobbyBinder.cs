using System;
using System.Threading.Tasks;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

public class SessionLobbyBinder : MonoBehaviour
{
    [SerializeField] private SessionListController _sessionListController; 
    [SerializeField] private SessionGenerator _sessionGenerator;
    [SerializeField] private LobbyController _lobbyController;
    [SerializeField] private SessionUISwitch _sessionUISwitch;

    private void OnEnable() => BindGenerationEvents();
    private void Start() => LinkToLobby();
    private void OnDisable() => UnbindGenerationEvents();

    private async void LinkToLobby()
    {
        if(UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if(MultiplayerService.Instance.Sessions.TryGetValue("Lobby", out ISession session))
        {
            if (session.IsHost)
            {
                session.AsHost().IsLocked = false;
                await session.AsHost().SavePropertiesAsync();
            }
            _lobbyController.ReturnToLobby(session);
        }
    }

    private void BindGenerationEvents()
    {
        _sessionGenerator.OnSessionCreated += _lobbyController.InitLobby;
        _sessionListController.OnEnterSession += _lobbyController.InitLobby;
        _lobbyController.OnLeaveSession += _sessionUISwitch.SwitchToSessionListPanel;
    }

    private void UnbindGenerationEvents()
    {
        _sessionGenerator.OnSessionCreated -= _lobbyController.InitLobby;
        _sessionListController.OnEnterSession -= _lobbyController.InitLobby;
        _lobbyController.OnLeaveSession -= _sessionUISwitch.SwitchToSessionListPanel;
    }
}
