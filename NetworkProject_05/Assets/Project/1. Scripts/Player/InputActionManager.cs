using UnityEngine;
using UnityEngine.InputSystem;

public class InputActionManager : MonoBehaviour
{
    [SerializeField] private InputActionAsset _playerInputAction;
    private InputActionMap _playerActionMap;

    private void Awake() => CacheComponents();
    private void OnEnable() => ActivatePlayerInputActions();
    private void OnDisable() => DeactivatePlayerInputActions();

    /// <summary>
    /// 플레이어 Input 활성화
    /// </summary>
    public void ActivatePlayerInputActions()
    {
        _playerActionMap.Enable();
    }

    /// <summary>
    /// 플레이어 Input 비활성화
    /// </summary>
    public void DeactivatePlayerInputActions()
    {
        _playerActionMap.Disable();
    }

    private void CacheComponents()
    {
        _playerActionMap = _playerInputAction.FindActionMap("Player");
    }
}
