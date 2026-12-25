using System;
using TMPro;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

public class SessionSlotController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _sessionNameText;
    [SerializeField] private TextMeshProUGUI _currentMembersText;
    [SerializeField] private Button _enterSessionButton;

    public event Action<ISessionInfo> OnEnterSession;
    private ISessionInfo _sessionInfo;

    private void OnDisable() => UnbindButtonEvents();

    public void InitSlot(ISessionInfo sessionInfo)
    {
        _sessionInfo = sessionInfo;
        _sessionNameText.text = sessionInfo.Name;
        _currentMembersText.text = $"{sessionInfo.MaxPlayers - sessionInfo.AvailableSlots} / {sessionInfo.MaxPlayers}";
        BindButtonEvents();
    }

    public void SetInteractable(bool canInteract)
    {
        _enterSessionButton.interactable = canInteract;
    }

    private void BindButtonEvents()
    {
        _enterSessionButton.onClick.AddListener(() => OnEnterSession?.Invoke(_sessionInfo));
    }

    private void UnbindButtonEvents()
    {
        _enterSessionButton.onClick.RemoveAllListeners();
    }
}
