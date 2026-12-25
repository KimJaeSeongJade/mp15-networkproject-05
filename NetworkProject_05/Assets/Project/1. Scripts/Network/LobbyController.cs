using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;

public class LobbyController : MonoBehaviour
{
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private TextMeshProUGUI _sessionNameText;

    private ISession _session;

    public void InitLobby(ISession session)
    {
        _session = session;
        _sessionNameText.text = _session.Name;
        ShowLobbyPanel();
    }

    private void ShowLobbyPanel()
    {
        _lobbyPanel.SetActive(true);
    }

    private void HideLobbyPanel()
    {
        _lobbyPanel.SetActive(false);
    }
}
