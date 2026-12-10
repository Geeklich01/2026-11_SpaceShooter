using UnityEngine;

public class MoveSideways : EnemyMovement
{
    private Vector2 direction;
    private void Start()
    {
        direction = gameObject.transform.position.x >= 0 ? new(1.0f, 0.0f) : new(-1.0f, 0.0f);
    }

    protected override void Move()
    {
        rigidbody.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitSide"))
        {
            direction *= -1;            
        }
    }
}
