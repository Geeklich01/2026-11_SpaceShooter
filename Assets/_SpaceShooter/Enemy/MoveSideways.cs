using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MoveSideways : EnemyMovement
{
    [SerializeField] private float minDelaySideways = 0.0f;
    [SerializeField] private float maxDelaySideways = 1.0f;
    private Vector2 direction;
    private bool mustForward = true;
    
    private void Start()
    {
        direction = gameObject.transform.position.x >= 0 ? new(1.0f, 0.0f) : new(-1.0f, 0.0f);
    }

    protected override void Move()
    {
        if (mustForward)
        {
            rigidbody.linearVelocity = Vector2.down * speed;
        }
        else
        {
            rigidbody.linearVelocity = direction * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitSide"))
        {
            direction *= -1;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitTop"))
        {
            float delay = Random.Range(minDelaySideways, maxDelaySideways);
            StartCoroutine(disableForwardIn(delay));
        }
    }

    private IEnumerator disableForwardIn(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        mustForward = false;
    }
}
