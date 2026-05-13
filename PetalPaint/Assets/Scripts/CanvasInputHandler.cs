using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class CanvasInputHandler : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private RectTransform _rect;
    private bool _isPainting;

    void Awake()
    {
        _rect = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData e)
    {
        _isPainting = true;
        TryPaint(e);
    }

    public void OnDrag(PointerEventData e)
    {
        if (_isPainting) TryPaint(e);
    }

    public void OnPointerUp(PointerEventData e)
    {
        _isPainting = false;
    }

    void TryPaint(PointerEventData e)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rect, e.position, e.pressEventCamera, out Vector2 local))
            return;

        Rect r = _rect.rect;

        // Clamp to canvas bounds
        if (!r.Contains(local)) return;

        // Convert local point (-halfW .. +halfW) to UV (0..1)
        Vector2 uv = new Vector2(
            (local.x - r.xMin) / r.width,
            (local.y - r.yMin) / r.height
        );

        PaintManager.Instance.PaintAtUV(uv);
    }
}