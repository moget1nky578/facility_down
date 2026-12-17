using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableReloadPart : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Настройки перетаскивания")]
    [SerializeField] private RectTransform targetSlot;       // Передняя/целевая позиция (закрытый затвор)
    [SerializeField] private RectTransform lockedBackSlot;   // Задняя позиция (затворная задержка — опционально)
    [SerializeField] private float snapDistance = 60f;     // Дистанция захвата в пикселях
    [SerializeField] private bool lockAxisX = false;       // Блокировка оси X (для магазина)
    [SerializeField] private bool lockAxisY = false;       // Блокировка оси Y (для затвора)

    public Action OnSnappedToTarget;
    public bool CanDrag { get; set; } = true;

    private RectTransform rectTransform;
    private Canvas parentCanvas;
    private Vector2 defaultAnchoredPos;
    private Vector2 startAnchoredPos;
    private bool isLockedInPlace;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
        defaultAnchoredPos = rectTransform.anchoredPosition;
        startAnchoredPos = defaultAnchoredPos;
    }

    public void ResetPart(bool startLockedBack = false)
    {
        isLockedInPlace = false;

        if (startLockedBack && lockedBackSlot != null)
        {
            startAnchoredPos = lockedBackSlot.anchoredPosition;
        }
        else
        {
            startAnchoredPos = defaultAnchoredPos;
        }

        rectTransform.anchoredPosition = startAnchoredPos;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!CanDrag || isLockedInPlace) return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!CanDrag || isLockedInPlace || parentCanvas == null) return;

        Vector2 delta = eventData.delta / parentCanvas.scaleFactor;

        if (lockAxisX) delta.x = 0f;
        if (lockAxisY) delta.y = 0f;

        rectTransform.anchoredPosition += delta;

        if (targetSlot != null && Vector2.Distance(rectTransform.anchoredPosition, targetSlot.anchoredPosition) <= snapDistance)
        {
            CompleteSnap();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isLockedInPlace)
        {
            rectTransform.anchoredPosition = startAnchoredPos;
        }
    }

    private void CompleteSnap()
    {
        isLockedInPlace = true;
        rectTransform.anchoredPosition = targetSlot.anchoredPosition;
        OnSnappedToTarget?.Invoke();
    }
}
