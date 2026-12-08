using UnityEngine;
using UnityEngine.InputSystem;

public class GestorPause : MonoBehaviour
{
    public GameObject pauseMenu;
    private bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isPaused = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame && !isPaused)
        {
            pauseMenu.SetActive(true);
            isPaused = true;
        }
        if (!pauseMenu.activeInHierarchy)
        {
            isPaused = false;
        }
    }
}
