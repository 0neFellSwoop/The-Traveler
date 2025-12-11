using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameObject GM;
    GameManager gmScript;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Animator mapAnim;
    public Sprite[] maps;
    public Animator anim;
    public float acceleration = 3f;
    public float jumpForce = 3f;
    public int timeState;
    bool grounded;
    private Vector3 spawnPoint;

    void Start()
    {
        spawnPoint = transform.position;
        rb = GetComponent<Rigidbody2D>();
        gmScript = GM.GetComponent<GameManager>();
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        bool touchingEnemy = collision.gameObject.CompareTag("Enemy");
        bool touchingGround = collision.gameObject.CompareTag("Ground");
        if (touchingGround || touchingEnemy)
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.up)
            {
              grounded = true;  
            } else if ((normal == Vector3.left || normal == Vector3.right) && touchingEnemy)
            {
                grounded = true;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = false;
        }
    }

    private void HandleFutureMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (Input.GetButtonDown("Jump") && grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       
        
        rb.linearVelocity = new Vector2(moveInput * acceleration, rb.linearVelocity.y);
        
        
    }
    private void HandlePastMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (Input.GetButtonDown("Jump") && grounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       
        if (grounded)
        {
            rb.linearVelocity = new Vector2(moveInput * acceleration, rb.linearVelocity.y);
        }
    }

    private void SwordAttack()
    {
        
    }

    private void Shoot()
    {
        
    }
    void Update()
    {
        if (gmScript.gameState == 0)
            transform.position = spawnPoint;
        if (transform.position.x > 48)
            gmScript.gameState = 5;
        if (gmScript.gameState == 1)
        {
            if (Keyboard.current.escapeKey.isPressed ||  Keyboard.current.pKey.isPressed)
                gmScript.gameState = 2;
            // time-switching
            if (Keyboard.current.shiftKey.wasReleasedThisFrame)
            {
                if (timeState == 0)
                {
                    //future
                    mapAnim.Play("Map_F");
                    timeState = 1;
                    acceleration = 1.5f;
                    jumpForce = 4.1f;
                }
                else
                {
                    //past
                    mapAnim.Play("Map_P");
                    timeState = 0;
                    acceleration = 3f;
                    jumpForce = 3.3f;

                }
            }

            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                if (timeState == 0)
                    SwordAttack();
                else
                    Shoot();
            }

            // left makes direction -, right makes it +, used for nice left/right player movement
            //past movement
            if (timeState == 0)
            {
                HandlePastMovement();
            }
            //future movement
            else
            {
                HandleFutureMovement();
            }


            // animation
            if (rb.linearVelocity == new Vector2(0, 0))
            {
                if (timeState == 0)
                    anim.Play("Knight_Idle");
                else
                    anim.Play("PlayerF_Idle");
            }
            else if (rb.linearVelocityY != 0f)
            {
                if (timeState == 0)
                    anim.Play("Knight_Jump");
                else
                    anim.Play("PlayerF_Jump");
            }
            else
            {
                if (timeState == 0)
                    anim.Play("Knight_Run");
                else
                    anim.Play("PlayerF_Run");
                if (rb.linearVelocityX > 0f && sr.flipX)
                {
                    sr.flipX = false;
                }
                else if (rb.linearVelocityX < 0f && !sr.flipX)
                {
                    sr.flipX = true;
                }
            }

            if (transform.position.y < -3)
            {
                transform.position = spawnPoint;
            }
        }
    }
}
