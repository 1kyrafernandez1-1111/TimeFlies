using UnityEngine;

public class MemoryCollectible : MonoBehaviour
{
    float restY;
    bool byDoor;

    void Start()
    {
        restY = transform.position.y;
        byDoor = transform.position.x >= 48f;
    }

    void Update()
    {
        var position = transform.position;
        position.y = restY + Mathf.Sin(Time.time * 2.2f + position.x) * 0.08f;
        transform.position = position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() == null)
            return;

        if (MemoryHud.Instance != null)
            MemoryHud.Instance.Collect(byDoor);

        Destroy(gameObject);
    }
}
