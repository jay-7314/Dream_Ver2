using UnityEngine;

public class CameraAnchor : MonoBehaviour
{
    [SerializeField] float fixedX = -7.69f;
    [SerializeField] float fixedY = -0.36f;

    void LateUpdate()
    {
        transform.position = new Vector3(fixedX, fixedY, 0f);
    }
}