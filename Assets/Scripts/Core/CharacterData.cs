using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Dream/Character Data")]
public class CharacterData : ScriptableObject
{
    public string displayName;
    [TextArea(2, 4)] public string trait;
    [TextArea(4, 10)] public string story;

    [Header("능력치")]
    public int maxHealth = 5;
    public float moveSpeed = 4f;
    public float jumpPower = 12f;
    public float dashSpeed = 12f;
    public float dashCooldown = 0.5f;
    public int attackDamage = 1;
    public int defense;
    public int maxMp = 50;
    public float mpRegen = 1f;

    [Header("외형")]
    public Sprite portrait;
    public AnimatorOverrideController overrideController;
    public Sprite mapIdle;
    public Sprite[] mapRunFrames;
    public float hpBarOffsetY = 0.65f;

    [Header("충돌영역")]
    public Vector2 colliderOffset = new Vector2(0f, 0.5163f);
    public Vector2 colliderSize = new Vector2(0.328125f, 1.135715f);

    [Header("장비")]
    public WeaponKind weaponKind;
}