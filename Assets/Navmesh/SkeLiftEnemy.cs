using UnityEngine;
using UnityEngine.AI;

public class SkyLiftEnemy : MonoBehaviour
{
    [Header("Настройки подъёма")]
    public float liftSpeed = 5f;          // Скорость движения вверх
    public float maxHeight = 25f;         // Максимальная высота (лимит «в небо»)
    public LayerMask playerLayer;         // Слой игрока (или оставь пустым — сработает по CharacterController)

    [Header("Проверка, что игрок сверху")]
    public float topCheckHeight = 1.5f;   // Насколько высоко над верхом объекта ищем игрока
    public float topRadiusScale = 0.85f;  // Ширина зоны проверки сверху

    private NavMeshAgent agent;
    private Collider col;
    private float startY;
    private bool isLifting;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        col = GetComponent<Collider>();
        startY = transform.position.y;
    }

    private void Update()
    {
        bool playerOnTop = IsPlayerStandingOnTop();

        if (playerOnTop && transform.position.y < startY + maxHeight)
        {
            StartLift();
            transform.position += Vector3.up * (liftSpeed * Time.deltaTime);
        }
        else
        {
            StopLift();
        }
    }

    private bool IsPlayerStandingOnTop()
    {
        Bounds bounds = col != null
            ? col.bounds
            : new Bounds(transform.position, Vector3.one);

        Vector3 checkCenter = new Vector3(
            bounds.center.x,
            bounds.max.y + topCheckHeight * 0.5f,
            bounds.center.z
        );

        Vector3 halfExtents = new Vector3(
            bounds.extents.x * topRadiusScale,
            topCheckHeight * 0.5f,
            bounds.extents.z * topRadiusScale
        );

        Collider[] hits = Physics.OverlapBox(checkCenter, halfExtents, Quaternion.identity);
        foreach (Collider hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            // Проверяем, что это игрок (по CharacterController или по выбранному Player Layer)
            bool isController = hit.GetComponent<CharacterController>() != null;
            bool matchesLayer = playerLayer.value != 0 &&
                                ((playerLayer.value & (1 << hit.gameObject.layer)) != 0);

            if (isController || matchesLayer)
            {
                return true;
            }
        }

        return false;
    }

    private void StartLift()
    {
        if (isLifting) return;
        isLifting = true;

        if (agent != null)
        {
            agent.enabled = false;
        }
    }

    private void StopLift()
    {
        if (!isLifting) return;
        isLifting = false;

        if (agent != null)
        {
            agent.enabled = true;
            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Collider c = col != null ? col : GetComponent<Collider>();
        Bounds b = c != null ? c.bounds : new Bounds(transform.position, Vector3.one);

        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3(b.center.x, b.max.y + topCheckHeight * 0.5f, b.center.z);
        Vector3 size = new Vector3(b.size.x * topRadiusScale, topCheckHeight, b.size.z * topRadiusScale);
        Gizmos.DrawWireCube(center, size);
    }
}
