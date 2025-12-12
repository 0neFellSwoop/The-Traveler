using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject player;
    Player playerScript;
    public float speed;
    public SpriteRenderer playerSr;
    int dir;

    void Start()
    {
        playerScript = player.GetComponent<Player>();
    }
    void Awake()
    {
        if (playerSr.flipX)
            dir = -1;
        else
            dir = 1;
    }
    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(speed * dir * Time.deltaTime, 0, 0);
        if (playerScript.timeState == 1)
        {
            transform.position =  new Vector3(transform.position.x, transform.position.y, -3);
        }
        else
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 100);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Ground" || other.gameObject.tag == "Wall")
        {
            Destroy(gameObject);
        }
    }
}
