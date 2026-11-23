using UnityEngine;

public class CharacterApplier : MonoBehaviour
{
    [SerializeField] CharacterData[] charaters;

    public static CharacterData Current { get; private set; }

    public static WeaponKind AllowedWeapon
    {
        get { return Current != null ? Current.weaponKind : WeaponKind.None; }
    }

    private void Start()
    {
        int index = Mathf.Clamp(SaveData.SelectedCharacter, 0, charaters.Length - 1);
        CharacterData data = charaters[index];
        Current = data;

        GetComponent<PlayerController>().ApplyStats(data);
        GetComponent<Health>().SetMaxHealth(data.maxHealth + SaveData.BonusHealth);
        CapsuleCollider2D col = GetComponent<CapsuleCollider2D>();
        col.offset = data.colliderOffset;
        col.size = data.colliderSize;

        if (data.overrideController != null)
        {
            GetComponent<Animator>().runtimeAnimatorController = data.overrideController;
        }
    }
}