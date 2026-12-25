using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class HostClientTester : MonoBehaviour
{
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _clientButton;

    private void OnEnable() => BindButtonEvents();
    private void Start() => BindNetworkEvents();
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void HandleNetworkEvents(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"{name} : 접속 - {eventData.EventType}, 클라이언트 - {eventData.ClientId}");
    }

    private void HandleHostButtonEvents()
    {
        if (!NetworkManager.Singleton.StartHost()) return;
        DeactiveButtons();
    }

    private void HandleClientButtonEvents()
    {
        if (!NetworkManager.Singleton.StartClient()) return;
        DeactiveButtons();
    }

    public void ActiveButtons()
    {
        _hostButton.gameObject.SetActive(true);
        _clientButton.gameObject.SetActive(true);
    }

    public void DeactiveButtons()
    {
        _hostButton.gameObject.SetActive(false);
        _clientButton.gameObject.SetActive(false);
    }

    private void BindButtonEvents()
    {
        _hostButton.onClick.AddListener(HandleHostButtonEvents);
        _clientButton.onClick.AddListener(HandleClientButtonEvents);
    }

    private void UnbindButtonEvents()
    {
        _hostButton.onClick.RemoveListener(HandleHostButtonEvents);
        _clientButton.onClick.RemoveListener(HandleClientButtonEvents);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleNetworkEvents;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleNetworkEvents;
    }
}
