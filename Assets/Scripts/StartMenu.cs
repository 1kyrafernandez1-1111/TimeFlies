using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public string gameScene = "Level 1";
    public RectTransform startButton;

    bool started;

    void Update()
    {
        if (started)
            return;

        var keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
        {
            Play();
            return;
        }

        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || startButton == null)
            return;

        if (RectTransformUtility.RectangleContainsScreenPoint(startButton, mouse.position.ReadValue(), null))
            Play();
    }

    public void Play()
    {
        if (started || string.IsNullOrEmpty(gameScene))
            return;

        started = true;
        SceneManager.LoadScene(gameScene);
    }
}
