using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] InputActionReference move;
    [SerializeField] float speed = 10f;

    Vector2 rawMovement;
    Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        move.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position += (Vector3)(rawMovement * 10f * Time.deltaTime);
        rigidbody.linearVelocity = rawMovement * speed;
    }

    private void OnDisable()
    {
        move.action.Disable();        
        
        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
    }
    
    private void OnMove(InputAction.CallbackContext context)
    {
        //rawMovement = context.ReadValue<Vector2>();
        rawMovement = context.ReadValue<Vector2>();
    }
}
