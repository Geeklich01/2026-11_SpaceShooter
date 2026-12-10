using UnityEngine;

public class MoveSine : EnemyMovement
{
    [SerializeField] private float frequency = 1.0f;
    [SerializeField] private float amplitude = 5.0f;

    private float elapsedTime;

    protected override void Move()
    {
        elapsedTime += Time.fixedDeltaTime;
        float horizontalVelocity = Mathf.Cos(elapsedTime * frequency) * amplitude;
        rigidbody.linearVelocity = new(horizontalVelocity, -speed);
    }
}
