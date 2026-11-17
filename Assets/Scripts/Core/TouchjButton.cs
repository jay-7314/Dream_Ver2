using UnityEngine;
using UnityEngine.EventSystems;

public enum TouchAction
{
    Left,
    Right,
    Jump,
    Attack,
    Dash
}

public class TouchjButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] TouchAction action;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (action == TouchAction.Left) TouchInput.left = true;
        else if (action == TouchAction.Right) TouchInput.right = true;
        else if (action == TouchAction.Jump) TouchInput.PressJump();
        else if (action == TouchAction.Attack) TouchInput.PressAttack();
        else if (action == TouchAction.Dash) TouchInput.PressDash();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (action == TouchAction.Left) TouchInput.left = false;
        else if (action == TouchAction.Right) TouchInput .right = false;
    }

    private void OnDisable()
    {
        if (action == TouchAction.Left) TouchInput.left = false;
        else if (action == TouchAction.Right) TouchInput.right = false;
    }
}
