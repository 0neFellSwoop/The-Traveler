using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Animator anim;
    public float acceleration = 0.2f;
    public float maxSpeed = 2f;
    public float jumpForce = 3f;
    public Color pastColor = Color.white;
    public Color futureColor = Color.blue;
    public static int timeState = 0;
    bool grounded;
    void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
    }

    private void HandleFutureMovement()
    {
        float dir = 0f;
        if (Keyboard.current.leftArrowKey.isPressed && Keyboard.current.rightArrowKey.isPressed)
        {
            //do nothing
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        { 
            dir = -1f;
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            dir = 1f;
        }

        if (Keyboard.current.upArrowKey.isPressed && grounded)
        {
            Vector2 force = new Vector2(0, jumpForce);
            rb.AddForce(force,  ForceMode2D.Impulse);            
            grounded = false;
        }
       
        if (rb.linearVelocityX < maxSpeed && rb.linearVelocityX > -maxSpeed)
        {
            rb.AddForce(new Vector2(dir * acceleration, 0), ForceMode2D.Impulse);
        }
        
    }
    private void HandlePastMovement()
    {
        float dir = 0f;
        if (Keyboard.current.leftArrowKey.isPressed && Keyboard.current.rightArrowKey.isPressed)
        {
            //do nothing
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        {
            if (grounded)
            {
                dir = -1f;
            }
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            if (grounded)
            {
                dir = 1f;
            }
        }

        if (Keyboard.current.upArrowKey.isPressed && grounded)
        {
            Vector2 force = new Vector2(0, jumpForce);
            rb.AddForce(force,  ForceMode2D.Impulse);
            grounded = false;
        }

        if (rb.linearVelocityX < maxSpeed && rb.linearVelocityX > -maxSpeed)
        {
            Vector2 force = new Vector2(dir * acceleration, 0);
            rb.AddForce(force,  ForceMode2D.Impulse);
        }
    }
    void FixedUpdate()
    {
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
        
        // time-switching
        if (Keyboard.current.shiftKey.wasReleasedThisFrame)
        {
            if (timeState == 0)
            {
                //future
                sr.color = futureColor;
                timeState = 1;
                acceleration = 0.5f;
                maxSpeed = 1f;
                jumpForce = 4f;
            }
            else
            {
                //past
                sr.color = pastColor;
                timeState = 0;
                acceleration = 0.2f;
                maxSpeed = 2f;
                jumpForce = 3f;
                
            }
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
    }
}
