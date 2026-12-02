using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class ShowSampleScene
{
    static ShowSampleScene()
    {
        EditorApplication.delayCall += Open;
    }

    static void Open()
    {
        var active = SceneManager.GetActiveScene();
        if (!string.IsNullOrEmpty(active.path))
            return;
        EditorSceneManager.OpenScene("Assets/Scenes/Start.unity");
    }
}
