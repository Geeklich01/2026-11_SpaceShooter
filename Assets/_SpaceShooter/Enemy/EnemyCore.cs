using System.Collections;
using UnityEngine;

public class EnemyCore : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private float timeToDestroy = 1.0f;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float shotRate = 1.0f;

    void Start()
    {
        StartCoroutine(SpawnerRoutine());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("ShotPlayer"))
        {
            Destroy(collision.gameObject);
            DestroyNow();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitBot"))
        {
            Debug.Log("On Trigger" + collision.name);
            DestroySelf(timeToDestroy);
        }
        
    }

    private void DestroySelf(float inSenconds)
    {
        Destroy(gameObject, inSenconds);
    }

    private void DestroyNow()
    {
        DestroySelf(0.0f);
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
