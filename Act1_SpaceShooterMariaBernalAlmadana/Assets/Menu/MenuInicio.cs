using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicio : MonoBehaviour
{



    public GameObject OptionsPanel;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }
    public void Options()
    {
        //abrir menu de opciones
        OptionsPanel.SetActive(true);

    }
    public void Exit()
    {
        Debug.Log("Saliendo del juego");
        Application.Quit();
    }


}

