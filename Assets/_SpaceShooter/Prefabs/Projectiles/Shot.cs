using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Shot : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float timeToDestroy = 1f;
    private Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rigidbody.linearVelocity = transform.up * speed;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitBot"))
        {
            Destroy(gameObject, timeToDestroy);
        }
    }
}
