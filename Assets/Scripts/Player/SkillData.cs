using UnityEngine;

public enum SkillType { Attack, Move, Defense, Heal}

[CreateAssetMenu(menuName ="Dream/Skill")]
public class SkillData : ScriptableObject
{
    public string skillId;
    public string displayName;
    [TextArea] public string description;
    public SkillType type;

    [Header("사용조건")]
    public int mpCost = 10;
    public float cooldown = 10f;
    public int scorePrice = 10;

    [Header("효과(지속 시간 동안)")]
    public float duration = 10f;
    public int attackBonus;
    public int defenseBonus;    
    public float speedRatio = 1f;
    public int healAmount;
}
