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
        //spawn bounds
        Bounds bounds = spawnArea.bounds;

        //volume
        float totalArea = bounds.size.x * bounds.size.y * bounds.size.z;

        //number of asteroids
        int asteroidCount = Mathf.RoundToInt((totalArea / areaSize) * density);
        int spawned = 0;
        int attempts = 0;

        //spawn
        while (spawned < asteroidCount && attempts < asteroidCount)
        {
            attempts++;

            //pos
            Vector3 position = new Vector3(Random.Range(bounds.min.x, bounds.max.x), Random.Range(bounds.min.y, bounds.max.y), Random.Range(bounds.min.z, bounds.max.z));

            //prefab
            GameObject prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];

            if (prefab == null) continue;

            //rotation
            GameObject asteroid = Instantiate(prefab, position, Random.rotation);

            //size
            float scale = Random.Range(minScale, maxScale);
            asteroid.transform.localScale *= scale;

            spawned++;
        }
    }
}