using UnityEngine;

public class Dead : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private Animator _animator;
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private MonoBehaviour[] _scriptsToDisable; // Сюда можно перетащить PlayerController

    private bool _isDead = false;

    void Start()
    {
        // Автоматически ищем Animator, если забыли привязать
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
            if (_animator == null)
            {
                _animator = GetComponentInChildren<Animator>();
            }
        }

        // Автоматически ищем Rigidbody
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody>();
        }
    }

    void Update()
    {
        // По нажатию на клавишу M запускаем смерть
        if (Input.GetKeyDown(KeyCode.M) && !_isDead)
        {
            TriggerDeath();
        }
    }

    public void TriggerDeath()
    {
        if (_isDead) return;
        _isDead = true;

        // 1. Запускаем анимацию смерти
        if (_animator != null)
        {
            _animator.SetTrigger("Death");
            Debug.Log("Триггер Death отправлен в Animator!");
        }
        else
        {
            Debug.LogWarning("Animator не найден на персонаже!");
        }

        // 2. Отключаем физику (чтобы персонаж не висел в воздухе и не скользил)
        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.isKinematic = true;
        }

        // 3. Отключаем скрипты управления (например, PlayerController) с защитой от пустых ячеек
        if (_scriptsToDisable != null)
        {
            foreach (var script in _scriptsToDisable)
            {
                if (script != null)
                {
                    script.enabled = false;
                }
            }
        }

        // 4. Возвращаем курсор мыши
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Персонаж мертв. Управление полностью заблокировано!");
    }
}