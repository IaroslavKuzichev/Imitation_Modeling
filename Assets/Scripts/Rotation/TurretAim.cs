using UnityEngine;

namespace SimulationCourse
{
    public sealed class TurretAim : MonoBehaviour
    {
        [SerializeField] private Transform yawBase;
        [SerializeField] private Transform barrelPivot;
        [SerializeField] private Transform target;

        [SerializeField, Min(1f)] private float yawSpeed = 90f;
        [SerializeField, Min(1f)] private float pitchSpeed = 60f;
        [SerializeField, Range(-30f, 0f)] private float minElevation = -10f;
        [SerializeField, Range(0f, 85f)] private float maxElevation = 70f;

        private float _elevation;

        private void Awake()
        {
            if (yawBase == null || barrelPivot == null || target == null)
            {
                Debug.LogError("Назначьте yawBase, barrelPivot и target.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            Vector3 toTarget = target.position - yawBase.position;

            // 1. Рыскание: только горизонтальная проекция направления.
            Vector3 flat = Vector3.ProjectOnPlane(toTarget, Vector3.up);
            if (flat.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredYaw = Quaternion.LookRotation(flat, Vector3.up);
                yawBase.rotation = Quaternion.RotateTowards(
                    yawBase.rotation, desiredYaw, yawSpeed * Time.deltaTime);
            }

            // 2. Тангаж: угол цели в локальной системе основания.
            Vector3 local = yawBase.InverseTransformDirection(
                target.position - barrelPivot.position);
            float horizontal = new Vector2(local.x, local.z).magnitude;
            float desiredElevation = Mathf.Atan2(local.y, horizontal) * Mathf.Rad2Deg;
            desiredElevation = Mathf.Clamp(desiredElevation, minElevation, maxElevation);

            _elevation = Mathf.MoveTowards(
                _elevation, desiredElevation, pitchSpeed * Time.deltaTime);
            // Положительный поворот вокруг X опускает ствол, поэтому минус.
            barrelPivot.localRotation = Quaternion.AngleAxis(-_elevation, Vector3.right);

            Debug.DrawLine(barrelPivot.position, target.position, Color.yellow);
            Debug.DrawRay(barrelPivot.position, barrelPivot.forward * 3f, Color.cyan);
        }
    }
}