using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Heal, RapidFire, BonusPoints }

    [SerializeField] private PowerUpType type;
    [SerializeField] private float movementSpeed = 3.5f;
    [SerializeField] private int amount = 25;
    [SerializeField] private float lifeTime = 12.0f;

    private Rigidbody2D rigidbody;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        float[] angles = { 45.0f, 135.0f, 225.0f, 315.0f };
        float chosenAngle = angles[Random.Range(0, angles.Length)] * Mathf.Deg2Rad;
        Vector2 direction = new(Mathf.Cos(chosenAngle), Mathf.Sin(chosenAngle));
        rigidbody.linearVelocity = direction * movementSpeed;
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        switch (type)
        {
            case PowerUpType.Heal:
                collision.gameObject.GetComponent<PlayerHealth>()?.Heal(amount);
                break;
            case PowerUpType.RapidFire:

                break;
            case PowerUpType.BonusPoints:
            default:
                ScoreManager.Instance?.AddKillScore(amount);
                break;
        }

        Destroy(gameObject);
    }
}
