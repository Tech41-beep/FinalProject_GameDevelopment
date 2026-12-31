using UnityEngine;
using UnityEngine.InputSystem;

public class QuitGame : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod]
    static void Init()
    {
        var go = new GameObject("QuitGame");
        go.AddComponent<QuitGame>();
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Application.Quit();
    }
}