using UnityEngine;

[DefaultExecutionOrder(300)]
public class Parallax : MonoBehaviour
{
    [SerializeField] Transform cam;
    [SerializeField, Range(0f, 1f)] float followRatio = 0.8f;

    Vector3 startPos;
    Vector3 camStart;

    void Start()
    {
        startPos = transform.position;
        camStart = cam.position;
    }

    void LateUpdate()
    {
        Vector3 delta = cam.position - camStart;
        transform.position = new Vector3(startPos.x + delta.x * followRatio, startPos.y + delta.y * followRatio, startPos.z);
    }
}