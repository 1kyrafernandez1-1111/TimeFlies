using UnityEngine;
using UnityEngine.UI;

public class MemoryHud : MonoBehaviour
{
    public Text label;
    public int total = 12;

    int collected;
    int nearDoor;

    public static MemoryHud Instance { get; private set; }

    public int Collected => collected;
    public int NearDoor => nearDoor;

    void Awake()
    {
        Instance = this;
        Refresh();
    }

    public float Progress => total <= 0 ? 0f : (float)collected / total;

    public void Collect(bool byDoor = false)
    {
        collected++;
        if (byDoor)
            nearDoor++;
        Refresh();
    }

    public void Show(string message)
    {
        if (label != null)
            label.text = message;
    }

    void Refresh()
    {
        if (label == null)
            return;

        label.text = "Score " + collected + "   Times " + collected + "/" + total;
    }
}
