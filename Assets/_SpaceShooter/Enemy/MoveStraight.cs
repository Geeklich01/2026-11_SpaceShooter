using UnityEngine;


public class MoveStraight : EnemyMovement
{
    protected override void Move()
    {
        rigidbody.linearVelocity = Vector2.down * speed;
    }
}
