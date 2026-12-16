
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    public Transform player;
    public float updateRate = 0.2f;

    [Header("Rotation")]
    public float rotationSpeed = 8f;

    private NavMeshAgent agent;
    private float timer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;

        FindPlayer();
    }

    void FindPlayer()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;

            Debug.Log("Enemy found player: " + player.name);
        }
        else
        {
            Debug.LogError("Could not find spawned Player!");
        }
    }

    void Update()
    {
        if (player == null || agent == null)
            return;

        timer += Time.deltaTime;

        if (timer >= updateRate)
        {
            agent.SetDestination(player.position);
            timer = 0f;

            Debug.Log("Target position: " + player.position);
        }

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        Debug.DrawLine(
            transform.position,
            player.position,
            Color.green
        );
    }
}
