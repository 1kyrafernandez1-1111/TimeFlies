using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelDoor : MonoBehaviour
{
    public string nextScene = "Level2";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerMovement>() == null)
            return;

        if (string.IsNullOrEmpty(nextScene))
            return;

        SceneManager.LoadScene(nextScene);
    }
}
