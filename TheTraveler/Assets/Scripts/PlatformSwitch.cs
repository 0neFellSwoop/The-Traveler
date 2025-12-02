using UnityEngine;

public class PlatformSwitch : MonoBehaviour
{
    public GameObject player;
    Player playerScript;
    public int platformType;
    Vector3 position;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScript = player.GetComponent<Player>();
        position = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerScript.timeState == 0 && platformType == 0 || playerScript.timeState == 1 && platformType == 1)
        {
            transform.position = position;
        }
        else
        {
            transform.position = new Vector3(position.x - 100,position.y,position.z);
        }
    }
}
