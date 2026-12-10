using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuOptions : MonoBehaviour
{
    public Slider Volumen;
    public Toggle FullScreen;
    //[SerializeField] private AudioSource sonido;
    [SerializeField] Animator transitionAnimation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Volumen.value = sonido.volume;
        Volumen.value = AudioListener.volume;
        FullScreen.isOn = Screen.fullScreen;
        

    }

    // Update is called once per frame
    void Update()
    {
        

    }

    public void SetVolumen()
    {
        //sonido.volume = Volumen.value;
        AudioListener.volume = Volumen.value;
       // Debug.Log("Volumen: " + AudioListener.volume);
    }

    public void SetFullScreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }

    public void Back()
    {

        //desactivar el panel de opciones y volver al menu principal
        gameObject.SetActive(false);
        transitionAnimation.SetTrigger("option back");
    }
}
