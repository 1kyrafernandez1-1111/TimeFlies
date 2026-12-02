using System.Collections;
using UnityEngine;

public class ClockBomb : MonoBehaviour
{
    public Sprite[] frames;
    bool spent;

    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerMovement>();
        if (player == null || spent)
            return;

        spent = true;
        player.Die();
        StartCoroutine(Explode());
    }

    IEnumerator Explode()
    {
        foreach (var renderer in GetComponentsInChildren<Renderer>())
        {
            if (renderer is SpriteRenderer)
                continue;
            renderer.enabled = false;
        }

        var body = GetComponent<Collider2D>();
        if (body != null)
            body.enabled = false;

        var burst = new GameObject("Explosion");
        burst.transform.position = transform.position;
        burst.transform.localScale = Vector3.one * 2.4f;
        var sprite = burst.AddComponent<SpriteRenderer>();
        sprite.sortingOrder = 20;

        float frameTime = 1f / 24f;
        if (frames != null)
        {
            foreach (var frame in frames)
            {
                sprite.sprite = frame;
                yield return new WaitForSeconds(frameTime);
            }
        }

        Destroy(burst);
        Destroy(gameObject);
    }
}
