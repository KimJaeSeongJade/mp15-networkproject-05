using UnityEngine;

public class SessionLobbyBinder : MonoBehaviour
{
    [SerializeField] private SessionListController _sessionListController; 
    [SerializeField] private SessionGenerator _sessionGenerator;
    [SerializeField] private LobbyController _lobbyController;

    private void OnEnable() => BindGenerationEvents();
    private void OnDisable() => UnbindGenerationEvents();

    private void BindGenerationEvents()
    {
        _sessionGenerator.OnSessionCreated += _lobbyController.InitLobby;
        _sessionListController.OnEnterSession += _lobbyController.InitLobby;
    }

    private void UnbindGenerationEvents()
    {
        _sessionGenerator.OnSessionCreated -= _lobbyController.InitLobby;
        _sessionListController.OnEnterSession += _lobbyController.InitLobby;
    }
}
