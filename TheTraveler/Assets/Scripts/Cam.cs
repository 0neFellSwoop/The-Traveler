using UnityEngine;

public class Cam : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;

    private Vector3 targetPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        targetPos = new Vector3(target.position.x, target.position.y, 0) + offset;
        transform.position = targetPos;
    }
}
