using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuOptions : MonoBehaviour
{
    public Slider Volumen;
    public Toggle FullScreen;
 
    [SerializeField] Animator transitionAnimation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
        Volumen.value = AudioListener.volume;
        if(Screen.fullScreen)
        {
            FullScreen.isOn = true;
        }
        else
        {
            FullScreen.isOn = false;//desmarcada
        }
        

    }

    // Update is called once per frame
    void Update()
    {
        

    }

    public void SetVolumen()
    {
        AudioListener.volume = Volumen.value;
       // Debug.Log("Volumen: " + AudioListener.volume);
    }

    public void SetFullScreen(bool isFullScreen)
    {
        if (isFullScreen)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
        
    }

    public void Back()
    {

        //desactivar el panel de opciones y volver al menu principal
        gameObject.SetActive(false);
        transitionAnimation.SetTrigger("option back");
    }
}
