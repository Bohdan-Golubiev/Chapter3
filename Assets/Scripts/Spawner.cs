using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject EntityToSpawn;

    public SpawnManagerScriptableObject SpawnManagerValues;

    private int _instanceNumber = 1;

    void Start()
    {
        SpawnEntities();
    }

    void SpawnEntities()
    {
        int currentSpawnPointIndex = 0;

        for (int i = 0; i < SpawnManagerValues.SpawnPoints.Length; i++)
        {
            GameObject currentEntity = Instantiate(EntityToSpawn, SpawnManagerValues.SpawnPoints[currentSpawnPointIndex], Quaternion.identity);

            currentEntity.name = SpawnManagerValues.PrefabName + _instanceNumber;

            currentSpawnPointIndex = (currentSpawnPointIndex + 1) % SpawnManagerValues.SpawnPoints.Length;

            _instanceNumber++;
        }
    }
}