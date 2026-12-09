using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuInicio : MonoBehaviour
{



    public GameObject OptionsPanel;
    [SerializeField] Animator transitionAnimation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Play()
    {
        StartCoroutine(PlayGame());

    }

   IEnumerator PlayGame()
    {
        Time.timeScale = 1f;
        transitionAnimation.SetTrigger("exit");
        yield return new WaitForSeconds(0.5f);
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

