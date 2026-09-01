using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class start : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.shiftKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("main");
        }
    }
}
