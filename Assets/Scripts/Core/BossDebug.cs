using UnityEngine;

public class BossDebug : MonoBehaviour
{
    void OnEnable()
    {
        Debug.Log($"[BossDebug] 켜짐 위치={transform.position}");
    }

    void OnDisable()
    {
        Debug.Log($"[BossDebug] 꺼짐!\n{System.Environment.StackTrace}");
    }
}