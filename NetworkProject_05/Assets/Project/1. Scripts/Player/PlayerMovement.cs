using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _mousePositionAction;
    [SerializeField] private GameObject _visual;
    [SerializeField] private float _moveSpeed;
    private Rigidbody _rigidbody;
    private Camera _camera;
    private Vector2 _moveDirection;
    private Vector2 _mousePosition;
    private Vector3 _mouseWorldPosition;

    public Vector2 MoveDirection => _moveDirection;
    public Vector3 MouseWorldPosition => _mouseWorldPosition;

    private void Awake() => CacheComponents();
    public override void OnNetworkSpawn() => BindInputActions();
    private void FixedUpdate() => Move();
    private void Update() => Rotate();
    public override void OnNetworkDespawn() => UnbindInputActions();

    private void Move()
    {
        if (!IsOwner) return;

        Vector3 velocity =
            _camera.transform.right * _moveDirection.x * _moveSpeed +
            _camera.transform.up * _moveDirection.y * _moveSpeed;
        velocity.y = 0f;
        _rigidbody.linearVelocity = velocity;
    }

    private void Rotate()
    {
        if (!IsOwner) return;

        Vector3 mouseForward = _camera.ScreenPointToRay(_mousePosition).direction;
        Vector3 mouseWorldPosition = _camera.ScreenToWorldPoint(new Vector3(
            _mousePosition.x,
            _mousePosition.y,
            _camera.transform.position.y / Vector3.Dot(mouseForward, Vector3.down)
            ));

        _mouseWorldPosition = new Vector3(
            mouseWorldPosition.x,
            transform.position.y,
            mouseWorldPosition.z
            );

        _visual.transform.LookAt(_mouseWorldPosition);
    }

    private void HandleMoveAction(InputAction.CallbackContext context)
    {
        _moveDirection = context.ReadValue<Vector2>();
    }

    private void HandleMousePositionAction(InputAction.CallbackContext context)
    {
        _mousePosition = context.ReadValue<Vector2>();
    }

    private void BindInputActions()
    {
        if (!IsOwner) return;

        _moveAction.action.performed += HandleMoveAction;
        _moveAction.action.canceled += HandleMoveAction;
        _mousePositionAction.action.performed += HandleMousePositionAction;
    }

    private void UnbindInputActions()
    {
        if (!IsOwner) return;

        _moveAction.action.performed -= HandleMoveAction;
        _moveAction.action.canceled -= HandleMoveAction;
        _mousePositionAction.action.performed -= HandleMousePositionAction;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _camera = Camera.main;
    }
}
