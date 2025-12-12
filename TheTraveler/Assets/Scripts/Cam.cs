using UnityEngine;
public class Cam : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;
    Vector3 targetPos;
    // Update is called once per frame
    void LateUpdate()
    {
        targetPos = new Vector3(target.position.x, target.position.y, 0) + offset;
        transform.position = targetPos;
    }
}