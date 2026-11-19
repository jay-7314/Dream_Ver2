using UnityEngine;

public class CharacterApplier : MonoBehaviour
{
    [SerializeField] CharacterData[] charaters;

    private void Start()
    {
        int index = Mathf.Clamp(SaveData.SelectedCharacter, 0, charaters.Length - 1);
        CharacterData data = charaters[index];

        GetComponent<PlayerController>().ApplyStats(data);
        GetComponent<Health>().SetMaxHealth(data.maxHealth);
        CapsuleCollider2D col = GetComponent<CapsuleCollider2D>();
        col.offset = data.colliderOffset;
        col.size = data.colliderSize;

        if (data.overrideController != null)
        {
            GetComponent<Animator>().runtimeAnimatorController = data.overrideController;
        }
    }
}
