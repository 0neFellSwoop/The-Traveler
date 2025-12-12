using UnityEngine;

public class TimeDetector : MonoBehaviour
{
    public GameObject player;
    Player playerScript;
    public SpriteRenderer sr;
    public Animator anim;
    public Sprite pastSprite;
    public Sprite futureSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = player.GetComponent<Player>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerScript.timeState == 0)
        {
            sr.sprite = pastSprite;
            anim.SetBool("isPast", true);
        }
        else
        {
            sr.sprite = futureSprite;
            anim.SetBool("isPast", false);
        }
    }
}
