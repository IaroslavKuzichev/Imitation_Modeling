using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CannonController : MonoBehaviour
{
    [SerializeField] private Transform _muzzle;
    [SerializeField] private TrajectoryRenderer _trajectoryRenderer;
    [SerializeField] private GameObject _projectile;

    [SerializeField] private float _launchSpeed = 40f;

    [SerializeField] private float _mass = 1f;
    [SerializeField] private float _radius = 0.1f;

    private void Awake()
    {
        if (_trajectoryRenderer == null)
            _trajectoryRenderer = GetComponent<TrajectoryRenderer>();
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
            Fire();
    }

    private void Fire()
    {
        if (_projectile == null || _muzzle == null) return;

        Vector3 initialVelocity = _muzzle.forward * _launchSpeed;

        GameObject shell = Instantiate(_projectile, _muzzle.position, Quaternion.identity);
        shell.GetComponent<Rigidbody>().AddForce(initialVelocity, ForceMode.Force);
    }

    private void UpdateTrajectory()
    {
        if (_muzzle == null || _trajectoryRenderer == null) return;

        Vector3 initialVelocity = _muzzle.forward * _launchSpeed;
        _trajectoryRenderer.DrawVacuum(_muzzle.position, initialVelocity);
    }
}
