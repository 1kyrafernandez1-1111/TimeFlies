using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float minX;
    public float maxX;
    public float minY = -16f;
    public float maxY = 0f;

    void LateUpdate()
    {
        var position = transform.position;
        if (target != null)
        {
            position.x = Mathf.Clamp(target.position.x, minX, maxX);
            float y = target.position.y;
            position.y = y > -3f ? 0f : Mathf.Clamp(y, minY, maxY);
        }
        transform.position = position;
    }
}
