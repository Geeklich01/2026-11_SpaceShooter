using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;

    [Header("InputActions")]
    [SerializeField] InputActionReference move;
    [Space]
    [SerializeField] InputActionReference shoot;

    [Header("Properties")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float health = 100.0f;

    Vector2 rawMovement;
    private Rigidbody2D rigidbody;
    private bool mustShoot = false;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShoot;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Move();
        Shoot();
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShoot;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        mustShoot = true;
    }

    private void Move()
    {
        rigidbody.linearVelocity = rawMovement * speed;
    }

    private void Shoot()
    {
        if (mustShoot)
        {
            mustShoot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("ShotEnemy"))
        {
            health -= 20.0f;
            if (collision.gameObject.CompareTag("ShotEnemy"))
            {
                Destroy(collision.gameObject);                
            }

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
