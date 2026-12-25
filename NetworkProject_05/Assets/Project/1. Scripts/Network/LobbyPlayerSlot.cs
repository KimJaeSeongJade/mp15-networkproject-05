using TMPro;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;

public class LobbyPlayerSlot : MonoBehaviour
{
    public const string STATE_KEY = "stateKey";
    public const string STATE_WAIT = "WAIT";
    public const string STATE_READY = "READY";
    public const string STATE_HOST = "HOST";

    public bool IsReady { get; private set; }
    [SerializeField] private int _idLength;
    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private TextMeshProUGUI _playerStateText;

    public void InitInfo(IReadOnlyPlayer player, bool isHost)
    {
        string name = player.Id.Substring(0, _idLength);
        _playerNameText.text = name;

        if (isHost)
        {
            SetServer();
            return;
        }

        if (player.Properties != null && player.Properties.TryGetValue(STATE_KEY, out PlayerProperty state))
        {
            IsReady = (state.Value == STATE_READY);
            _playerStateText.text = state.Value;
        }
        else
        {
            IsReady = false;
            _playerStateText.text = STATE_WAIT;
        }
    }

    public void SetServer()
    {
        IsReady = true;
        _playerStateText.text = STATE_HOST;
    }

    public void CleanInfo()
    {
        IsReady = false;
        _playerNameText.text = "Empty";
        _playerStateText.text = " - ";
    }
}
