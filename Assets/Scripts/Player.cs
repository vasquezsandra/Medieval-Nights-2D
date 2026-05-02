using Cinemachine;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class Player : MonoBehaviour
{
    public float playerSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private bool isGrounded;
    private Animator animator;
    private bool isDead;
    public CinemachineVirtualCamera vcam;

    private UIStats ui;
    private bool isPoweredUp;
    private float powerUpCooldown = 0f;

    public GameObject endPanel;
    public GameObject statPanel;

    public bool horseActivated = false;
    private int damagedEnemies = 0;
    private float horseTimer = 0f;
    public float horseDuration = 7f;
    private float horseCooldownTimer = 0f;
    public float horseCooldown = 5f;
    public Slider horseSlider;
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        horseSlider = FindObjectOfType<Slider>();
        horseSlider.minValue = 0f;
        horseSlider.maxValue = 1f;
        horseSlider.value = 1f;
        ui = FindObjectOfType<UIStats>();
        if (ui != null)
            ui.UpdateAll();
    }

    void Update()
    {
        if (isDead) return;
        if (horseActivated)
        {
            horseTimer += Time.deltaTime;

            horseSlider.value = 1f - (horseTimer / horseDuration);

            if (horseTimer >= horseDuration)
            {
                horseActivated = false;
                horseTimer = 0f;
                horseCooldownTimer = horseCooldown;
            }
        }
        else if (horseCooldownTimer > 0f)
        {
            horseCooldownTimer -= Time.deltaTime;

            horseSlider.value = 1f - (horseCooldownTimer / horseCooldown);
        }
        else
        {
            horseSlider.value = 1f;
        }
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * playerSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (powerUpCooldown > 0)
            powerUpCooldown -= Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.LeftShift) && !horseActivated && horseCooldownTimer <= 0f)
        {
            horseActivated = true;
        }

        SetAnimation(moveInput);

    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    /**
     * Sets the player's animation based on their current state (idle, running, jumping, powered up, horse ability).
     * Also handles flipping the sprite based on movement direction and updating the horse ability timer and slider.
     */
    private void SetAnimation(float moveInput)
    {
        if (moveInput < 0) sprite.flipX = true;
        else if (moveInput > 0) sprite.flipX = false;
        if (horseActivated)
        {
            horseTimer += Time.deltaTime;
            horseSlider.value = 1f - (horseTimer / horseDuration);
            Debug.Log("Horse timer: " + horseTimer);    
            animator.Play(isGrounded ? (moveInput == 0 ? "player_horse" : "playerhorse_walk") : "playerhorse_jump");

            if (horseTimer >= horseDuration)
            {
                horseActivated = false;
                horseTimer = 0f;
                horseCooldownTimer = horseCooldown;
            }
        }

        else if (isGrounded)
        {
            animator.Play(isPoweredUp ? (moveInput == 0 ? "PowerUp_Idle" : "PowerUp_Running")
                                       : (moveInput == 0 ? "Player_Idle" : "Player_Running"));
        }
        else
        {
            animator.Play(isPoweredUp ? "PowerUp_Jump" : "Player_Jump");
        }
    }
    /**
     * Handles collisions with enemies. If the player is powered up or has the horse ability active, 
     * they will destroy the enemy. Otherwise, the player dies and the game handles lives and potential game over.
     */
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemies")) return;
        
        Debug.Log("Enemies destroyed: " + damagedEnemies);
        foreach (ContactPoint2D contact in collision.contacts)
        {
            
            if (horseActivated)
            {
               
                damagedEnemies++;
                if(damagedEnemies ==3)
                {
                    horseActivated = false;
                    damagedEnemies = 0;
                    horseCooldownTimer = horseCooldown;
                }
                Destroy(collision.gameObject);
                return;
            }
                if (isPoweredUp)
                {
                    isPoweredUp = false;
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 5);
                    
                    Destroy(collision.gameObject);
                    return;
                }


                // Player dies
                isDead = true;
                vcam.Follow = null;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 13);
                animator.Play("Player_Die");
                GetComponent<Collider2D>().enabled = false;

                GameManager.Instance.livesTotal--;

                if (GameManager.Instance.livesTotal <= 0)
                {
                    // True game over
                    StartCoroutine(GameOverDelay());
                }
                else
                {
                    // Restart level while keeping stats
                    StartCoroutine(RestartLevelDelay());
                }

                if (ui != null)
                    ui.UpdateAll();

                return;
           
        }
    }
    public void PowerUp()
    {
        isPoweredUp = true;
    }


    private IEnumerator GameOverDelay()
    {
        yield return new WaitForSeconds(2.3f);
        GameManager.Instance.ResetStats();
        GameManager.Instance.GameOver();
    }

    private IEnumerator RestartLevelDelay()
    {
        yield return new WaitForSeconds(2.3f);
        GameManager.Instance.RestartGame();
    }
}