using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 1f;
    public float jumpForce = 10f;
    bool grounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        grounded = true;
    }
    void FixedUpdate()
    {
        // left makes direction -, right makes it +, used for nice left/right player movement
        int dir = 0;
        int jump = 0;
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            dir = -1;
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            dir = 1;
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
        rb.AddForce(new Vector2(dir * speed, jump * jumpForce));
    }
}
