using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Limits")]
    [SerializeField] private Transform topLeft;
    [SerializeField] private Transform botRight;

    [Header("Enemies")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private int minWaveSize = 1;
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
            int spawnIndex = getSpawnIndex(groupSize);
            for (int i = 0; i < groupSize; i++)
            {
                Instantiate(enemyPrefabs[spawnIndex], spawnPosition, Quaternion.identity);
                yield return new WaitForSeconds(spawnDelay);
            }

            yield return new WaitForSeconds(spawnWaveDelay);
        }
    }

    private int getSpawnIndex(int groupSize)
    {
        if (groupSize > 3)
        {
            return 2;
        }
        else if (groupSize > 1) {
            return 1;
        } else
        {
            return 0;
        }
    }
}
