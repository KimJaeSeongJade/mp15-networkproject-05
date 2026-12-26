using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class SessionListController : MonoBehaviour
{
    [SerializeField] private GameObject _sessionPanel;

    [SerializeField] private TMP_InputField _sessionCodeInputField;
    [SerializeField] private Button _sessionCodeEnterButton;

    [SerializeField] private GameObject _sessionSlotPrefab;
    [SerializeField] private Transform _content;
    [SerializeField] private Button _refreshButton;

    private List<SessionSlotController> _sessionSlots = new();
    public event Action<ISession> OnEnterSession;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    private async void OnRefreshButtonClicked()
    {
        SetInteractable(false);

        try
        {
            await SignInAsync();
            IList<ISessionInfo> sessions = await QuerySessionAsync();
            DestroySlots();
            SpawnSlots(sessions);
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"{name} : 서비스 초기화 실패 - {e.Message}");
        }
        catch (SessionException e)
        {
            Debug.LogError($"{name} : 세션 목록 조회 실패 -  {e.Error} / {e.Message}");
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"{name} : 로그인 실패 - {e.Message}");
        }

        SetInteractable(true);
    }

    private async void OnEnterButtonClicked(ISessionInfo sessionInfo)
    {
        SetInteractable(false);
        string sessionId = sessionInfo.Id;

        try
        {
            JoinSessionOptions options = new JoinSessionOptions();
            options.Type = "Lobby";
            ISession session = await MultiplayerService.Instance.JoinSessionByIdAsync(sessionId, options);
            HideSessionListPanel();
            DestroySlots();
            ClearTexts();
            OnEnterSession?.Invoke(session);
        } 
        catch(SessionException e)
        {
            Debug.Log($"{name} : 세션 참가 실패 - {e.Error} / {e.Message}");
            SetInteractable(true);
        }

        SetInteractable(true);
    }

    private async void OnSessionCodeEnterButtonClicked()
    {
        if (!TryGetSessionCode(out string sessionCode)) return;

        SetInteractable(false);

        try
        {
            await SignInAsync();
            JoinSessionOptions options = new JoinSessionOptions();
            options.Type = "Lobby";
            ISession session = await MultiplayerService.Instance.JoinSessionByCodeAsync(sessionCode, options);
            HideSessionListPanel();
            DestroySlots();
            ClearTexts();
            OnEnterSession?.Invoke(session);
        }
        catch (SessionException e)
        {
            Debug.Log($"{name} : 세션 참가 실패 - {e.Error} / {e.Message}");
            SetInteractable(true);
        }

        SetInteractable(true);
    }

    private async Task SignInAsync()
    {
        if(UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"{name} : 로그인 완료, Player ID : {AuthenticationService.Instance.PlayerId}");
        }
    }

    private async Task<IList<ISessionInfo>> QuerySessionAsync()
    {
        QuerySessionsOptions options = new();

        QuerySessionsResults results = await MultiplayerService.Instance.QuerySessionsAsync(options);
        return results.Sessions;
    }

    private void DestroySlots()
    {
        if (_sessionSlots.Count == 0) return;

        foreach(SessionSlotController slot in _sessionSlots)
        {
            Destroy(slot.gameObject);
        }

        _sessionSlots.Clear();
    }

    private void SpawnSlots(IList<ISessionInfo> sessions)
    {
        foreach(ISessionInfo session in sessions)
        {
            SessionSlotController slot = Instantiate(_sessionSlotPrefab, _content).GetComponent<SessionSlotController>();
            slot.InitSlot(session);
            slot.OnEnterSession += OnEnterButtonClicked;

            _sessionSlots.Add(slot);
        }
    }

    private bool TryGetSessionCode(out string sessionCode)
    {
        sessionCode = _sessionCodeInputField.text.Trim();

        if (String.IsNullOrEmpty(sessionCode)) return false;

        return true;
    }

    private void SetInteractable(bool canInteract)
    {
        _refreshButton.interactable = canInteract;
        _sessionCodeEnterButton.interactable = canInteract;
        _sessionCodeInputField.interactable = canInteract;

        foreach(SessionSlotController slot in _sessionSlots)
        {
            slot.SetInteractable(canInteract);
        }
    }

    private void ClearTexts()
    {
        _sessionCodeInputField.text = string.Empty;
    }

    private void ShowSessionListPanel()
    {
        _sessionPanel.SetActive(true);
    }

    private void HideSessionListPanel()
    {
        _sessionPanel.SetActive(false);
    }

    private void BindButtonEvents()
    {
        _refreshButton.onClick.AddListener(OnRefreshButtonClicked);
        _sessionCodeEnterButton.onClick.AddListener(OnSessionCodeEnterButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _refreshButton.onClick.RemoveListener(OnRefreshButtonClicked);
        _sessionCodeEnterButton.onClick.RemoveListener(OnSessionCodeEnterButtonClicked);
    }
}
