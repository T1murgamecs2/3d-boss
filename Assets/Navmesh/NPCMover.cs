using UnityEngine;
using UnityEngine.AI;

public class NPCMover : MonoBehaviour
{
    public Transform target;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (agent == null || target == null) return;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
        }
    }
}
