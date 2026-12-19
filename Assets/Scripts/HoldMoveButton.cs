using UnityEngine;
using UnityEngine.EventSystems;

public class HoldMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private PlayerFighterController player;
    private Vector2 direction;

    public void Configure(PlayerFighterController controller, Vector2 moveDirection)
    {
        player = controller;
        direction = moveDirection;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player != null) player.SetMove(direction);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player != null) player.StopMove();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (player != null) player.StopMove();
    }
}
