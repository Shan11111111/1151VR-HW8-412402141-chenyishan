
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileControlButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerExitHandler
{
    public enum ControlType
    {
        Left,
        Right,
        Jump
    }

    public ControlType controlType;
    public PlayerController player;

    private int? activePointerId;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null || activePointerId.HasValue)
            return;

        activePointerId = eventData.pointerId;

        switch (controlType)
        {
            case ControlType.Left:
                player.SetMoveLeft(true);
                break;

            case ControlType.Right:
                player.SetMoveRight(true);
                break;

            case ControlType.Jump:
                player.RequestJump();
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (activePointerId == eventData.pointerId)
        {
            ReleaseButton();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (activePointerId == eventData.pointerId)
        {
            ReleaseButton();
        }
    }

    void OnDisable()
    {
        ReleaseButton();
    }

    void ReleaseButton()
    {
        activePointerId = null;

        if (player == null)
            return;

        switch (controlType)
        {
            case ControlType.Left:
                player.SetMoveLeft(false);
                break;

            case ControlType.Right:
                player.SetMoveRight(false);
                break;
        }
    }
}
