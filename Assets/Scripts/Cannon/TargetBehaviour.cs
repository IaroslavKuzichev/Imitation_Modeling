using UnityEngine;

public class TargetBehaviour : MonoBehaviour
{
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
        float _radius = Random.Range(0.5f, 2f);
        _drag.SetPhysicalParams(_mass, _radius, 0.47f, 1.225f, Vector3.zero, Vector3.zero);
        _rb.useGravity = false;
        transform.localScale = new Vector3(_radius, 0.1f, _radius);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            _rb.useGravity = true;
            CannonController.HitCount += 1;
            Debug.Log($"Кол-во попаданий {CannonController.HitCount}");
        }
    }
}
