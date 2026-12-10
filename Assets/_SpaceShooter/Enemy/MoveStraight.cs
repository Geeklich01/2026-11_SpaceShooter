using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveStraight : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    
    private Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        Move();
    }

    private void Move()
    {
        rigidbody.linearVelocity = Vector2.down * speed;
    }
}
