using System.Collections;
using UnityEngine;

public class EnemyCore : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private float lifeTime = 10f;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float shotRate = 1.0f;

    void Start()
    {
        StartCoroutine(SpawnerRoutine());
        DestroySelf(lifeTime);
    }

    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("ShotPlayer"))
        {
            Destroy(collision.gameObject);
            DestroySelf(0f);
        }
    }

    private void DestroySelf(float inSenconds)
    {
        Destroy(gameObject, inSenconds);
    }

    IEnumerator SpawnerRoutine()
    {
        while (true)
        {
            Instantiate(shotPrefab, shotPosition.position, shotPosition.rotation);
            yield return new WaitForSeconds(shotRate);
        }
    }
}
