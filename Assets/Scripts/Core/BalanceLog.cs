using UnityEngine;

public class BalanceLog : MonoBehaviour
{
    Health health;
    int hitsThisLife;
    int deaths;

    void Start()
    {
        health = GetComponent<Health>();
        health.onDamaged.AddListener(OnDamaged);
        health.onDied.AddListener(OnDied);
    }

    void OnDamaged()
    {
        hitsThisLife++;
        Debug.Log($"[밸런스] 피격 {hitsThisLife}회째 / 체력 {health.Current} / 위치 X {transform.position.x:F1}");
    }

    void OnDied()
    {
        deaths++;
        Debug.Log($"[밸런스] 사망 {deaths}번째 (이번 목숨 피격 {hitsThisLife}회) / 위치 X {transform.position.x:F1}");
        hitsThisLife = 0;
    }
}