using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(50)]
public class Level1Growth : MonoBehaviour
{
    SpriteRenderer sprite;
    Dictionary<string, Sprite> baby = new Dictionary<string, Sprite>();
    Dictionary<string, Sprite> toddler = new Dictionary<string, Sprite>();
    Dictionary<string, Sprite> young = new Dictionary<string, Sprite>();
    float thirdX;
    float youngX;
    bool ready;

    static bool OnLevel1 => SceneManager.GetActiveScene().name == "Level 1";

    void Awake()
    {
        if (!OnLevel1)
            return;

        sprite = GetComponent<SpriteRenderer>();
        Load("Ages/Baby", baby);
        Load("Ages/Toddler", toddler);
        Load("Ages/Young", young);
    }

    static void Load(string resource, Dictionary<string, Sprite> map)
    {
        foreach (var frame in Resources.LoadAll<Sprite>(resource))
        {
            if (!map.ContainsKey(frame.name))
                map.Add(frame.name, frame);
        }
    }

    void Start()
    {
        if (!OnLevel1)
            return;

        var clocks = FindObjectsByType<MemoryCollectible>(FindObjectsSortMode.None);
        var xs = new List<float>();
        foreach (var clock in clocks)
            xs.Add(clock.transform.position.x);
        xs.Sort();
        if (xs.Count >= 3)
        {
            thirdX = xs[2];
            youngX = xs[xs.Count - 2];
            ready = true;
        }
    }

    void LateUpdate()
    {
        if (!OnLevel1 || !ready || sprite == null || sprite.sprite == null)
            return;

        bool gotThird = true;
        bool gotYoung = true;
        var clocks = FindObjectsByType<MemoryCollectible>(FindObjectsSortMode.None);
        foreach (var clock in clocks)
        {
            float x = clock.transform.position.x;
            if (Mathf.Abs(x - thirdX) < 0.4f)
                gotThird = false;
            if (Mathf.Abs(x - youngX) < 0.4f)
                gotYoung = false;
        }

        Dictionary<string, Sprite> sheet = baby;
        if (gotYoung)
            sheet = young;
        else if (gotThird)
            sheet = toddler;

        if (sheet.TryGetValue(sprite.sprite.name, out var frame))
            sprite.sprite = frame;
    }
}
