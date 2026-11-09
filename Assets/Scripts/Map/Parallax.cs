using UnityEngine;

[DefaultExecutionOrder(300)]
public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField, Range(0f, 1f)] private float followRatio = 0.8f;

    private Vector3 startPos;
    private Vector3 camStart;

    private void Start()
    {
        startPos = transform.position;
        camStart = cam.position;
    }

    private void LateUpdate()
    {
        Vector3 delta = cam.position - camStart;
        transform.position = new Vector3(startPos.x + delta.y * followRatio, startPos.y + delta.y * followRatio, startPos.z);
    }
}
