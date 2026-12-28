using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventoryItemUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Элементы префаба")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI countText; // Для количества патронов или стака

    private InventoryItem item;
    private InventoryUI inventoryUI;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private bool isDragging;
    private bool dragRotated; // Временный поворот во время перетаскивания

    public InventoryItem Item => item;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Init(InventoryItem itemInstance, InventoryUI ui, float cellSize)
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>(); // <--- СТРАХОВКА, если панель была закрыта!

        item = itemInstance;
        inventoryUI = ui;
        dragRotated = item.isRotated;

        if (itemIcon != null)
            itemIcon.sprite = item.data.icon;

        UpdateText();
        UpdateVisualSizeAndRotation(item.isRotated, cellSize);
    }

    private void UpdateText()
    {
        if (countText == null) return;

        if (item.data.category == ItemCategory.Magazine)
            countText.text = $"{item.currentAmmo}/{item.data.magazineCapacity}";
        else if (item.data.isStackable && item.stackCount > 1)
            countText.text = item.stackCount.ToString();
        else
            countText.text = "";
    }

    // Меняет размер и поворот картинки при вращении клавишей R
    public void UpdateVisualSizeAndRotation(bool rotated, float cellSize)
    {
        // Размер задаем в базовых (неповёрнутых) пропорциях, а поворачиваем сам RectTransform!
        rectTransform.sizeDelta = new Vector2(item.data.width * cellSize, item.data.height * cellSize);
        rectTransform.localRotation = rotated ? Quaternion.Euler(0f, 0f, -90f) : Quaternion.identity;

        // Чтобы текст количества патронов не переворачивался боком вместе с картинкой:
        if (countText != null)
            countText.rectTransform.localRotation = rotated ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.identity;
    }

    private void Update()
    {
        // Поворот предмета на 90 градусов по клавише R во время перетаскивания!
        if (isDragging && UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
        {
            dragRotated = !dragRotated;
            UpdateVisualSizeAndRotation(dragRotated, inventoryUI.CellSize);
        }
    }

    private Vector3 dragOffset; // Смещение между углом предмета и курсором

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        dragRotated = item.isRotated;

        // Запоминаем разницу между позицией предмета и точкой, куда кликнул курсор
        dragOffset = rectTransform.position - (Vector3)eventData.position;

        canvasGroup.alpha = 0.7f;
        canvasGroup.blocksRaycasts = false;
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Двигаем предмет с сохранением точки захвата!
        rectTransform.position = (Vector3)eventData.position + dragOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        // Передаём саму позицию угла предмета, а точный расчёт клетки сделаем внутри InventoryUI
        inventoryUI.TryDropItemByWorldPos(this, rectTransform.position, dragRotated);
    }
}
