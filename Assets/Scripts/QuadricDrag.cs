using Unity.Mathematics;
using UnityEngine;

public class QuadricDrag : MonoBehaviour
{
    private float _mass = 1f;
    private float _radius = 0.1f;
    private float _dragCoefficient;
    private float _airDensity = 1.225f;
    private Vector3 _wind = Vector3.zero;
    private Rigidbody _rigidbody;
    private float _area;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _area = math.PI * _radius * _radius;
    }

    private void FixedUpdate()
    {
        Vector3 vRel = _rigidbody.linearVelocity - _wind;
        float speed = vRel.magnitude;

        if (speed < 1e-6f) return;
        Vector3 drag = -0.5f * _airDensity * _dragCoefficient * _area * speed * vRel;
        _rigidbody.AddForce(drag, ForceMode.Force);
    }
}
