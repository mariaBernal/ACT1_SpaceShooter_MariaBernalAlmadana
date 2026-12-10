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

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space()]
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;
    [SerializeField] private AudioSource audioShot;
    [SerializeField] private AudioSource herido;
    [SerializeField] private TextMeshProUGUI textopuntosVida;

    private int vida = 100;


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
    }





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //movimiento de la bala
        if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            //sonido disparo
            audioShot.Play();
        }
        // movimiento del player
        transform.position += (Vector3)(rawMovement *10f) * Time.deltaTime;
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
        mustShot = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //etiqueta para identificar enemigos o ataques
        if (collision.CompareTag("Enemy"))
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

}
