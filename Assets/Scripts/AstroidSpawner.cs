using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    //variables
    //prefabs
    public GameObject[] asteroidPrefabs = new GameObject[9];

    //amount of asteroids
    public float density = 5f;
    public float areaSize = 100f;

    //randomize size
    public float minScale = 0.5f;
    public float maxScale = 1.5f;

    //spawn zone
    public BoxCollider spawnArea;


    private void Start()
    {
        SpawnAsteroids();
    }

    public void SpawnAsteroids()
    {
        // Get spawn area boundaries
        Bounds bounds = spawnArea.bounds;

        // Calculate total 3D volume
        float totalArea = bounds.size.x * bounds.size.y * bounds.size.z;

        // Calculate how many asteroids should spawn
        int asteroidCount = Mathf.RoundToInt((totalArea / areaSize) * density);
        int spawned = 0;
        int attempts = 0;

        // Randomly spawn asteroids until the target is reached
        while (spawned < asteroidCount && attempts < asteroidCount)
        {
            attempts++;

            // Random position inside spawn area
            Vector3 position = new Vector3(Random.Range(bounds.min.x, bounds.max.x), Random.Range(bounds.min.y, bounds.max.y), Random.Range(bounds.min.z, bounds.max.z));

            // Random asteroid prefab
            GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];

            if (prefab == null) continue;

            // Spawn asteroid with random rotation
            GameObject asteroid = Instantiate(prefab, position, Random.rotation);

            // Randomize size
            float scale = Random.Range(minScale, maxScale);
            asteroid.transform.localScale *= scale;

            spawned++;
        }

        // Display number of spawned asteroids
        Debug.Log("Spawned " + spawned + " asteroids.");
    }
}