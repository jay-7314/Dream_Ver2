using UnityEngine;
using UnityEngine.EventSystems;

public class TitleCharacter : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] TitleController controller;
    [SerializeField] CharacterData data;
    Animator animator;
    public CharacterData Data => data;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("Running", true);
    }

    public void SetRunning(bool running)
    {
        animator.SetBool("Running", running);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        controller.SelectCharacter(this);
    }
   
}
