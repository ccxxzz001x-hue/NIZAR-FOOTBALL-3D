
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;
    public PlayerController playerController;

    private Vector2 input;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 position;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background,
            eventData.position,
            eventData.pressEventCamera,
            out position))
        {
            float halfWidth = background.rect.width / 2f;
            float halfHeight = background.rect.height / 2f;

            input = new Vector2(
                position.x / halfWidth,
                position.y / halfHeight
            );

            input = Vector2.ClampMagnitude(input, 1f);

            handle.anchoredPosition = new Vector2(
                input.x * halfWidth,
                input.y * halfHeight
            );
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        input = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    void Update()
    {
        if (playerController != null)
            playerController.SetMovement(input);
    }
}
