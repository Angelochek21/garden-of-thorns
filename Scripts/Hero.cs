using UnityEngine;

public class Hero : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Настройки анимации")]
    [SerializeField] private Sprite idleSprite;   
    [SerializeField] private Sprite walkSprite1;  
    [SerializeField] private Sprite walkSprite2;  
    [SerializeField] private float animationSpeed = 0.15f; 

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private bool isGrounded;

    
    private bool isBouncing = false;

  
    private float animationTimer = 0f;
    private bool isFrameOne = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        if (idleSprite != null)
            sprite.sprite = idleSprite;
    }

    private void Update()
    {
       
        if (isBouncing) return;

        float moveInput = Input.GetAxis("Horizontal");

        
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        
        if (moveInput < 0)
        {
            sprite.flipX = true;
        }
        else if (moveInput > 0)
        {
            sprite.flipX = false;
        }

        
        if (moveInput != 0) 
        {
            animationTimer += Time.deltaTime;

            if (animationTimer >= animationSpeed)
            {
                animationTimer = 0f;
                isFrameOne = !isFrameOne;

                if (isFrameOne)
                {
                    if (walkSprite1 != null) sprite.sprite = walkSprite1;
                }
                else
                {
                    if (walkSprite2 != null) sprite.sprite = walkSprite2;
                }
            }
        }
        else 
        {
            if (idleSprite != null)
                sprite.sprite = idleSprite;

            animationTimer = 0f;
            isFrameOne = true;
        }

     
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }
    }

  
    public void BounceUp(float force)
    {
        isBouncing = true;
        rb.linearVelocity = Vector2.zero; 
        rb.AddForce(new Vector2(2f, force), ForceMode2D.Impulse); 
        Invoke(nameof(StopBouncing), 0.5f); 
    }

    private void StopBouncing()
    {
        isBouncing = false;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.isTrigger)
        {
            isGrounded = true;
            isBouncing = false; 
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.collider.isTrigger)
        {
            isGrounded = false;
        }
    }
}
