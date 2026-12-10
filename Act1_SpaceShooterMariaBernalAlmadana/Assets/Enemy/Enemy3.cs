using System;
using UnityEngine;

public class Enemy3 : MonoBehaviour
{
    [SerializeField] private float speedVertical = -1f;
    [SerializeField] private float speedHorizontal = 1.5f;
    [SerializeField] private float lifitime = 15f;
    [SerializeField] private float amplitud = 15f;

    public static Action<int> enemyDestroyed;
    [SerializeField] private int valorpuntos=10;
    private float contadorDisparo=0f;
    [SerializeField] private float tiempoDisparo=0.2f;

    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifitime);
    }

    // Update is called once per frame
    void Update()
    {
        float lado = Mathf.Sin(Time.time * 3f);

        transform.position += ((Vector3.up * speedVertical) + (Vector3.right * speedHorizontal * lado * amplitud)) * Time.deltaTime;

        //dipara el enemigo cada 2 segundos
        contadorDisparo += Time.deltaTime;
       
        if (contadorDisparo >= tiempoDisparo)
        {

            contadorDisparo = 0f;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity); //disparamos

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        

        if(collision.CompareTag("Shot")) //desaparecen el enemigo y el disparo, y se suman puntos.
        {
            enemyDestroyed?.Invoke(valorpuntos);//signo interrogacion es para saber que el valor no es nulo
            Destroy(gameObject);
            Destroy(collision.gameObject);//destruit el shot que ha colisionado con el enemigo
        }


    }
}
