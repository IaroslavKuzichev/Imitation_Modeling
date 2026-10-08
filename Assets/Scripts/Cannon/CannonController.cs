using UnityEngine;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    [SerializeField] private Transform _muzzle;
    [SerializeField] private TrajectoryRenderer _trajectoryRenderer;
    [SerializeField] private GameObject _projectile;

    [SerializeField] private float _launchSpeed = 40f;

    private float _mass = 1f;
    private float _radius = 0.1f;
    private float _dragCoefficient = 0.47f;
    private float _airDensity = 1.225f;
    private Vector3 _wind = Vector3.zero;
    public static int HitCount;

    private void Awake()
    {
        if (_trajectoryRenderer == null)
            _trajectoryRenderer = GetComponent<TrajectoryRenderer>();
    }

    private void Start()
    {
        UpdateTrajectory();
    }

    private void Update()
    {
        HandleKeyboardInput();
        UpdateTrajectory();
    }

    private void HandleKeyboardInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            Vector3 initialVelocity = _muzzle.forward * _launchSpeed;
            Fire(initialVelocity);
            _mass = Random.Range(0.2f, 1f);
            _radius = Random.Range(0.35f, 0.5f);
        }
    }

    private void Fire(Vector3 initialVelocity)
    {
        if (_projectile == null) return;

        GameObject core = Instantiate(_projectile, _muzzle.position, Quaternion.identity);
        core.transform.localScale = new Vector3(_radius, _radius, _radius);
        var drag = core.GetComponent<QuadraticDrag>();
        drag.SetPhysicalParams(_mass, _radius, _dragCoefficient, _airDensity, _wind, initialVelocity);
    }

    private void UpdateTrajectory()
    {
        if (_muzzle == null || _trajectoryRenderer == null) return;

        Vector3 initialVelocity = _muzzle.forward * _launchSpeed;
        _trajectoryRenderer.DrawWithAirEulerClipped(_muzzle.position, initialVelocity, _radius, _mass);
    }
}
