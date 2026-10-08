using UnityEngine;

public class TrajectoryRenderer : MonoBehaviour
{
    [Header("Отрисовка")]
    [SerializeField] private int _pointsCount = 50;
    [SerializeField] private float _widthLine = 0.02f;

    [Header("Физика воздуха")]
    [SerializeField] private float _mass = 1f;              // кг
    [SerializeField] private float _radius = 0.1f;           // м
    [SerializeField] private float _dragCoefficient = 0.47f; // сфера
    [SerializeField] private float _airDensity = 1.225f;     // кг/м^3
    [SerializeField] private Vector3 _wind = Vector3.zero;   // м/с

    private float _area; // π r²
    private LineRenderer _line;

    private void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.useWorldSpace = true;
        _line.startWidth = _widthLine;
        _line.material = new Material(Shader.Find("Sprites/Default"));
    }

    // Обрезаем превью по первому столкновению, чтобы дуга не «протыкала» землю/стены
    public void DrawWithAirEulerClipped(Vector3 startPosition, Vector3 startVelocity, float projectileRadius, float projectileMass)
    {
        float dt = Time.fixedDeltaTime;
        Vector3 p = startPosition;
        Vector3 v = startVelocity;
        int count = 0;
        _area = Mathf.PI * projectileRadius * projectileRadius;

        for (int i = 0; i < _pointsCount; i++)
        {
            Vector3 vRel = v - _wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f
                ? (-0.5f * _airDensity * _dragCoefficient * _area * speed) * vRel
                : Vector3.zero;
            Vector3 a = Physics.gravity + drag / projectileMass;
            Vector3 nextV = v + a * dt;
            Vector3 nextP = p + nextV * dt;

            if (Physics.SphereCast(p, projectileRadius, (nextP - p).normalized,
                    out RaycastHit hit, (nextP - p).magnitude) && !hit.transform.gameObject.CompareTag("Projectile"))
            {
                _line.SetPosition(count++, hit.point);
                break;
            }

            _line.SetPosition(count++, p);
            p = nextP;
            v = nextV;
        }

        _line.positionCount = count;
    }
}
