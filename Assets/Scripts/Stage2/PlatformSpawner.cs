using UnityEngine;

[System.Serializable]
public class PlatformWave
{
    public bool isBoss;
    public bool isFinal;
    public GameObject[] enemies;
    public GameObject platformOverride;
}

public class PlatformSpawner : MonoBehaviour
{
    [SerializeField] GameObject platformPrefab;
    [SerializeField] GameObject monsterPlatformPrefab;
    [SerializeField] GameObject bossPlatformPrefab;
    [SerializeField] PlatformWave[] waves;
    [SerializeField] int minNormalBetween = 1;
    [SerializeField] int maxNormalBetween = 3;
    [SerializeField] float gap = 4f;
    [SerializeField] float minY = 0f;
    [SerializeField] float maxY = 1f;
    [SerializeField] float firstPlatformY = -0.4f;
    [SerializeField] float bossPlatformY = -0.4f;
    [SerializeField] float enemySpacing = 1f;
    [SerializeField] float bossSpacing = 3f;

    [Header("압정")]
    [SerializeField] GameObject spikePrefab;
    [SerializeField] float spikeChance = 0.85f;
    [SerializeField] float twoSpikeChance = 0.5f;
    [SerializeField] float spikeMinX = -0.3f;
    [SerializeField] float spikeMaxX = 1.8f;
    [SerializeField] float spikeY = 0.75f;

    Transform last;
    float lastHalf;
    int index;
    int normalLeft;
    bool firstDone;

    void Start()
    {
        StageFlow.Multiplier = 1f;
        StageFlow.Stopped = false;
        normalLeft = Random.Range(minNormalBetween, maxNormalBetween + 1);
    }

    void Update()
    {
        if (last != null && last.position.x + lastHalf > transform.position.x - gap) return;

        if (normalLeft > 0 || index >= waves.Length)
        {
            SpawnPlatform(null);
            normalLeft--;
        }
        else
        {
            SpawnPlatform(waves[index]);
            index++;
            normalLeft = Random.Range(minNormalBetween, maxNormalBetween + 1);
        }
    }

    float HalfWidth(GameObject prefab)
    {
        SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
        return sr != null ? sr.size.x * 0.5f : 0f;
    }

    void SpawnPlatform(PlatformWave wave)
    {
        bool isFirst = !firstDone;
        firstDone = true;

        bool isBoss = wave != null && wave.isBoss;
        bool hasEnemies = wave != null && wave.enemies != null && wave.enemies.Length > 0;

        float y;
        if (isBoss) y = bossPlatformY;
        else if (isFirst) y = firstPlatformY;
        else y = Random.Range(minY, maxY);

        GameObject prefab = platformPrefab;
        if (isBoss) prefab = wave.platformOverride != null ? wave.platformOverride : bossPlatformPrefab;
        else if (hasEnemies) prefab = monsterPlatformPrefab;

        float half = HalfWidth(prefab);
        float x = transform.position.x + half;
        GameObject platform = Instantiate(prefab, new Vector3(x, y, 0f), Quaternion.identity);

        last = platform.transform;
        lastHalf = half;

        if (isBoss)
        {
            BossArena arena = platform.GetComponent<BossArena>();
            if (arena != null && hasEnemies) arena.Setup(wave.enemies, bossSpacing, wave.isFinal);
            return;
        }

        if (!hasEnemies)
        {
            if (!isFirst) AddSpikes(platform);
            return;
        }

        FlowPlatform fp = platform.GetComponent<FlowPlatform>();
        int count = wave.enemies.Length;

        for (int i = 0; i < count; i++)
        {
            float offset = (i - (count - 1) * 0.5f) * enemySpacing;
            Vector3 pos = new Vector3(x + offset, y + 0.8f, 0f);
            GameObject e = Instantiate(wave.enemies[i], pos, Quaternion.identity);
            fp.AddRider(e);
        }
    }

    void AddSpikes(GameObject platform)
    {
        if (spikePrefab == null) return;
        if (Random.value > spikeChance) return;

        int count = Random.value < twoSpikeChance ? 2 : 1;
        float mid = (spikeMinX + spikeMaxX) * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float px;
            if (count == 1) px = Random.Range(spikeMinX, spikeMaxX);
            else if (i == 0) px = Random.Range(spikeMinX, mid - 0.5f);
            else px = Random.Range(mid + 0.5f, spikeMaxX);

            GameObject spike = Instantiate(spikePrefab, platform.transform);
            spike.transform.localPosition = new Vector3(px, spikeY, 0f);
        }
    }
}