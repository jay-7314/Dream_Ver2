using UnityEngine;

public class HealthBarSpawner : MonoBehaviour
{
    [SerializeField] GameObject barPrefab;
    [SerializeField] Vector3 offset = new Vector3(0f, 1f, 0f);

    GameObject bar;

    private void OnEnable()
    {
        bar = Instantiate(barPrefab);
        bar.GetComponent<FollowTarget>().Setup(transform, offset);
        bar.GetComponent<HealthBarUI>().Setup(GetComponent<Health>());
    }

    private void OnDisable()
    {
        if (bar != null) Destroy(bar);
    }
}
