using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] bool useCharacterOffset;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 o = offset;
        if (useCharacterOffset && CharacterApplier.Current != null)
        {
            o.y = CharacterApplier.Current.hpBarOffsetY;
        }

        transform.position = target.position + o;
    }

    public void Setup(Transform t, Vector3 o)
    {
        target = t;
        offset = o;
    }
}