using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 1.2f, 0f);

    private void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
    }

    public void Setup(Transform t, Vector3 o)
    {
        target = t;
        offset = o;
    }
}
