using System.Collections.Generic;
using UnityEngine;

public class BossArena : MonoBehaviour
{
    GameObject[] enemyPrefabs;
    float spacing = 3f;
    bool isFinal;
    bool stopped;
    readonly List<GameObject> spawned = new List<GameObject>();

    public void Setup(GameObject[] prefabs, float enemySpacing, bool final = false)
    {
        enemyPrefabs = prefabs;
        spacing = enemySpacing;
        isFinal = final;
    }

    void Update()
    {
        if (!stopped)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            if (transform.position.x > cam.transform.position.x) return;

            stopped = true;
            StageFlow.Stopped = true;
            SpawnEnemies();
            return;
        }

        if (AllDead())
        {
            if (isFinal)
            {
                StageClear clear = FindFirstObjectByType<StageClear>();
                if (clear != null) clear.OnBossDied();
            }
            else
            {
                StageFlow.Stopped = false;
            }
            enabled = false;
        }
    }

    void SpawnEnemies()
    {
        if (enemyPrefabs == null) return;

        FlowPlatform fp = GetComponent<FlowPlatform>();
        int count = enemyPrefabs.Length;

        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) * 0.5f) * spacing;
            Vector3 pos = new Vector3(transform.position.x + offset, transform.position.y + 2f, 0f);
            GameObject e = Instantiate(enemyPrefabs[i], pos, Quaternion.identity);
            spawned.Add(e);
            e.SetActive(true);
            if (fp != null) fp.AddRider(e);
        }
    }

    bool AllDead()
    {
        foreach (GameObject e in spawned)
        {
            if (e == null) continue;

            Health h = e.GetComponent<Health>();
            if (h != null && !h.IsDead) return false;
        }
        return true;
    }
}