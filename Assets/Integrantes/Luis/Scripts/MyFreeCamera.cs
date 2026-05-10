using UnityEngine;
using UnityEngine.InputSystem;

public class MyFreeCamera : MonoBehaviour
{
    public float movementSpeed = 1.5f;
    public float mouseSensitivity = 0.06f;

    private float _yaw;
    private float _pitch;
    private CharacterController _cc;
    private bool _skipFirstFrame = true;
    private float _verticalVelocity = 0f;

    void Start()
    {
        Vector3 e = transform.eulerAngles;
        _yaw   = e.y > 180f ? e.y - 360f : e.y;
        _pitch = e.x > 180f ? e.x - 360f : e.x;
        _cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Gravedad
        if (_cc.isGrounded)
            _verticalVelocity = -2f;
        else
            _verticalVelocity += Physics.gravity.y * Time.deltaTime;

        // Movimiento horizontal
        var kb = Keyboard.current;
        float x = kb != null ? (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f) : 0f;
        float z = kb != null ? (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f) : 0f;
        Vector3 move = transform.TransformDirection(new Vector3(x, 0f, z));
        move.y = 0f;
        if (move.sqrMagnitude > 1f) move.Normalize();
        move = move * movementSpeed + Vector3.up * _verticalVelocity;
        _cc.Move(move * Time.deltaTime);

        // Mirar
        Vector2 delta = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
        if (_skipFirstFrame) { delta = Vector2.zero; _skipFirstFrame = false; }

        _yaw   += delta.x * mouseSensitivity;
        _pitch  = Mathf.Clamp(_pitch - delta.y * mouseSensitivity, -80f, 80f);
        transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }
}