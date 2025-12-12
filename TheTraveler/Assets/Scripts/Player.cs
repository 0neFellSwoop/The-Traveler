using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public GameObject GM;
    public GameObject bulletPrefab;
    GameManager gmScript;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Animator mapAnim;
    public Sprite[] maps;
    public Animator anim;
    public AudioSource swordSound;
    public float acceleration = 3f;
    public float jumpForce = 3f;
    public int timeState;
    bool grounded;
    private Vector3 spawnPoint;
    private BoxCollider2D boxCollider;
    void Start()
    {
        spawnPoint = transform.position;
        rb = GetComponent<Rigidbody2D>();
        gmScript = GM.GetComponent<GameManager>();
        anim = GetComponent<Animator>();
        anim.SetBool("isPast", true);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Finish"))
        {
            gmScript.gameState = 5;
        }
        bool touchingEnemy = collision.gameObject.CompareTag("Enemy");
        bool touchingGround = collision.gameObject.CompareTag("Ground");
        if (touchingGround || touchingEnemy)
        {
            Vector3 normal = collision.GetContact(0).normal;
            if (normal == Vector3.up)
            {
                anim.SetBool("isFalling", false);
                grounded = true;
            }
            else if ((normal == Vector3.left || normal == Vector3.right) && touchingGround)
            {
                grounded = false;
                anim.SetBool("isFalling", true);
                rb.linearVelocityX = acceleration;

            }
            else if ((normal == Vector3.left || normal == Vector3.right) && touchingEnemy)
            {
                grounded = true;
                anim.SetBool("isFalling", false);

            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            grounded = false;
            anim.SetBool("isFalling", true);
            anim.SetBool("isAttacking", false);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            grounded = true;
            anim.SetBool("isFalling", false);
        }
    }

    private void HandleFutureMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (Input.GetButtonDown("Jump") && grounded)
        {
            anim.SetBool("isFalling", true);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       
        
        rb.linearVelocity = new Vector2(moveInput * acceleration, rb.linearVelocity.y);
        
        
    }
    private void HandlePastMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (Input.GetButtonDown("Jump") && grounded)
        {
            anim.SetBool("isFalling", true);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
       
        if (grounded)
        {
            rb.linearVelocity = new Vector2(moveInput * acceleration, rb.linearVelocity.y);
        }
    }

   
    
    private void SwordAttack()
    {
        // swordSound.Play();
        anim.SetBool("isAttacking", true);
    }
    
    private void Shoot()
    {
        anim.SetBool("isAttacking", true);
        Instantiate(bulletPrefab, new Vector3(transform.position.x + 0.075f, transform.position.y + 0.19f, transform.position.z), transform.rotation);
    }
    
    void Update()
    {
        if (gmScript.gameState == 0)
            transform.position = spawnPoint;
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
                    anim.SetBool("isPast", false);
                }
                else
                {
                    //past
                    mapAnim.Play("Map_P");
                    timeState = 0;
                    acceleration = 3f;
                    jumpForce = 3.3f;
                    anim.SetBool("isPast", true);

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
                anim.SetBool("isWalking", false);
            }
            else if (rb.linearVelocityX != 0f)
            {
                anim.SetBool("isWalking", true);
                anim.SetBool("isAttacking", false);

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
