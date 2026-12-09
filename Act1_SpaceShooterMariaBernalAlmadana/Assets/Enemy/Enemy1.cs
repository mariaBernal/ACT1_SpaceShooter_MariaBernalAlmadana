using System;
using UnityEngine;

public class Enemy1 : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifitime = 10f;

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
        transform.position += Vector3.up * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        
        if (collision.CompareTag("Shot")) //desaparecen el enemigo y el disparo, y se suman puntos.
        {
            enemyDestroyed?.Invoke(valorpuntos);//signo interrogacion es para saber que el valor no es nulo
            Destroy(gameObject);
            Destroy(collision.gameObject);//destruit el shot que ha colisionado con el enemigo
        }

    }
}
