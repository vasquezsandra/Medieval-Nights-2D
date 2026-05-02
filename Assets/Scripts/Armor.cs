using System;
using UnityEngine;

public class Armor : MonoBehaviour
{
    private Rigidbody2D rb;
    public float moveSpeed = 1f;
    private bool isGrounded;
    private Player player;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(moveSpeed * -1, rb.linearVelocity.y);
        }

    }
    /**
     * Checks for collision with the ground, walls, and player. If it collides with the ground, 
     * it sets isGrounded to true. If it collides with a wall, it reverses the moveSpeed. 
     * If it collides with the player, it calls the PowerUp method on the player and destroys 
     * the armor object.
     */
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

        }

        if (collision.gameObject.CompareTag("Wall"))
        {
            moveSpeed *= -1;//Moves in the opposite direction when it hits a wall
           
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            Player player = collision.gameObject.GetComponentInParent<Player>();

            if (player != null)
            {
                player.PowerUp();
                Destroy(gameObject);
            }
        }
    }

    
    
}

    
