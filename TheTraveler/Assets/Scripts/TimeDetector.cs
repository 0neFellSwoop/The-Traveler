using UnityEngine;

public class TimeDetector : MonoBehaviour
{
    public GameObject player;
    Player playerScript;
    public SpriteRenderer sr;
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
        }
        else
        {
            sr.sprite = futureSprite;
        }
    }
}
