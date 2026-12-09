using System;
using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    [SerializeField] private float speedVertical = -10f;
    [SerializeField] private float speedHorizontal = 1.5f;
    [SerializeField] private float lifitime = 10f;
    [SerializeField] private float amplitud = 5f;

    public static Action<int> enemyDestroyed;
    [SerializeField] private int valorpuntos;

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
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
     
        if (collision.CompareTag("Shot")) //desaparecen el enemigo y el disparo, y se suman puntos.
        {
            enemyDestroyed?.Invoke(valorpuntos);//signo interrogacion es para saber que el valor no es nulo y suma puntos por destruirlo
            Destroy(gameObject);
            Destroy(collision.gameObject);//destruit el shot que ha colisionado con el enemigo
        }
       

    }
}
