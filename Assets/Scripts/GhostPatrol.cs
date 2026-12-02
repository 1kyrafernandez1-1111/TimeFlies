using UnityEngine;

public class GhostPatrol : MonoBehaviour
{
    public float left;
    public float right;
    public float speed = 1.6f;
    public Sprite[] frames;

    SpriteRenderer sprite;
    float direction = 1f;
    float timer;
    int frame;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var position = transform.position;
        position.x += direction * speed * Time.deltaTime;
        if (position.x > right)
        {
            position.x = right;
            direction = -1f;
        }
        else if (position.x < left)
        {
            position.x = left;
            direction = 1f;
        }

        transform.position = position;
        if (sprite != null)
            sprite.flipX = direction < 0f;

        if (frames == null || frames.Length == 0)
            return;

        timer += Time.deltaTime;
        if (timer < 0.16f)
            return;

        timer = 0f;
        frame = (frame + 1) % frames.Length;
        sprite.sprite = frames[frame];
    }
}
