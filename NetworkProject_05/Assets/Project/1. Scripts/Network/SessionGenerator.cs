using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class SessionGenerator : MonoBehaviour
{
    [SerializeField] private GameObject _sessionPanel;
    [SerializeField] private TMP_InputField _nameInputField;
    [SerializeField] private Slider _maxCountSlider;
    [SerializeField] private Button _createButton;

    private ISession _session;
    public event Action<ISession> OnSessionCreated;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    private async void OnCreateButtonClicked()
    {
        if (!TryReadSessionName(out string sessionName)) return;

        SetInteractable(false);

        try
        {
            await SignInAsync();
            _session = await CreateSessionAsync(sessionName);
            HideSessionPanel();
            SetInteractable(true);
            InitDisplay();
            OnSessionCreated?.Invoke(_session);
        }
        catch (ServicesInitializationException e)
        {
            SetInteractable(true);
            Debug.LogError($"{name} : 서비스 초기화 실패 - {e.Message}");
        }
        catch (SessionException e)
        {
            SetInteractable(true);
            Debug.LogError($"{name} : 세션 생성 실패 -  {e.Error} / {e.Message}");
        }
        catch (RequestFailedException e)
        {
            SetInteractable(true);
            Debug.LogError($"{name} : 로그인 실패 - {e.Message}");
        }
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
            Debug.Log($"{name} : 로그인 성공 - [PlayerId : {AuthenticationService.Instance.PlayerId}]");
        }
    }

    private async Task<ISession> CreateSessionAsync(string sessionName)
    {
        SessionOptions options = new();
        options.Name = sessionName;
        options.Type = "Lobby";
        options.MaxPlayers = (int)_maxCountSlider.value;

        IHostSession session = await MultiplayerService.Instance.CreateSessionAsync(options.WithRelayNetwork());
        return session;
    }

    private bool TryReadSessionName(out string sessionName)
    {
        sessionName = _nameInputField.text.Trim();
        if (!string.IsNullOrEmpty(sessionName)) return true;

        Debug.LogWarning($"{name} : 세션 이름 입력 오류");
        return false;
    }

    private void HideSessionPanel()
    {
        _sessionPanel.gameObject.SetActive(false);
    }

    private void SetInteractable(bool canInteractable)
    {
        _nameInputField.interactable = canInteractable;
        _maxCountSlider.interactable = canInteractable;
        _createButton.interactable = canInteractable;
    }

    private void InitDisplay()
    {
        _nameInputField.text = String.Empty;
        _maxCountSlider.value = _maxCountSlider.minValue;
    }

    private void BindButtonEvents()
    {
        _createButton.onClick.AddListener(OnCreateButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _createButton.onClick.RemoveListener(OnCreateButtonClicked);
    }
}
