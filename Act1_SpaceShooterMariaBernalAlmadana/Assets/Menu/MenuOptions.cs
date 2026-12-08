using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuOptions : MonoBehaviour
{
    public Slider Volumen;
    public Toggle FullScreen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Volumen.value= AudioListener.volume;
        FullScreen.isOn = Screen.fullScreen;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetVolumen(float volumen)
    {
        AudioListener.volume = volumen;
    }

    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    public void Back()
    {
        //desactivar el panel de opciones y volver al menu principal
        gameObject.SetActive(false);
    }
}
