using UnityEngine;

public class Credits : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameManager.Instance?.StopAmbient();
    }
}
