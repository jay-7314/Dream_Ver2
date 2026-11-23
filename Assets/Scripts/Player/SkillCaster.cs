using System.Collections.Generic;
using UnityEngine;

public class SkillCaster : MonoBehaviour
{
    [SerializeField] SkillData testSkill;

    PlayerMana mana;
    PlayerEquipStats stats;
    PlayerController controller;
    Health health;

    Dictionary<SkillData, float> readyTime = new Dictionary<SkillData, float>();

    private void Awake()
    {
        mana = GetComponent<PlayerMana>();
        stats = GetComponent<PlayerEquipStats>();
        controller = GetComponent<PlayerController>();
        health = GetComponent<Health>();
    }

    public float Remaining(SkillData skill)
    {
        if (skill == null) return 0f;
        float ready;
        if (!readyTime.TryGetValue(skill, out ready)) return 0f;
        return Mathf.Max(0f, ready - Time.time);
    }

    public bool Use(SkillData skill)
    {
        if (skill == null) return false;

        if (Remaining(skill) > 0f)
        {
            Debug.Log($"쿨타임 중입니다. : {Remaining(skill).ToString("F1")} 초");
            return false;
        }

        if (skill.type == SkillType.Heal)
        {
            if (health == null || health.IsDead || health.Current >= health.Max)
            {
                Debug.Log("회복할 필요가 없습니다.");
                return false;
            }
        }

        if (mana == null || !mana.TrySpend(skill.mpCost))
        {
            Debug.Log("MP가 부족합니다.");
            return false;
        }

        readyTime[skill] = Time.time + skill.cooldown;

        if (skill.type == SkillType.Attack)
        {
            stats.AddBuff(skill.attackBonus, 0, skill.duration);
        }
        else if (skill.type == SkillType.Defense)
        {
            stats.AddBuff(0, skill.defenseBonus, skill.duration);
        }
        else if (skill.type == SkillType.Move)
        {
            controller.AddSpeedBuff(skill.speedRatio, skill.duration);
        }
        else if (skill.type == SkillType.Heal)
        {
            health.Heal(skill.healAmount);
        }
        return true;
    }

    [ContextMenu("Test Use Skill")]
    void TestUse()
    {
        Debug.Log($"스킬 사용 : {Use(testSkill)},  남은 MP {mana.Current}");
    }
}