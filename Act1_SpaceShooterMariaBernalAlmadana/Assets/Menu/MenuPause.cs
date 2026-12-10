using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPause : MonoBehaviour
{

    public GameObject pauseMenu;
    [SerializeField] private Button buyShot3;
    [SerializeField] private TMP_Text points;
    private bool isPaused;

    [SerializeField] private TwinBee player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        buyShot3.interactable = false;

    }
    private int pointsPrice = 1000;
    // Update is called once per frame
    void Update()
    {
        if (pauseMenu.activeInHierarchy)
        {

           
            Time.timeScale = 0f; //detiene el avance del tiempo escalado del juego
            int currentPoints = int.Parse(points.text);
            if (buyShot3 != null)
            {
                if (currentPoints >= pointsPrice)
                {

                    buyShot3.interactable = true;

                }
                else
                {
                    buyShot3.interactable = false;
                }
            }
            

        }

    }
    public void Continue()
    {
        //desactivar el panel de pausa y volver al juego
        pauseMenu.SetActive(false);
        Time.timeScale = 1f; //reanuda el avance del tiempo escalado del juego
    }
    public void StartMenu()
    {
        Time.timeScale = 1f; //reanuda el avance del tiempo escalado del juego

        SceneManager.LoadScene("MenuInicio");
    }
    public void Buy()
    {
        
        player.BuyTripleShot();
        points.text = (int.Parse(points.text) - pointsPrice).ToString();
        Destroy(buyShot3.gameObject);
    }
}
