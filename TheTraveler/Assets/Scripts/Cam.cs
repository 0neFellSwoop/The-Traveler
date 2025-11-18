using UnityEngine;

public class Cam : MonoBehaviour
{
    public Transform target;
    Vector3 offset;

    private Vector3 targetPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - target.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        targetPos = target.position + offset;
        transform.position = targetPos;
    }
}
