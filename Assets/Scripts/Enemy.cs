using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 2f;
    public Transform[] points;
    private int i;
    private SpriteRenderer spriteRenderer;
 
    private bool isDead;
    public Transform stepCheck;
    public float isSteppedRadius = 0.5f;
    public LayerMask playerLayer;

    private  UIStats ui;
    public int scoreValue = 100;
  
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        ui = FindObjectOfType<UIStats>();
        

    }

    void Update()
    {
        if (isDead) return;  
        if (Vector2.Distance(transform.position, points[i].position) < 0.25f)
        {
            i++;
            if(i == points.Length)
            {
                i = 0;
            }
        }
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
        spriteRenderer.flipX = (transform.position.x - points[i].position.x) < 0; 
        
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (Physics2D.OverlapCircle(stepCheck.position, isSteppedRadius, playerLayer))
        {
            OnStepped();
            
            
        }
    }
    /**
     * When the enemy is stepped on, it adds to the score, updates the UI, sets isDead to 
     * true, stops the movement, disables the collider, plays the death animation, and destroys 
     * the game object after 1 second.
     */
    private void OnStepped()
    {
        GameManager.Instance.scoreTotal+=100;
        ui.UpdateAll();
        isDead = true;
        speed = 0f;
        rb.simulated = false;       
        GetComponent<Collider2D>().enabled = false;

        GetComponent<Animator>().Play("Mushroom_Over");
        GetComponent<Animator>().Play("Gnome_crushed");
        GetComponent<Animator>().Play("Crawler_die");
        GetComponent<Animator>().Play("Troll_die");

        Destroy(gameObject, 1f);
    }
   
}
