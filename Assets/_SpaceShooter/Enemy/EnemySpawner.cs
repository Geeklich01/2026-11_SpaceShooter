using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Limits")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform botRight;

    [Header("Enemies")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int minWaveSize = 3;
    [SerializeField] private int maxWaveSize = 5;
    
    [Header("Timers")]
    [SerializeField] private float spawnWaveDelay = 1.0f;
    [SerializeField] private float spawnDelay = 1.0f;
    
    void Start()
    {
        StartCoroutine(SpawnerRoutine());
    }

    IEnumerator SpawnerRoutine()
    {
        while (true)
        {
            int groupSize = Random.Range(minWaveSize, maxWaveSize + 1);
            float randX = Random.Range(topLeft.position.x, botRight.position.x);
            float randY = Random.Range(topLeft.position.y, botRight.position.y);
            Vector3 spawnPosition = new Vector3(randX, randY);

            for (int i = 0; i < groupSize; i++)
            {
                Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
                yield return new WaitForSeconds(spawnDelay);
            }

            yield return new WaitForSeconds(spawnWaveDelay);
        }
    }
}
