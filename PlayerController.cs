using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Input dari keyboard
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Gerakkan player
        Vector2 moveInput = new Vector2(moveX, moveY).normalized;
        rb.velocity = moveInput * speed;

        // Sudut objek sesuai: Menghadap ke arah input
        if (moveX > 0) sprite.flipX = false;      // Hadap Kanan
        else if (moveX < 0) sprite.flipX = true;  // Hadap Kiri
    }
}