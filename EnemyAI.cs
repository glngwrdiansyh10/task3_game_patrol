using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;

    [Header("Detection")]
    public float chaseRange = 5f;

    [Header("Obstacle")]
    public LayerMask obstacleLayer;
    public float obstacleDistance = 1f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    private EnemyPatrol patrolScript;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        patrolScript = GetComponent<EnemyPatrol>();
    }

    void Update()
    {
        float distance =
            Vector2.Distance(transform.position, player.position);

        if (distance <= chaseRange)
        {
            patrolScript.enabled = false;

            moveDirection =
                (player.position - transform.position).normalized;

            AvoidObstacle();
        }
        else
        {
            patrolScript.enabled = true;
        }
    }

    void FixedUpdate()
    {
        if (!patrolScript.enabled)
        {
            rb.velocity = moveDirection * 4f;
        }
    }

    void AvoidObstacle()
    {
        RaycastHit2D hit =
            Physics2D.Raycast(
                transform.position,
                moveDirection,
                obstacleDistance,
                obstacleLayer
            );

        if (hit.collider != null)
        {
            Vector2 rightDir =
                Quaternion.Euler(0, 0, 90) * moveDirection;

            moveDirection = rightDir;
        }
    }
}