using UnityEngine;

public class PlayerHistory
{
    private const int BUFFER_SIZE = 256;

    private NetworkPlayerInput[] _playerInputs = new NetworkPlayerInput[BUFFER_SIZE];
    private NetworkPlayerState[] _playerStates = new NetworkPlayerState[BUFFER_SIZE];

    public NetworkPlayerInput GetPlayerInput(int tick)
    {
        return _playerInputs[tick % BUFFER_SIZE];
    }

    public NetworkPlayerState GetPlayerState(int tick)
    {
        return _playerStates[tick % BUFFER_SIZE];
    }

    public void SetPlayerInput(NetworkPlayerInput playerInput)
    {
        _playerInputs[playerInput.Tick % BUFFER_SIZE] = playerInput;
    }

    public void SetPlayerState(NetworkPlayerState playerState)
    {
        _playerStates[playerState.Tick % BUFFER_SIZE] = playerState;
    }
}
