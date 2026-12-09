using UnityEngine;
using TMPro;
public class SistemaPuntos : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI puntosText;
    [SerializeField] int cantidadPuntos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        puntosText.text = cantidadPuntos.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnEnable()
    {
        Enemy1.enemyDestroyed += Sumarpuntos;
        Enemy2.enemyDestroyed += Sumarpuntos;
        Enemy3.enemyDestroyed += Sumarpuntos;
    }
    private void OnDisable()
    {
        Enemy1.enemyDestroyed -= Sumarpuntos;
        Enemy2.enemyDestroyed -= Sumarpuntos;
        Enemy3.enemyDestroyed -= Sumarpuntos;
    }
    void Sumarpuntos(int cantidadEntrada)
    {
        cantidadPuntos += cantidadEntrada;
        //Debug.Log("Puntos: " + cantidadPuntos);
        ActualizarPuntos();
    }
    void ActualizarPuntos()
    {
        puntosText.text = cantidadPuntos.ToString();
    }
}
