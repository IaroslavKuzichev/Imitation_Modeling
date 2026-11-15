using UnityEngine;

namespace Plane
{
    public sealed class AeroSurface : MonoBehaviour
    {
        [SerializeField] private Rigidbody _body;

        [Header("Геометрия")]
        [SerializeField, Min(0f)] private float _area = 8f; // S, м²

        [Header("Профиль")]
        [SerializeField] private float _liftSlope = 5f;      // dCL/dα, 1/рад
        [SerializeField] private float _zeroLiftAoa = -3f;   // °, α при CL = 0

        private void FixedUpdate()
        {
            Vector3 position = transform.position;
            Vector3 velocity = _body.GetPointVelocity(position);
            float speed = velocity.magnitude;
            if (speed < 0.5f) return;

            Vector3 flowDir = velocity / speed;
            Vector3 liftAxis = Vector3.Cross(flowDir, transform.right);
            if (liftAxis.sqrMagnitude < 1e-6f) return;
            liftAxis.Normalize();

            float aoa = AeroMath.AngleOfAttack(transform.InverseTransformDirection(velocity));
            float alpha = aoa - _zeroLiftAoa * Mathf.Deg2Rad;

            float cl = _liftSlope * alpha;
            float qS = AeroMath.DynamicPressure(speed) * _area;
            _body.AddForceAtPosition(liftAxis * (qS * cl), position, ForceMode.Force);
        }
    }
}