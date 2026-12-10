using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform  shotPosition;
    private bool tripleShot = false;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;
    [SerializeField] private AudioSource audioShot;
    [SerializeField] private AudioSource herido;
    [SerializeField] private TextMeshProUGUI textopuntosVida;

    [Header("Bomba laser")]
    [SerializeField] GameObject laserBomb;
    [SerializeField] private TextMeshProUGUI textTimeBomb;
    float bombCooldown = 10f;
    private int vida = 5;
    private float nextBombTime = 0f;

    private void Awake()
    {

    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;
        bomb.action.started += OnBomb;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (textTimeBomb != null)
            textTimeBomb.text = "READY";
    }

    // Update is called once per frame
    void Update()
    {
        //movimiento de la bala
        if (mustShot)
        {

            mustShot = false;
            Debug.Log("tripleShot antes de disparar: " + tripleShot);
            if (tripleShot)
            {
                Debug.Log("Triple Shot activado");
                float separation = shotPrefab.transform.localScale.x * 1.5f; // separacion para que no se solapen los shots

                Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
                Instantiate(shotPrefab, shotPosition.position + Vector3.left * separation, Quaternion.identity);
                Instantiate(shotPrefab, shotPosition.position + Vector3.right * separation, Quaternion.identity);

            }
            else
            {
                Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            }
         
            //sonido disparo
            audioShot.Play();
        }
        // movimiento del player
        transform.position += (Vector3)(rawMovement *10f) * Time.deltaTime;

        //movimiento laser Bomb si paso 5 segundos
        if (mustBomb)
        {
            mustBomb = false;
            if (Time.time >= nextBombTime)
            {
                Instantiate(laserBomb, shotPosition.position, Quaternion.identity);

                nextBombTime = Time.time + bombCooldown;
            }

        }
        float waitTime = nextBombTime - Time.time;

        if (waitTime > 0)
        {
            textTimeBomb.text = Mathf.CeilToInt(waitTime).ToString();
        }
        else
        {
            textTimeBomb.text = "READY";
        }
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();
      

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
        shot.action.started -= OnShot;
        bomb.action.started -= OnBomb;

    }

    Vector2 rawMovement;
    private void OnMove(InputAction.CallbackContext context)
    {

        rawMovement = context.ReadValue<Vector2>();
        Debug.Log($"OnMove: {context.action}-{context.phase}");
    }

    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f) return; // Evita disparar cuando el juego esta en pausa
        mustShot = true;
    }

    bool mustBomb = false;
    private void OnBomb(InputAction.CallbackContext context)
    {
        mustBomb = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //etiqueta para identificar enemigos o ataques
        if (collision.CompareTag("Enemy") || collision.CompareTag("ShotEnemy"))
        {
            vida--;
            vida = Mathf.Max(vida, 0);
            Destroy(collision.gameObject);
            herido.Play();

            if (vida <= 0)
            {
                Debug.Log("El jugador ha muerto");
                SceneManager.LoadScene("Game Over");
            }

            if (textopuntosVida != null)
            {
                textopuntosVida.text = "Vida: " + vida;
            }
        }

    }
    public void BuyTripleShot()
    {
        tripleShot = true;
        Debug.Log("Triple Shot comprado: " + tripleShot);

    }

}
