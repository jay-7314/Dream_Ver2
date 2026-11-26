using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [SerializeField] GameObject platformPrefab;
    [SerializeField] float interval = 2f;
    [SerializeField] float minY = 0f;
    [SerializeField] float maxY = 1f;

    float timer;

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = interval;
        float y = Random.Range(minY, maxY);
        Instantiate(platformPrefab, new Vector3(transform.position.x, y, 0f), Quaternion.identity);
    }
}
