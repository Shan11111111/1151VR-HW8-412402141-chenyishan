using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    [Header("背景邊界")]
    public SpriteRenderer leftBackground;
    public SpriteRenderer rightBackground;

    [Header("跟隨設定")]
    public float yOffset = 2.2f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null ||
            leftBackground == null ||
            rightBackground == null)
            return;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float minX = leftBackground.bounds.min.x;
        float maxX = rightBackground.bounds.max.x;
        float minY = leftBackground.bounds.min.y;
        float maxY = leftBackground.bounds.max.y;

        float x = Mathf.Clamp(
            target.position.x,
            minX + halfWidth,
            maxX - halfWidth
        );

        float y;

        if (maxY - minY <= halfHeight * 2f)
        {
            y = (minY + maxY) / 2f;
        }
        else
        {
            y = Mathf.Clamp(
                target.position.y + yOffset,
                minY + halfHeight,
                maxY - halfHeight
            );
        }

        transform.position = new Vector3(
            x, y, transform.position.z
        );
    }
}