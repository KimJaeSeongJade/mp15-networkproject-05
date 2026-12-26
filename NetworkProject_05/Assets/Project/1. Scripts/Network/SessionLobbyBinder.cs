using System;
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

    private void LinkToLobby()
    {
        if(MultiplayerService.Instance.Sessions.TryGetValue("Lobby", out ISession session))
        {
            _lobbyController.InitLobby(session);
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
