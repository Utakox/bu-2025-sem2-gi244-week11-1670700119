using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Wave[] waves;

    public Transform[] spawnPoints;
    public GameObject enemyPrefab;
    public GameObject powerUpPrefab;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {

        for (int i = 0; i < waves.Length; i++)
        {
            Wave wave = waves[i];

            Debug.Log("Start Wave " + (i + 1));

 
            yield return new WaitForSeconds(wave.delayStart);


            for (int j = 0; j < wave.totalSpawnEnemies; j++)
            {
                SpawnEnemy(wave);

                yield return new WaitForSeconds(wave.spawnInterval);
            }


            for (int k = 0; k < wave.numberOfPowerUp; k++)
            {
                SpawnPowerUp(wave);
            }

            Debug.Log("End Wave " + (i + 1));
        }

        Debug.Log("All Waves Finished");
    }

    void SpawnEnemy(Wave wave)
    {
        int randomIndex = Random.Range(0, wave.numberOfRandomSpawnPoint);

        Transform spawnPoint = spawnPoints[randomIndex];

        Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }

    void SpawnPowerUp(Wave wave)
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform spawnPoint = spawnPoints[randomIndex];

        Instantiate(powerUpPrefab, spawnPoint.position, Quaternion.identity);
    }
}