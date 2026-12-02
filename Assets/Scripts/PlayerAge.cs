using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerAge : MonoBehaviour
{
    SpriteRenderer sprite;
    Dictionary<string, Sprite> young = new Dictionary<string, Sprite>();
    Dictionary<string, Sprite>[] gray;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        Load("Ages/Young", young);
        gray = new Dictionary<string, Sprite>[6];
        for (int i = 0; i < gray.Length; i++)
        {
            gray[i] = new Dictionary<string, Sprite>();
            Load("Ages/Gray" + (i + 1), gray[i]);
        }
    }

    static void Load(string resource, Dictionary<string, Sprite> map)
    {
        foreach (var frame in Resources.LoadAll<Sprite>(resource))
        {
            if (!map.ContainsKey(frame.name))
                map.Add(frame.name, frame);
        }
    }

    void LateUpdate()
    {
        if (sprite == null || sprite.sprite == null)
            return;

        string pose = sprite.sprite.name;
        string scene = SceneManager.GetActiveScene().name;
        int collected = MemoryHud.Instance != null ? MemoryHud.Instance.Collected : 0;
        int nearDoor = MemoryHud.Instance != null ? MemoryHud.Instance.NearDoor : 0;

        if (scene.Contains("3"))
        {
            // Level 3 begins at gray 2. Each clock steps toward gray 6.
            int step = Mathf.Clamp(1 + collected, 1, gray.Length - 1);
            if (gray[step].TryGetValue(pose, out var frame))
                sprite.sprite = frame;
            return;
        }

        if (nearDoor > 0)
        {
            // The three clocks by the Level 2 door move her from gray 1 to gray 2.
            int step = nearDoor <= 1 ? 0 : 1;
            if (gray[step].TryGetValue(pose, out var frame))
                sprite.sprite = frame;
            return;
        }

        float age = MemoryHud.Instance != null ? MemoryHud.Instance.Progress : 0f;
        if (age < 0.34f && young.TryGetValue(pose, out var youngFrame))
            sprite.sprite = youngFrame;
    }
}
