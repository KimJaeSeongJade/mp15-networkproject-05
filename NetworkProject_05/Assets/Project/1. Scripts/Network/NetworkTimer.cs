using System;
using Unity.Netcode;

public class NetworkTimer : NetworkBehaviour
{
    private NetworkVariable<double> _endTime;
    private event Action<double> _onTimerRefreshed;
    private bool _isRunning;
    private double _remain;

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
}
