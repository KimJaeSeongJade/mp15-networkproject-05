using UnityEngine;

public class SessionLobbyBinder : MonoBehaviour
{
    [SerializeField] private SessionGenerator _sessionGenerator;
    [SerializeField] private LobbyController _lobbyController;

    private void OnEnable() => BindGenerationEvents();
    private void OnDisable() => UnbindGenerationEvents();

    private void BindGenerationEvents()
    {
        _sessionGenerator.OnSessionCreated += _lobbyController.InitLobby;
    }

    private void UnbindGenerationEvents()
    {
        _sessionGenerator.OnSessionCreated -= _lobbyController.InitLobby;
    }
}
