using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    private Vector3 target;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        target = pointA.position; 
    }

    void Update()
    {
        // Gerak otomatis ke target
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // Jika sampai di target, tukar ke titik satunya
        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            target = (target == pointA.position) ? pointB.position : pointA.position;
        }

        // Sudut objek sesuai: Menghadap ke arah target jalan
        sprite.flipX = (target.x < transform.position.x);
    }
}