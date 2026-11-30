using System.Collections;
using UnityEngine;

[System.Serializable]
public class WaveSpawnEntry
{
    public GameObject prefab;
    public float weight = 1f;
    public float unlockTime = 0f;
}

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] WaveSpawnEntry[] entries;
    [SerializeField] Transform spawnPoint;
    [SerializeField] Transform castle;
    [SerializeField] float startDelay = 3f;
    [SerializeField] float interval = 4f;
    [SerializeField] int maxAlive = 8;
    [SerializeField] float spreadX = 1f;

    bool running = true;
    float playTime;

    void Update()
    {
        playTime += Time.deltaTime;
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(startDelay);

        while (running)
        {
            if (EnemyRegistry.All.Count < maxAlive) SpawnOne();
            yield return new WaitForSeconds(interval);
        }
    }

    GameObject PickPrefab()
    {
        float total = 0f;
        foreach (WaveSpawnEntry en in entries)
        {
            if (en.prefab == null || playTime < en.unlockTime) continue;
            total += en.weight;
        }
        if (total <= 0f) return null;

        float r = Random.value * total;
        GameObject last = null;
        foreach (WaveSpawnEntry en in entries)
        {
            if (en.prefab == null || playTime < en.unlockTime) continue;
            last = en.prefab;
            r -= en.weight;
            if (r <= 0f) return en.prefab;
        }
        return last;
    }

    void SpawnOne()
    {
        GameObject prefab = PickPrefab();
        if (prefab == null) return;

        Vector3 pos = spawnPoint.position + new Vector3(Random.Range(-spreadX, spreadX), 0f, 0f);
        GameObject e = Instantiate(prefab, pos, Quaternion.identity);

        EnemyChase chase = e.GetComponent<EnemyChase>();
        if (chase != null) chase.SetCastle(castle);
    }

    public void StopSpawning()
    {
        running = false;
    }
}