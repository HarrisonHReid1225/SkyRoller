using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformGenerator : MonoBehaviour
{
    [Header("Generation Settings")]
    [SerializeField] private List<GameObject> platformPrefabs;
    [SerializeField] private GameObject startingPlatformPrefab; 
    [SerializeField] private Transform playerTransform;
    
    [SerializeField] private float platformLength = 10f;
    [SerializeField] private int initialPlatformsCount = 5;
    [SerializeField] private float spawnSafeDistance = 60f;

    private List<GameObject> activePlatforms = new List<GameObject>();
    private float nextSpawnZ = 0f;

    private void Start()
    {
        SpawnPlatform(startingPlatformPrefab);

        for (int i = 1; i < initialPlatformsCount; i++)
        {
            SpawnRandomPlatform();
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        if (playerTransform.position.z + spawnSafeDistance > nextSpawnZ - platformLength)
        {
            SpawnRandomPlatform();
            RemoveOldestPlatform();
        }
    }

    private void SpawnRandomPlatform()
    {
        if (platformPrefabs == null || platformPrefabs.Count == 0) return;
        
        int randomIndex = Random.Range(0, platformPrefabs.Count);
        SpawnPlatform(platformPrefabs[randomIndex]);
    }

    private void SpawnPlatform(GameObject prefab)
    {
        Vector3 spawnPosition = new Vector3(0f, 0f, nextSpawnZ);
        GameObject platform = Instantiate(prefab, spawnPosition, Quaternion.identity, transform);
        activePlatforms.Add(platform);
        nextSpawnZ += platformLength;
    }

    private void RemoveOldestPlatform()
    {
        if (activePlatforms.Count > initialPlatformsCount)
        {
            GameObject oldest = activePlatforms[0];
            
            if (playerTransform != null && playerTransform.position.z > oldest.transform.position.z + platformLength)
            {
                activePlatforms.RemoveAt(0);
                Destroy(oldest);
            }
        }
    }
}