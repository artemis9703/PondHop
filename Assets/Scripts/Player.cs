using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System;
using Mono.Cecil;

public class Player : MonoBehaviour
{
    public static int health = 100;
    public int playerIndex = 1;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public Image healthImage;
    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    public int enemyLives = 1;
    public SpriteRenderer enemySprite;
    public GameObject enemy;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Time.timeScale = 1;
        health = 100;
        enemySprite = enemy.transform.Find("ActualEnemy").GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        
        if(playerIndex == 1)
        {
            moveInput = Input.GetAxis("HorizontalFrog");
        }else if(playerIndex == 2)
        {
            moveInput = Input.GetAxis("HorizontalDuck");
        }
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && playerIndex == 1)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        } else if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded && playerIndex == 2)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        if (moveInput != 0)
        {
            spriteRenderer.flipX = moveInput < 0;
        }
        SetAnimation(moveInput);
        healthImage.fillAmount = health / 100f;
        if(transform.position.y < -20)
        {
            Die();
        }
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            
            if(moveInput == 0)
            {
                if(playerIndex == 1)
                {
                    animator.Play("Frog_Idle");
                } else
                {
                    animator.Play("Duck_Idle");
                }
            }
            else
            {
                if(playerIndex == 1){
                    animator.Play("Frog_Run");
                }
                else
                {
                    animator.Play("Duck_Run");
                }
            }
        }
        else
        {
            if(rb.linearVelocityY > 0)
            {
                if(playerIndex == 1)
                {
                    animator.Play("Frog_Jump");
                }
                else
                {
                    animator.Play("Duck_Jump");
                }
            }
            else
            {
                if(playerIndex == 1)
                {
                    animator.Play("Frog_Idle");
                } else
                {
                    animator.Play("Duck_Idle");
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                if(enemy.transform.position.y + 0.3f < transform.position.y)
                {
                    if(enemyLives == 1)
                    {
                        enemyLives = 0;
                        StartCoroutine(BlinkRed());
                        return;
                    } else if(enemyLives == 0)
                    {
                        Destroy(enemy.gameObject);
                        return;
                    }
                }
            }
            health -= 25;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            StartCoroutine(BlinkRed());
            if(health <= 0)
            {
                Die();
            }
        }
    }

    private IEnumerator BlinkRed()
    {
        if(enemy.transform.position.y + 0.3f < transform.position.y)
        {
            enemySprite.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            enemySprite.color = Color.white;
        } else{
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
        }
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
