using System.Collections;
using UnityEngine;

public class EnemyCore : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private float timeToDestroy = 1.0f;
    [SerializeField] private int baseValue = 200;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float shotRate = 1.0f;

    void Start()
    {
        StartCoroutine(SpawnerRoutine());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("LimitBot"))
        {
            DestroySelf(timeToDestroy);
        }
        
    }

    private void DestroySelf(float inSenconds)
    {
        Destroy(gameObject, inSenconds);
    }

    public void Die()
    {
        ScoreManager.Instance.AddKillScore(baseValue);
        SFXManager.Instance?.PlayEnemyDeath();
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
