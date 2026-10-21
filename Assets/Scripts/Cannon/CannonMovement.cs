using UnityEngine;

public class CannonMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _movementSpeed;
    [SerializeField, Min(0f)] private float _rotationSpeed;
    private InputSystem_Actions _input;
    private Vector2 _cannonMove;
    private Vector2 _cannonRotate;
    private void Awake()
    {
        _input = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        _input.Enable();
    }
    private void OnDisable()
    {
       _input.Disable();
    }
    private void Update()
    {
        _cannonMove = _input.Player.Move.ReadValue<Vector2>();
        _cannonRotate = _input.Player.Look.ReadValue<Vector2>();

        transform.Rotate(0, _cannonRotate.x * _rotationSpeed, 0);

        Vector3 _forward = transform.forward;
        Vector3 _right = transform.right;
        Vector3 _moveDirection = (_forward.normalized * _cannonMove.y * _movementSpeed ) + (_right.normalized * _cannonMove.x * _movementSpeed);
        _moveDirection *= 0.01f;
        transform.Translate(_moveDirection);
    }
}
