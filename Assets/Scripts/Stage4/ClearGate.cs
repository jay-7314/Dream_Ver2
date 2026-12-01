using UnityEngine;

public class ClearGate : MonoBehaviour
{
    [SerializeField] StageClear stageClear;

    bool bossDead;
    bool minionsCleared;
    bool fired;

    public void BossDied()
    {
        bossDead = true;
        Debug.Log($"[ClearGate] 보스 처치 신호 / 몬스터 전멸: {minionsCleared}");
        Check();
    }

    public void MinionsCleared()
    {
        minionsCleared = true;
        Debug.Log($"[ClearGate] 몬스터 전멸 신호 / 보스 처치: {bossDead}");
        Check();
    }

    void Check()
    {
        if (fired || !bossDead || !minionsCleared) return;
        if (stageClear == null)
        {
            Debug.LogError("[ClearGate] Stage Clear 칸이 비어 있습니다");
            return;
        }
        fired = true;
        Debug.Log("[ClearGate] 두 조건 달성 → 클리어");
        stageClear.OnBossDied();
    }
}