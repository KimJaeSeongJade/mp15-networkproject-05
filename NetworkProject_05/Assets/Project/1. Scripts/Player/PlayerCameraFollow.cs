using Unity.Cinemachine;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraFollow : NetworkBehaviour
{
    [SerializeField] private InputActionReference _mousePositionAction;
    [SerializeField] private CinemachineCamera _cinemachineCamera;
    [SerializeField] private Vector3 _cameraOffset;
    [SerializeField] private float _cameraMoveScale;
    private Camera _mainCamera;
    private CinemachineFollow _cinemachineFollow;
    private Vector2 _mousePosition;
    private Vector3 _cameraUp;
    private Vector3 _cameraRight;

    private void Awake() => CacheComponents();

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            _cinemachineCamera.gameObject.SetActive(false);
            return;
        }

        BindInputActions();
    }

    private void Update()
    {
        _cinemachineFollow.FollowOffset = Vector3.Lerp(_cinemachineFollow.FollowOffset, CameraPosition(_mousePosition), _cameraMoveScale * Time.deltaTime);
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        UnbindInputActions();
    }

    private Vector3 CameraPosition(Vector3 mousePosition)
    {
        Vector3 viewportPoint = _mainCamera.ScreenToViewportPoint(_mousePosition);
        Vector3 cameraMoveOffset =
            (viewportPoint.x - 0.5f) * _cameraMoveScale * _cameraRight +
            (viewportPoint.y - 0.5f) * _cameraMoveScale * _cameraUp;

        return _cameraOffset + cameraMoveOffset;
    }

    private void HandleMousePositionAction(InputAction.CallbackContext context)
    {
        _mousePosition = context.ReadValue<Vector2>();
    }

    private void BindInputActions()
    {
        _mousePositionAction.action.performed += HandleMousePositionAction;
    }

    private void UnbindInputActions()
    {
        _mousePositionAction.action.performed -= HandleMousePositionAction;
    }

    private void CacheComponents()
    {
        _mainCamera = Camera.main;
        _cinemachineFollow = _cinemachineCamera.GetComponent<CinemachineFollow>();
        _cameraUp = _cinemachineCamera.transform.up;
        _cameraRight = _cinemachineCamera.transform.right;
    }
}
