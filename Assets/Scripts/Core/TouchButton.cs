using UnityEngine;
using UnityEngine.EventSystems;

public enum TouchAction { Left, Right, Jump, Attack, Dash, Interact, Enter }

public class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] TouchAction action;

    public void OnPointerDown(PointerEventData eventData)
    {
        switch (action)
        {
            case TouchAction.Left: TouchInput.left = true; break;
            case TouchAction.Right: TouchInput.right = true; break;
            case TouchAction.Jump: TouchInput.PressJump(); break;
            case TouchAction.Attack: TouchInput.PressAttack(); break;
            case TouchAction.Dash: TouchInput.PressDash(); break;
            case TouchAction.Interact: TouchInput.PressInteract(); break;
            case TouchAction.Enter: TouchInput.PressEnter(); break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (action == TouchAction.Left) TouchInput.left = false;
        if (action == TouchAction.Right) TouchInput.right = false;
    }

    void OnDisable()
    {
        if (action == TouchAction.Left) TouchInput.left = false;
        if (action == TouchAction.Right) TouchInput.right = false;
    }
}