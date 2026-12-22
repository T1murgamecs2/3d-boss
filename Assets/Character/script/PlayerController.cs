using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Animator _animator;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private Transform _playerCamera; // Камера для обзора мышей

    [Header("Настройки движения")]
    [SerializeField] private float _walkSpeed = 2f;
    [SerializeField] private float _runSpeed = 5f;
    [SerializeField] private float _smoothForce = 8f;

    [Header("Настройки мыши (CS Style)")]
    [SerializeField] private float _mouseSensitivity = 2f;
    private float _xRotation = 0f;

    private Vector3 _currentDirection;
    private Vector3 _targetDirection;
    private bool _isRunning;

    void Start()
    {
        // Автоматически находим Rigidbody, если не задан в инспекторе
        if (_rb == null) _rb = GetComponent<Rigidbody>();

        // Автоматически находим Animator (даже если он на дочернем объекте модели)
        if (_animator == null) _animator = GetComponentInChildren<Animator>();

        // Замораживаем вращение физики от внешних сил
        _rb.freezeRotation = true;

        // Блокируем курсор в центре экрана
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // --- 1. Вращение камеры и персонажа (мышь) ---
        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

        if (_playerCamera != null)
        {
            _playerCamera.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        }

        transform.Rotate(Vector3.up * mouseX);


        // --- 2. Ввод движения (WASD) ---
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.W)) moveZ = 1f;  // Вперед
        if (Input.GetKey(KeyCode.S)) moveZ = -1f; // Назад
        if (Input.GetKey(KeyCode.A)) moveX = -1f; // Влево
        if (Input.GetKey(KeyCode.D)) moveX = 1f;  // Вправо

        _isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // Нормализуем вектор направления для физики
        _targetDirection = new Vector3(moveX, 0f, moveZ).normalized;

        SmoothDirection();
        DoAnim(moveX, moveZ);

        // Управление курсором (Escape для освобождения, клик для возврата)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void FixedUpdate()
    {
        // --- 3. Физическое перемещение через Rigidbody ---
        DoMove();
    }

    void SmoothDirection()
    {
        // Плавное нарастание хода
        _currentDirection = Vector3.Lerp(_currentDirection, _targetDirection, Time.deltaTime * _smoothForce);
    }

    void DoMove()
    {
        float currentSpeed = _isRunning ? _runSpeed : _walkSpeed;

        // Если идем назад, снижаем скорость
        if (_currentDirection.z < 0)
        {
            currentSpeed *= 0.5f;
        }

        // Переводим локальное направление в мировое
        Vector3 worldMoveDir = transform.TransformDirection(_currentDirection);

        Vector3 targetVelocity = worldMoveDir * currentSpeed;
        targetVelocity.y = _rb.linearVelocity.y;

        _rb.linearVelocity = targetVelocity;
    }

    void DoAnim(float moveX, float moveZ)
    {
        if (_animator == null) return;

        float targetSpeed = 0f;
        float targetStrafe = 0f;

        // Ось Speed (W / S)
        if (moveZ > 0)
        {
            // Если зажат Shift, передаем строго 1.78f под твой Blend Tree
            targetSpeed = _isRunning ? 1.78f : 1f;
        }
        else if (moveZ < 0)
        {
            targetSpeed = -1f; // Назад
        }

        // Ось Strafe (A / D)
        if (moveX != 0 && moveZ == 0)
        {
            targetStrafe = moveX > 0 ? 1f : -1f; // Вправо / Влево
        }

        // Плавное сглаживание переходов между анимациями
        float currentSpeed = _animator.GetFloat("Speed");
        float currentStrafe = _animator.GetFloat("Strafe");

        float smoothedSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, Time.deltaTime * 10f);
        float smoothedStrafe = Mathf.MoveTowards(currentStrafe, targetStrafe, Time.deltaTime * 10f);

        // Передаем в Animator
        _animator.SetFloat("Speed", smoothedSpeed);
        _animator.SetFloat("Strafe", smoothedStrafe);
    }
}