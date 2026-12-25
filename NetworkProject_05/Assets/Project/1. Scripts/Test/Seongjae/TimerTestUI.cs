using TMPro;
using Unity.Netcode;
using UnityEngine;

public class TimerTestUI : MonoBehaviour
{
    [SerializeField] private NetworkTimer _timer;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private double _timerTime;

    private void OnEnable() => BindTimerEvents();
    private void Start() => BindNetworkEvents();
    private void OnDisable() => UnbindTimerEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void RefreshTimerText(double remain)
    {
        _timerText.text = $"{name} : {remain.ToString()}";
    }

    private void StartTimer()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        _timer.StartTimer(_timerTime);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnServerStarted += StartTimer;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnServerStarted -= StartTimer;
    }

    private void BindTimerEvents()
    {
        _timer.AddListener(RefreshTimerText);
    }

    private void UnbindTimerEvents()
    {
        _timer.RemoveListener(RefreshTimerText);
    }
}
