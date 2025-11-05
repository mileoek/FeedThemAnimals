using UnityEngine;
using UnityEngine.AI;

public class LeftoverMovement : MonoBehaviour
{
    public GameObject targetA;
    public GameObject targetB;
    private float distanceA;
    private float distanceB;
    private Transform destination;
    private NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
if (!agent.isOnNavMesh)
{
    Debug.LogWarning($"{name} spawned off NavMesh, repositioning...");
     NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 1.0f, NavMesh.AllAreas))
        {
            Debug.Log($"{name} IS on NavMesh (distance: {Vector3.Distance(transform.position, hit.position)} units)");
        }
        else
        {
            Debug.LogWarning($"{name} is NOT on NavMesh!");
        }
    if (NavMesh.SamplePosition(transform.position, out hit, 2f, NavMesh.AllAreas))
       { transform.position = hit.position;}
}

        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
agent.avoidancePriority = 50; // optional tweak
agent.radius = 0.1f; // make them physically smaller
        agent.baseOffset = 0f;
        agent.acceleration = 20.0f;
        agent.angularSpeed = 120.0f;
agent.speed = 12.0f;
        distanceA = Vector3.Distance(transform.position, targetA.transform.position);
        distanceB = Vector3.Distance(transform.position, targetB.transform.position);
        if (distanceA > distanceB)
        {
            destination = targetB.transform;
        }
        else
        {
            destination = targetA.transform;
        }
        agent.SetDestination(destination.position);
        if (agent == null)
    Debug.LogError(name + " has no NavMeshAgent!");

if (destination == null)
    Debug.LogError(name + " has no destination!");

        if (!agent.hasPath)
            Debug.LogWarning(name + " failed to find a path to " + destination.name);
    agent.speed = 12.0f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "LeftoverDestroyer")
        {
            Destroy(gameObject);

        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
