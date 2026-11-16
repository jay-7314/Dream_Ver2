using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class SpawnEntry
{
    public GameObject prefab;
    public Transform point;
}
public class ZoneSpawner : MonoBehaviour
{
    [SerializeField] SpawnEntry[] entries;
    public UnityEvent onCleared;

    int alive;
    bool spawned;

    private void OnEnable()
    {
        if (spawned) return;
        spawned = true;
        alive = entries.Length;

        foreach (SpawnEntry e in entries)
        {
            GameObject g = Instantiate(e.prefab, e.point.position, Quaternion.identity);
            g.SetActive(true);
            g.GetComponent<Health>().onDied.AddListener(OnOneDied);
        }
    }

    void OnOneDied()
    {
        alive--;
        Debug.Log($"구역 처치 남은 수 : {alive}");
        if (alive <= 0) onCleared.Invoke();
    }
}
