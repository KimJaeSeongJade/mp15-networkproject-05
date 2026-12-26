using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ReturnToLobbyTester : MonoBehaviour
{
    [SerializeField] private string _lobbySceneName = "Test_Session_List";
    [SerializeField] private InputActionReference _testAction;

    private void OnEnable()
    {
        ActiveInputActions();
        BindInputActions();
    }

    private void OnDisable()
    {
        DeactiveInputActions();
        UnbindInputActions();
    }

    private void HandleTestAction(InputAction.CallbackContext context)
    {
        ReturnToLobby();
    }

    private void ReturnToLobby()
    {
        if (!NetworkManager.Singleton.IsHost) return;
        NetworkManager.Singleton.SceneManager.LoadScene(_lobbySceneName, LoadSceneMode.Single);
    }

    private void ActiveInputActions()
    {
        _testAction.action.Enable();
    }

    private void DeactiveInputActions()
    {
        _testAction.action.Disable();
    }

    private void BindInputActions()
    {
        _testAction.action.performed += HandleTestAction;
    }

    private void UnbindInputActions()
    {
        _testAction.action.performed -= HandleTestAction;
    }
}
