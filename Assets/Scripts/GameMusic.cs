using UnityEngine;

public class GameMusic : MonoBehaviour
{
    static GameMusic current;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (current != null)
            return;

        var clip = Resources.Load<AudioClip>("suspense");
        if (clip == null)
            return;

        var player = new GameObject("Music");
        DontDestroyOnLoad(player);
        current = player.AddComponent<GameMusic>();
    }

    void Awake()
    {
        if (current != null && current != this)
        {
            Destroy(gameObject);
            return;
        }

        current = this;
        DontDestroyOnLoad(gameObject);

        var source = GetComponent<AudioSource>();
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        if (source.clip == null)
            source.clip = Resources.Load<AudioClip>("suspense");

        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0.7f;
        if (!source.isPlaying)
            source.Play();
    }
}
