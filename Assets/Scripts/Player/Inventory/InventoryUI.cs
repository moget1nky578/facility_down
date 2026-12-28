using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private InventoryGrid targetGrid;
    [SerializeField] private PlayerInputHandler playerInput;
    [SerializeField] private GameObject inventoryPanel;

    [Header("Префабы и контейнеры")]
    [SerializeField] private RectTransform cellsContainer;
    [SerializeField] private RectTransform itemsContainer;
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private InventoryItemUI itemUIPrefab;

    [Header("Настройки сетки")]
    [SerializeField] private float cellSize = 64f;

    [Header("Тестовые предметы при старте")]
    [SerializeField] private List<ItemData> testStartItems;

    private List<GameObject> spawnedItems = new List<GameObject>();
    private bool isOpen;

    public float CellSize => cellSize;

    private void Start()
    {
        BuildGridBackground();

        if (testStartItems != null)
        {
            foreach (ItemData data in testStartItems)
            {
                if (data == null) continue;
                int startAmmo = data.category == ItemCategory.Magazine ? data.magazineCapacity : 0;
                int count = data.isStackable ? data.maxStackSize : 1;
                targetGrid.TryAutoAddItem(new InventoryItem(data, count, startAmmo));
            }
        }

        targetGrid.OnGridChanged += RefreshVisuals;
        RefreshVisuals();

        SetInventoryOpen(false);
    }

    private void OnDestroy()
    {
        if (targetGrid != null)
            targetGrid.OnGridChanged -= RefreshVisuals;
    }

    private void Update()
    {
        if (playerInput != null && playerInput.InventoryPressedThisFrame)
        {
            SetInventoryOpen(!isOpen);
        }
    }

    public void SetInventoryOpen(bool open)
    {
        isOpen = open;
        inventoryPanel.SetActive(isOpen);

        if (playerInput != null)
            playerInput.IsInMinigame = isOpen;

        if (isOpen)
            RefreshVisuals();
    }

    private void BuildGridBackground()
    {
        Vector2 totalSize = new Vector2(targetGrid.Width * cellSize, targetGrid.Height * cellSize);
        cellsContainer.sizeDelta = totalSize;
        itemsContainer.sizeDelta = totalSize;

        for (int y = 0; y < targetGrid.Height; y++)
        {
            for (int x = 0; x < targetGrid.Width; x++)
            {
                GameObject cell = Instantiate(cellPrefab, cellsContainer);
                RectTransform rt = cell.GetComponent<RectTransform>();
                rt.sizeDelta = new Vector2(cellSize - 2f, cellSize - 2f);
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(x * cellSize, -y * cellSize);
            }
        }
    }

    public void RefreshVisuals()
    {
        foreach (GameObject obj in spawnedItems)
            Destroy(obj);
        spawnedItems.Clear();

        foreach (InventoryItem item in targetGrid.AllItems)
        {
            InventoryItemUI ui = Instantiate(itemUIPrefab, itemsContainer);
            ui.Init(item, this, cellSize);

            RectTransform rt = ui.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);

            float posX = item.gridX * cellSize;
            float posY = -item.gridY * cellSize;

            if (item.isRotated)
                posY -= item.CurrentHeight * cellSize;

            rt.anchoredPosition = new Vector2(posX, posY);
            spawnedItems.Add(ui.gameObject);
        }
    }

    public void TryDropItemByWorldPos(InventoryItemUI draggedUI, Vector3 itemWorldPos, bool rotated)
    {
        // Переводим мировую позицию угла предмета в локальные координаты контейнера сетки (учитывает масштаб экрана!)
        Vector2 localPos = itemsContainer.InverseTransformPoint(itemWorldPos);

        // Если предмет повёрнут на -90°, его pivot оказался в нижнем левом углу — возвращаем точку наверх
        if (rotated)
        {
            int rotatedHeight = draggedUI.Item.data.width;
            localPos.y += rotatedHeight * cellSize;
        }

        // Берём центр первой (левой верхней) клетки предмета (+halfCell вправо и -halfCell вниз)
        float halfCell = cellSize * 0.5f;
        localPos.x += halfCell;
        localPos.y -= halfCell;

        int targetX = Mathf.FloorToInt(localPos.x / cellSize);
        int targetY = Mathf.FloorToInt(-localPos.y / cellSize);

        if (!targetGrid.PlaceItem(draggedUI.Item, targetX, targetY, rotated))
        {
            RefreshVisuals();
        }
    }
}
