using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public SpriteRenderer mapSr;
    public Sprite[] maps;
    public Animator anim;
    public float acceleration = 3f;
    public float jumpForce = 3f;
    public Color pastColor = Color.white;
    public Color futureColor = Color.blue;
    public static int timeState = 0;
    bool grounded;
    private Vector3 spawnPoint;

    void Start()
    {
        spawnPoint = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!grounded && collision.gameObject.tag == "Ground")
        {
            grounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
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
        
        // time-switching
        if (Keyboard.current.shiftKey.wasReleasedThisFrame)
        {
            if (timeState == 0)
            {
                //future
                sr.color = futureColor;
                mapSr.sprite = maps[1];
                timeState = 1;
                acceleration = 1.5f;
                jumpForce = 4.1f;
            }
            else
            {
                //past
                sr.color = pastColor;
                mapSr.sprite = maps[0];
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
        if (rb.linearVelocity == new Vector2(0,0))
        {
            anim.Play("Knight_Idle");
        }
        else if (rb.linearVelocityY != 0f)
        {
            anim.Play("Knight_Jump");
        }
        else
        {
            anim.Play("Knight_Run");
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
