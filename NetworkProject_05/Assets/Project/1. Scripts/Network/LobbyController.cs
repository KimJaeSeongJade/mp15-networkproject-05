using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour
{
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private Button _leaveButton;

    [SerializeField] private TextMeshProUGUI _sessionNameText;
    [SerializeField] private TextMeshProUGUI _sessionCodeText;

    public event Action OnLeaveSession;
    private ISession _session;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindSessionEvents();

    public void InitLobby(ISession session)
    {
        _session = session;
        _sessionNameText.text = _session.Name;
        _sessionCodeText.text = _session.Code;
        BindSessionEvents();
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

    private async void OnLeaveButtonClicked()
    {
        try
        {
            await LeaveSessionAsync();
            LeaveLobby();
        }
        catch(SessionException e)
        {
            Debug.Log($"{name} : 세션 퇴장 실패 - {e.Error} / {e.Message}");
        }
    }

    private void BindSessionEvents()
    {
        _session.Changed += OnSessionStateChanged;
    }

    private void UnbindSessionEvents()
    {
        if (_session == null) return;
        _session.Changed -= OnSessionStateChanged;
    }

    private void OnSessionStateChanged()
    {
        if(_session.State != SessionState.Connected)
        {
            LeaveLobby();
        }
    }

    private void LeaveLobby()
    {
        if(_session == null) return;

        UnbindSessionEvents();
        _session = null;

        HideLobbyPanel();
        OnLeaveSession?.Invoke();
    }

    private async Task LeaveSessionAsync()
    {
        if (_session.IsHost)
        {
            await _session.AsHost().DeleteAsync();
            return;
        }

        await _session.LeaveAsync();
    }

    private void BindButtonEvents()
    {
        _leaveButton.onClick.AddListener(OnLeaveButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _leaveButton.onClick.RemoveListener(OnLeaveButtonClicked);
    }
}
