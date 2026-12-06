using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public sealed class KartController : MonoBehaviour
{
    public const int FrontLeft = 0, FrontRight = 1, RearLeft = 2, RearRight = 3;
    public struct WheelState
    {
        public float VLong;
        public float VLat;
        public float Fx;
        public float Fy;
    }

    [SerializeField] private float _gravity = 9.81f;

    [SerializeField] private Transform _frontLeftWheel;
    [SerializeField] private Transform _frontRightWheel;
    [SerializeField] private Transform _rearLeftWheel;
    [SerializeField] private Transform _rearRightWheel;

    [SerializeField] private Vector3 _centerOfMass = new Vector3(0f, 0.15f, 0f);

    [Range(0f, 1f)]
    [SerializeField] private float _frontAxleShare = 0.45f;
    [SerializeField] private float _maxSteerAngle = 30f;

    [SerializeField] private InputActionReference _moveActionRef;

    [SerializeField] private float _engineTorque = 40f;
    [SerializeField] private float _gearRatio = 12f;
    [SerializeField] private float _drivetrainEfficiency = 0.9f;
    [SerializeField] private float _wheelRadius = 0.3f;

    [SerializeField] private float _rollingResistance = 2f;
    [SerializeField] private float _brakeForce = 500f;
    [SerializeField] private float _frictionCoefficent = 1.0f;
    [SerializeField] private float _frontLateralStiffness = 400f;
    [SerializeField] private float _rearLateralStiffness = 500f;

    private Rigidbody _rb;
    private Quaternion _frontLeftInitialRot;
    private Quaternion _frontRightInitialRot;
    private readonly float[] _normalForce = new float[4];

    private float _throttleInput;
    private float _steerInput;

    private readonly WheelState[] _wheels = new WheelState[4];
    public WheelState[] Wheels => _wheels;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass = _centerOfMass;
        _frontLeftInitialRot = _frontLeftWheel.localRotation;
        _frontRightInitialRot = _frontRightWheel.localRotation;
        ComputeStaticWheelLoads();
        Debug.Log($"N: {_normalForce[0]:0} {_normalForce[2]:0}");
    }

    private void OnEnable()
    {
        _moveActionRef.action.Enable();
    }

    private void OnDisable()
    {
        _moveActionRef.action.Disable();
    }

    private void Update()
    {
        ReadInput();
        RotateFrontWheels();
    }

    private void FixedUpdate()
    {
        float wheelTorque = _engineTorque * Mathf.Max(0f, _throttleInput) * _gearRatio * _drivetrainEfficiency * 0.5f;
        float brake = Mathf.Max(0f, -_throttleInput);

        ApplyWheelForces(FrontLeft, _frontLeftWheel, 0f, brake, _frontLateralStiffness, _rollingResistance);
        ApplyWheelForces(FrontRight, _frontRightWheel, 0f, brake, _frontLateralStiffness, _rollingResistance);
        ApplyWheelForces(RearLeft, _rearLeftWheel, wheelTorque, brake, _rearLateralStiffness, _rollingResistance);
        ApplyWheelForces(RearRight, _rearRightWheel, wheelTorque, brake, _rearLateralStiffness, _rollingResistance);
    }

    private void ComputeStaticWheelLoads()
    {
        float totalWeight = _rb.mass * _gravity;
        float frontWeight = totalWeight * _frontAxleShare;
        float rearWeight = totalWeight * (1 - _frontAxleShare);

        _normalForce[FrontLeft] = frontWeight * 0.5f;
        _normalForce[FrontRight] = frontWeight * 0.5f;
        _normalForce[RearLeft] = rearWeight * 0.5f;
        _normalForce[RearRight] = rearWeight * 0.5f;
    }

    private void ReadInput()
    {
        Vector2 move = _moveActionRef.action.ReadValue<Vector2>();
        _steerInput = Mathf.Clamp(move.x, -1f, 1f);
        _throttleInput = Mathf.Clamp(move.y, -1f, 1f);
    }

    private void RotateFrontWheels()
    {
        Quaternion steer = Quaternion.Euler(0f, _maxSteerAngle * _steerInput, 0f);
        _frontLeftWheel.localRotation = _frontLeftInitialRot * steer;
        _frontRightWheel.localRotation = _frontRightInitialRot * steer;
    }

    private void ApplyWheelForces(int index, Transform wheel, float driveTorque, float brake, float lateralStiffness, float rollingResistance)
    {
        Vector3 position = wheel.position;
        Vector3 velocity = _rb.GetPointVelocity(position);

        float vLong = Vector3.Dot(velocity, wheel.forward);
        float vLat = Vector3.Dot(velocity, wheel.right);

        float fx = driveTorque / _wheelRadius;
        fx += -_rollingResistance * vLong;
        fx += -Mathf.Clamp(vLong, -1f, 1f) * _brakeForce * brake;
        float fy = -lateralStiffness * vLat;

        Vector2 force = Vector2.ClampMagnitude(new Vector2(fx, fy), _frictionCoefficent * _normalForce[index]);

        _rb.AddForceAtPosition(wheel.forward * force.x + wheel.right * force.y, position, ForceMode.Force);
        _wheels[index] = new WheelState { VLong = vLong, VLat = vLat, Fx = force.x, Fy = force.y };
    }
}
