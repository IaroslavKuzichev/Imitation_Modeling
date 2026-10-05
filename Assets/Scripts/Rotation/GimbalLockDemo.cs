using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class GimbalLockDemo : MonoBehaviour
{
    [SerializeField] private Transform _eulerArrow;
    [SerializeField] private Transform _zhizha;
    [SerializeField, Min(1f)] private float _degreesPerSecond = 45f;

    // Update is called once per frame
    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb is null || !kb.wKey.isPressed) return;
        float step = _degreesPerSecond * Time.deltaTime;
        Vector3 euler = _eulerArrow.eulerAngles;
        euler.x += step;
        _eulerArrow.eulerAngles = euler;
        Vector3 rot = new Vector3(step, 0, 0);
        _zhizha.Rotate(rot);
    }
}
