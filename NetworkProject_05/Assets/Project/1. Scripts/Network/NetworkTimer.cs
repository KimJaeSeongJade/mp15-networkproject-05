using System;
using Unity.Netcode;

public class NetworkTimer : NetworkBehaviour
{
    private NetworkVariable<double> _endTime = new();
    public event Action<double> OnTimerRefreshed;
    public event Action OnTimerFinished;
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
        OnTimerRefreshed?.Invoke(_remain);

        if (!_isRunning && _endTime.Value > 0) OnTimerFinished?.Invoke();
    }
}
