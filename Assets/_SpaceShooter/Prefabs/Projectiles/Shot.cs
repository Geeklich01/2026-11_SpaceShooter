using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Shot : MonoBehaviour
{
    [SerializeField] private float timeToDestroy = 1f;
    [SerializeField] private float speed = 20f;
    [SerializeField] private int damage = 20;
    [SerializeField] private string targetTag = "Enemy";

    private Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rigidbody.linearVelocity = transform.up * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(targetTag)) return;

        if (collision.TryGetComponent(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(damage);
        }
        else if (collision.TryGetComponent(out EnemyCore enemyCore))
        {
            enemyCore.Die();
        }

        Destroy(gameObject);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitBot"))
        {
            Destroy(gameObject, timeToDestroy);
        }
    }
}
