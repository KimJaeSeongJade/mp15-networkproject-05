using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStatsTester : NetworkBehaviour
{
    [SerializeField] private InputActionReference _press1Action;
    [SerializeField] private InputActionReference _press2Action;

    public override void OnNetworkSpawn()
    {
        BindInputActions();
    }

    public override void OnNetworkDespawn()
    {
        UnbindInputActions();
    }

    [Rpc(SendTo.Server)]
    private void ChangeHealthRpc(int amount, RpcParams rpcParams = default)
    {
        PlayerStats stats = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerStats>();
        stats.Health.Value += amount;
        Debug.Log($"Rpc Request Client ID : {rpcParams.Receive.SenderClientId} Host Player Health : {stats.Health.Value}");
    }

    private void IncreaseServerPlayerHealth(InputAction.CallbackContext context)
    {
        ChangeHealthRpc(10);
    }

    private void DecreaseServerPlayerHealth(InputAction.CallbackContext context)
    {
        ChangeHealthRpc(-10);
    }

    private void BindInputActions()
    {
        _press1Action.action.Enable();
        _press2Action.action.Enable();
        _press1Action.action.performed += IncreaseServerPlayerHealth;
        _press2Action.action.performed += DecreaseServerPlayerHealth;
    }

    private void UnbindInputActions()
    {
        _press1Action.action.Disable();
        _press2Action.action.Disable();
        _press1Action.action.performed -= IncreaseServerPlayerHealth;
        _press2Action.action.performed -= DecreaseServerPlayerHealth;
    }
}
