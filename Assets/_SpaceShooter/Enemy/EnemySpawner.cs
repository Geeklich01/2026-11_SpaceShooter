using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform botRight;
    [SerializeField] float spawnDelay = 3f;
    void Start()
    {
        StartCoroutine(SpawnerRoutine());
    }

    IEnumerator SpawnerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            float randX = Random.Range(topLeft.position.x, botRight.position.x);
            float randY = Random.Range(topLeft.position.y, botRight.position.y);

            Vector3 spawnPosition = new Vector3(randX, randY);

            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
