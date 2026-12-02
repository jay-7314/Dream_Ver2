using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class RushEntry
{
    public GameObject prefab;
    public float weight = 1f;
    public float unlockTime = 0f;
}

public class RushSpawner : MonoBehaviour
{
    [SerializeField] RushEntry[] entries;
    [SerializeField] int holeCount = 4;
    [SerializeField] float minX = 4f;
    [SerializeField] float maxX = 28f;
    [SerializeField] float minHoleGap = 4f;
    [SerializeField] float spawnY = 22f;
    [SerializeField] float spreadX = 1.5f;
    [SerializeField] float duration = 180f;
    [SerializeField] float startDelay = 0f;
    [SerializeField] float startInterval = 3f;
    [SerializeField] float endInterval = 1.2f;
    [SerializeField] float endlessInterval = 1.5f;
    [SerializeField] int maxAlive = 10;
    [SerializeField] bool autoStart = false;
    public UnityEvent onRushEnded;

    float[] holeX;
    float elapsed;
    bool running;

    public float Remaining => Mathf.Max(0, duration - elapsed);
    public bool IsRunning => running;

    void Start()
    {
        if (autoStart) StartRush();
    }

    public void StartRush()
    {
        if (running) return;
        PickHoles();
        running = true;
        StartCoroutine(Run());
    }

    public void StartEndless()
    {
        if (running) return;
        if (holeX == null) PickHoles();
        running = true;
        StartCoroutine(RunEndless());
    }

    public void StopRush()
    {
        running = false;
    }

    void Update()
    {
        if (running) elapsed += Time.deltaTime;
    }

    void PickHoles()
    {
        holeX = new float[holeCount];
        for (int i = 0; i < holeCount; i++)
        {
            float x = minX;
            for (int tries = 0; tries < 50; tries++)
            {
                x = Random.Range(minX, maxX);
                bool ok = true;
                for (int j = 0; j < i; j++)
                {
                    if (Mathf.Abs(holeX[j] - x) < minHoleGap) { ok = false; break; }
                }
                if (ok) break;
            }
            holeX[i] = x;
        }
    }

    IEnumerator Run()
    {
        yield return CoroutineData.GetWaitForSeconds(startDelay);
        while (elapsed < duration)
        {
            if (EnemyRegistry.All.Count < maxAlive) SpawnOne();

            float t = Mathf.Clamp01(elapsed / duration);
            yield return CoroutineData.GetWaitForSeconds(Mathf.Lerp(startInterval, endInterval, t));
        }
        running = false;
        onRushEnded.Invoke();
    }

    IEnumerator RunEndless()
    {
        while (running)
        {
            if (EnemyRegistry.All.Count < maxAlive) SpawnOne();
            yield return CoroutineData.GetWaitForSeconds(endlessInterval);
        }
    }

    void SpawnOne()
    {
        GameObject prefab = PickPrefab();
        if (prefab == null) return;

        float x = holeX[Random.Range(0, holeX.Length)] + Random.Range(-spreadX, spreadX);
        GameObject g = Instantiate(prefab, new Vector3(x, spawnY, 0f), Quaternion.identity);
        g.SetActive(true);
    }

    GameObject PickPrefab()
    {
        float total = 0f;
        foreach (RushEntry e in entries)
        {
            if (e.prefab != null && e.unlockTime <= elapsed) total += e.weight;
        }
        if (total <= 0f) return null;
        float r = Random.Range(0f, total);
        foreach (RushEntry e in entries)
        {
            if (e.prefab == null || e.unlockTime > elapsed) continue;
            r -= e.weight;
            if (r <= 0f) return e.prefab;
        }
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(minX, spawnY, 0f), new Vector3(maxX, spawnY, 0f));
    }
}