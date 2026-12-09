using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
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


}
