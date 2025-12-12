using UnityEngine;
public class Sword : MonoBehaviour
{
    public Animator playerAnim;
    public SpriteRenderer playerSr;
    public BoxCollider2D boxCollider;
    public float xOffset;
    // Update is called once per frame
    void Update()
    {
        if (playerSr.flipX)
            boxCollider.offset = new Vector2(-xOffset, boxCollider.offset.y);
        else
            boxCollider.offset = new Vector2(xOffset, boxCollider.offset.y);
        if (playerAnim.GetBool("isAttacking"))
            boxCollider.enabled = true;
        else
            boxCollider.enabled = false;
    }
}
