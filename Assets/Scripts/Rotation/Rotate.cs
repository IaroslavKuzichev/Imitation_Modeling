using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Rotate : MonoBehaviour
{
    [SerializeField] private Transform _pitchThenYaw;
    [SerializeField] private Transform _yawThenPitch;
    [SerializeField, Range(0f, 180f)] private float _angle = 90f;
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.digit1Key.wasPressedThisFrame) Apply();
        if (keyboard.digit0Key.wasPressedThisFrame) ResetBoth();
        if (keyboard.digit3Key.wasPressedThisFrame) CheckUnityEulerOrder();
    }

    private void Apply()
    {
        Quaternion pitch = Quaternion.AngleAxis(_angle, Vector3.right);
        Quaternion yaw = Quaternion.AngleAxis(_angle, Vector3.up);

        _pitchThenYaw.rotation = pitch * yaw;
        _yawThenPitch.rotation = yaw * pitch;
    }

    private void ResetBoth()
    {
        _pitchThenYaw.rotation = Quaternion.identity;
        _yawThenPitch.rotation *= Quaternion.identity;
    }

    private void CheckUnityEulerOrder()
    {
        Vector3 euler = new Vector3(30f, 45f, 60f);

    }
}
