using System;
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

    [Header("Power-Up Drops")]
    [SerializeField] private GameObject[] powerUpPrefabs;
    [SerializeField, Range(0.0f, 1.0f)] private float dropChance = 0.25f;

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
        TryDropPowerUp();
        DestroySelf(0.0f);
    }

    private void TryDropPowerUp()
    {
        if (powerUpPrefabs == null || powerUpPrefabs.Length == 0) return;

        if(UnityEngine.Random.value <= dropChance)
        {
            int radomIndex = UnityEngine.Random.Range(0, powerUpPrefabs.Length);
            Instantiate(powerUpPrefabs[radomIndex], transform.position, Quaternion.identity);
        }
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
