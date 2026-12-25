using System;
using Unity.Netcode;

public class NetworkTimer : NetworkBehaviour
{
    private NetworkVariable<double> _endTime = new();
    private event Action<double> _onTimerRefreshed;
    private bool _isRunning;
    private double _remain;

    private void Update() => RefreshTimer();

    public void StartTimer(double second)
    {
        if (!IsServer) return;
        _endTime.Value = NetworkManager.ServerTime.Time + second;
    }

    public void StopTimer()
    {
        if (!IsServer) return;
        _endTime.Value = 0;
    }

    private void RefreshTimer()
    {
        if (!IsSpawned) return;

        _remain = _endTime.Value - NetworkManager.ServerTime.Time;
        _remain = Math.Max(0, _remain);

        if (!_isRunning && _remain <= 0) return;

        _isRunning = _remain > 0;
        _onTimerRefreshed?.Invoke(_remain);
    }

    public void AddListener(Action<double> action)
    {
        _onTimerRefreshed += action;
    }

    public void RemoveListener(Action<double> action)
    {
        _onTimerRefreshed -= action;
    }

    public void RemoveAllListener()
    {
        _onTimerRefreshed = null;
    }
}
