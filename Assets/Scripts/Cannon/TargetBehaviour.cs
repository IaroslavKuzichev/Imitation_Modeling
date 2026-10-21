using UnityEngine;

public class TargetBehaviour : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _targetAmplitude = 2f;
    private float _targetSpeed;
    private float _totalMove = 0f;
    private bool _movingRight = true;
    private Rigidbody _rb;
    private QuadraticDrag _drag;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _drag = GetComponent<QuadraticDrag>();
    }

    private void Start()
    {
        float _mass = Random.Range(0.1f, 2f);
        float _radius = Random.Range(0.75f, 2f);
        _targetSpeed = Random.Range(0.25f, 1f);
        _drag.SetPhysicalParams(_mass, _radius, 0.47f, 1.225f, Vector3.zero, Vector3.zero);
        _rb.useGravity = false;
        transform.localScale = new Vector3(_radius, 0.1f, _radius);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            _rb.useGravity = true;
            _targetSpeed = 0f;
            CannonController.HitCount += 1;
            Debug.Log($"Кол-во попаданий {CannonController.HitCount}");
        }
    }

    private void Update()
    {
        if (_targetSpeed == 0f) return;
        float _moveSign = _movingRight ? 1f : -1f;
        Vector3 _moveDirection = _moveSign * transform.right * _targetSpeed * 0.01f;
        transform.Translate(_moveDirection);
        _totalMove += _moveDirection.x;
        if (Mathf.Abs(_totalMove) >= _targetAmplitude)
        {
            _movingRight = !_movingRight;
            _totalMove = 0f;
        }
    }
}
