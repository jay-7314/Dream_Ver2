using System.Collections;
using UnityEngine;

public class FallingSpikeSpawner : MonoBehaviour
{
    [SerializeField] GameObject spikePrefab;
    [SerializeField] GameObject floorSpikePrefab;
    [SerializeField] GameObject warningPrefab;
    [SerializeField] RushSpawner rush;
    [SerializeField] LayerMask groundMask;
    [SerializeField] float minX = 4f;
    [SerializeField] float maxX = 28f;
    [SerializeField] float spawnY = 22f;
    [SerializeField] float warnTime = 1f;
    [SerializeField] float fallbackY = 2f;
    [SerializeField] float floorChance = 0.4f;
    [SerializeField] float floorOffsetY = 0f;
    [SerializeField] float minInterval = 1.5f;
    [SerializeField] float maxInterval = 3.5f;

    float timer;
    bool started;
    bool stopped;

    public void Stop()
    {
        stopped = true;
    }

    void Update()
    {
        if (stopped) return;

        if (!started)
        {
            if (rush != null && rush.IsRunning) started = true;
            else return;
        }

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = Random.Range(minInterval, maxInterval);
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        float x = Random.Range(minX, maxX);
        float groundY = FindGroundY(x);
        bool fromFloor = floorSpikePrefab != null && Random.value < floorChance;

        GameObject warn = null;
        if (warningPrefab != null)
        {
            warn = Instantiate(warningPrefab, new Vector3(x, groundY + 0.05f, 0f), Quaternion.identity);
        }

        yield return new WaitForSeconds(warnTime);

        if (warn != null) Destroy(warn);
        if (stopped) yield break;

        if (fromFloor)
        {
            Vector3 pos = new Vector3(x, groundY + floorOffsetY, 0f);
            Instantiate(floorSpikePrefab, pos, floorSpikePrefab.transform.rotation);
        }
        else if (spikePrefab != null)
        {
            Vector3 pos = new Vector3(x, spawnY, 0f);
            Instantiate(spikePrefab, pos, spikePrefab.transform.rotation);
        }
    }

    float FindGroundY(float x)
    {
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(x, spawnY), Vector2.down, 100f, groundMask);
        if (hit.collider != null) return hit.point.y;
        return fallbackY;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(minX, spawnY, 0f), new Vector3(maxX, spawnY, 0f));
    }
}