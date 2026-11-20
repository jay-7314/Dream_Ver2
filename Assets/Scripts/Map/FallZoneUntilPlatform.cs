using UnityEngine;

public class FallZoneUntilPlatform : MonoBehaviour
{
    [SerializeField] GameObject platform;
    Collider2D zone;

    private void Awake()
    {
        zone = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (platform == null || zone == null) return;
        zone.enabled = !platform.activeInHierarchy;
    }
}
