using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LobbyController : MonoBehaviour
{
    [SerializeField] private string _gameSceneName;

    [SerializeField] private int _minPlayers;
    [SerializeField] private GameObject _lobbyPanel;

    [SerializeField] private Button _leaveButton;
    [SerializeField] private Button _readyButton;
    [SerializeField] private Button _startButton;

    [SerializeField] private TextMeshProUGUI _sessionNameText;
    [SerializeField] private TextMeshProUGUI _sessionCodeText;

    [SerializeField] private LobbyPlayerSlot[] _playerSlots;

    public event Action OnLeaveSession;
    private ISession _session;
    private bool _isReady;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy()
    {
        UnbindSessionEvents();
        ResetOnExit();
    }

    public void InitLobby(ISession session)
    {
        _session = session;
        _sessionNameText.text = _session.Name;
        _sessionCodeText.text = _session.Code;
        BindSessionEvents();
        FlagStartReadyButton(_session.IsHost);
        _startButton.interactable = false;
        RefreshRoom();
        ShowLobbyPanel();
    }

    public void ReturnToLobby(ISession session)
    {
        _isReady = false;
        InitLobby(session);
    }

    private void ShowLobbyPanel()
    {
        _lobbyPanel.SetActive(true);
    }

    private void HideLobbyPanel()
    {
        _lobbyPanel.SetActive(false);
    }

    private void FlagStartReadyButton(bool isHost)
    {
        _startButton.gameObject.SetActive(isHost);
        _readyButton.gameObject.SetActive(!isHost);
    }

    private void SetInteractable(bool isInteractable)
    {
        _startButton.interactable = isInteractable;
        _leaveButton.interactable = isInteractable;
        _readyButton.interactable = isInteractable;
    }

    private async void OnStartbuttonClicked()
    {
        if (!_session.IsHost) return;

        SetInteractable(false);

        try
        {
            _session.AsHost().IsLocked = true;
            await _session.AsHost().SavePropertiesAsync();

            NetworkManager.Singleton.SceneManager.LoadScene(_gameSceneName, LoadSceneMode.Single);
        }
        catch (SessionException e)
        {
            Debug.Log($"{name} : 방 잠금 실패 - {e.Error} / {e.Message}");
            _leaveButton.interactable = true;
            RefreshRoom();
        }
    }

    private async void OnReadyButtonClicked()
    {
        _readyButton.interactable = false;
        try
        {
            _isReady = !_isReady;
            _leaveButton.interactable = !_isReady;
            string nextState = _isReady ? LobbyPlayerSlot.STATE_READY : LobbyPlayerSlot.STATE_WAIT;

            _session.CurrentPlayer.SetProperty(
                LobbyPlayerSlot.STATE_KEY,
                new PlayerProperty(nextState, VisibilityPropertyOptions.Member)
                );

            await _session.SaveCurrentPlayerDataAsync();
            RefreshRoom();
        }
        catch (SessionException e)
        {
            _isReady = !_isReady;
            _leaveButton.interactable = !_isReady;
            Debug.Log($"{name} : 준비 상태 변경 실패 - {e.Error} / {e.Message}");
        }

        _readyButton.interactable = true;
    }

    private async void OnLeaveButtonClicked()
    {
        RefreshRoom();
        try
        {
            await LeaveSessionAsync();
            RefreshRoom();
            LeaveLobby();
        }
        catch (SessionException e)
        {
            Debug.Log($"{name} : 세션 퇴장 실패 - {e.Error} / {e.Message}");
        }
    }

    private void BindSessionEvents()
    {
        _session.Changed += OnSessionStateChanged;
        _session.PlayerJoined += HandlePlayerJoinEvents;
        _session.PlayerHasLeft += HandlePlayerJoinEvents;
        _session.PlayerPropertiesChanged += RefreshRoom;
    }

    private void UnbindSessionEvents()
    {
        if (_session == null) return;
        _session.Changed -= OnSessionStateChanged;
        _session.PlayerJoined -= HandlePlayerJoinEvents;
        _session.PlayerHasLeft -= HandlePlayerJoinEvents;
        _session.PlayerPropertiesChanged -= RefreshRoom;
    }

    private void OnSessionStateChanged()
    {
        if (_session.State != SessionState.Connected)
        {
            LeaveLobby();
            return;
        }
    }

    private async void ResetOnExit()
    {
        if(_session == null) return;

        try
        {
            _session.CurrentPlayer.SetProperty(
            LobbyPlayerSlot.STATE_KEY,
            new PlayerProperty(LobbyPlayerSlot.STATE_WAIT, VisibilityPropertyOptions.Member));
            await _session.SaveCurrentPlayerDataAsync();
        }
        catch (SessionException e)
        {
            Debug.Log($"{name} : 준비 상태 초기화 실패 - {e.Error} / {e.Message}");
        }
    }

    private void LeaveLobby()
    {
        if (_session == null) return;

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

    private void HandlePlayerJoinEvents(string player)
    {
        RefreshRoom();
    }

    private void RefreshRoom()
    {
        if (_session == null) return;
        bool allReady = _session.Players.Count >= _minPlayers;

        for (int i = 0; i < _playerSlots.Length; i++)
        {
            if (i >= _session.Players.Count)
            {
                _playerSlots[i].CleanInfo();
                continue;
            }

            bool isHost = _session.Players[i].Id == _session.Host;
            _playerSlots[i].InitInfo(_session.Players[i], isHost);

            if (!_playerSlots[i].IsReady) allReady = false;
        }

        RefreshStartButton(allReady);
    }

    private void RefreshStartButton(bool allReady)
    {
        if (!_session.IsHost) return;
        _startButton.interactable = allReady;
    }

    private void BindButtonEvents()
    {
        _leaveButton.onClick.AddListener(OnLeaveButtonClicked);
        _readyButton.onClick.AddListener(OnReadyButtonClicked);
        _startButton.onClick.AddListener(OnStartbuttonClicked);
    }

    private void UnbindButtonEvents()
    {
        _leaveButton.onClick.RemoveListener(OnLeaveButtonClicked);
        _readyButton.onClick.RemoveListener(OnReadyButtonClicked);
        _startButton.onClick.RemoveListener(OnStartbuttonClicked);
    }
}
