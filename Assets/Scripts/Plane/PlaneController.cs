using UnityEngine;
using UnityEngine.InputSystem;

namespace Plane
{
    public sealed class PlaneController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference _pitch;
        [SerializeField] private InputActionReference _roll;
        [SerializeField] private InputActionReference _yaw;
        [SerializeField] private InputActionReference _throttle;

        [Header("Body")]
        [SerializeField] private Rigidbody _body;
        [SerializeField] private Vector3 _centerOfMass = Vector3.zero;
        [SerializeField] private Vector3 _inertiaTensor = new Vector3(2000f, 2500f, 1500f);

        [Header("Modules")]
        [SerializeField] private AeroSurface _leftWing;
        [SerializeField] private AeroSurface _rightWing;
        [SerializeField] private AeroSurface _elevator;
        [SerializeField] private AeroSurface _rudder;
        [SerializeField] private PlaneEngine _engine;

        [SerializeField] private float _throttleRate = 0.5f;

        private float _throttleLevel;
        private float ThrottleLevel => _throttleLevel;

        private void Awake()
        {
            _body.centerOfMass = _centerOfMass;
            _body.inertiaTensor = _inertiaTensor;
            _body.inertiaTensorRotation = Quaternion.identity;
        }

        private void OnEnable()
        {
            _pitch.action.Enable();
            _roll.action.Enable();
            _yaw.action.Enable();
            _throttle.action.Enable();
        }

        private void OnDisable()
        {
            _pitch.action.Disable();
            _roll.action.Disable();
            _yaw.action.Disable();
            _throttle.action.Disable();
        }

        private void FixedUpdate()
        {
            float pitch = _pitch.action.ReadValue<float>();
            float roll = _roll.action.ReadValue<float>();
            float yaw = _yaw.action.ReadValue<float>();

            _elevator.Deflection = -pitch;
            _leftWing.Deflection = roll;
            _rightWing.Deflection = -roll;
            _rudder.Deflection = yaw;

            _throttleLevel = Mathf.Clamp01(_throttleLevel + _throttle.action.ReadValue<float>() * _throttleRate * Time.fixedDeltaTime);
            _engine.Throttle = _throttleLevel;
        }
    }
}
