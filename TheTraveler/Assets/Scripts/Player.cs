using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public float speed = 1f;
    public float jumpForce = 10f;
    public Color pastColor = Color.white;
    public Color futureColor = Color.blue;
    static int timeState = 0;
    bool grounded;
    void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
    }

    void FixedUpdate()
    {
        // left makes direction -, right makes it +, used for nice left/right player movement
        float dir = 0f;
        int jump = 0;
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            if (grounded)
            {
                dir = -1f;
            }
            else
            {
                dir = -0.25f;
            }
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            if (grounded)
            {
                dir = 1f;
            }
            else
            {
                dir = 0.25f;
            }
        }

        if (Keyboard.current.upArrowKey.isPressed && grounded)
        {
            jump = 1;
            grounded = false;
        }
        else
        {
            jump = 0;
        }
        rb.AddForce(new Vector2(dir * speed, jump * jumpForce), ForceMode2D.Impulse);
        // time-switching
        if (Keyboard.current.shiftKey.wasReleasedThisFrame)
        {
            if (timeState == 0)
            {
                sr.color = futureColor;
                timeState = 1;
            }
            else
            {
                sr.color = pastColor;
                timeState = 0;
            }
        }
    }
}
