using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatio16x9 : MonoBehaviour
{
    const float Target = 16f / 9f;

    Camera cam;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
    }

    void OnDisable()
    {
        if (cam != null)
            cam.rect = new Rect(0f, 0f, 1f, 1f);
    }

    void Update()
    {
        if (!Application.isPlaying || cam == null || Screen.height <= 0)
            return;

        float window = (float)Screen.width / Screen.height;
        Rect frame;
        if (window > Target)
        {
            float width = Target / window;
            frame = new Rect((1f - width) * 0.5f, 0f, width, 1f);
        }
        else
        {
            float height = window / Target;
            frame = new Rect(0f, (1f - height) * 0.5f, 1f, height);
        }

        if (cam.rect != frame)
            cam.rect = frame;
    }
}
