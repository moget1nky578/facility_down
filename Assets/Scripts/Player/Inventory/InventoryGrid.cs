using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryGrid : MonoBehaviour
{
    [Header("Размер сетки рюкзака")]
    [SerializeField] private int gridWidth = 6;
    [SerializeField] private int gridHeight = 8;

    private InventoryItem[,] slots;
    private List<InventoryItem> allItems = new List<InventoryItem>();

    public Action OnGridChanged;

    public int Width => gridWidth;
    public int Height => gridHeight;
    public IReadOnlyList<InventoryItem> AllItems => allItems;

    private void Awake()
    {
        slots = new InventoryItem[gridWidth, gridHeight];
    }

    // Проверка, поместится ли предмет в координаты (startX, startY) с учётом поворота
    public bool CanPlaceItem(InventoryItem item, int startX, int startY, bool rotated)
    {
        int w = rotated ? item.data.height : item.data.width;
        int h = rotated ? item.data.width : item.data.height;

        // 1. Проверка выхода за границы сетки
        if (startX < 0 || startY < 0 || startX + w > gridWidth || startY + h > gridHeight)
            return false;

        // 2. Проверка, свободны ли все нужные клетки (игнорируем сам перетаскиваемый предмет)
        for (int x = startX; x < startX + w; x++)
        {
            for (int y = startY; y < startY + h; y++)
            {
                if (slots[x, y] != null && slots[x, y] != item)
                    return false;
            }
        }

        return true;
    }

    // Разместить предмет в конкретной клетке
    public bool PlaceItem(InventoryItem item, int startX, int startY, bool rotated)
    {
        if (!CanPlaceItem(item, startX, startY, rotated))
            return false;

        // Если предмет уже лежал в сетке в другом месте — сначала освобождаем старые клетки
        RemoveItemFromSlots(item);

        item.gridX = startX;
        item.gridY = startY;
        item.isRotated = rotated;

        int w = item.CurrentWidth;
        int h = item.CurrentHeight;

        for (int x = startX; x < startX + w; x++)
        {
            for (int y = startY; y < startY + h; y++)
            {
                slots[x, y] = item;
            }
        }

        if (!allItems.Contains(item))
            allItems.Add(item);

        OnGridChanged?.Invoke();
        return true;
    }

    // Автоматически найти первое свободное место в рюкзаке (проверяет и обычный вид, и повёрнутый)
    public bool TryAutoAddItem(InventoryItem item)
    {
        // Если предмет стакается — сначала пробуем досыпать в существующие неполные стаки
        if (item.data.isStackable)
        {
            foreach (InventoryItem existing in allItems)
            {
                if (existing.data == item.data && existing.stackCount < existing.data.maxStackSize)
                {
                    int space = existing.data.maxStackSize - existing.stackCount;
                    int toAdd = Mathf.Min(space, item.stackCount);
                    existing.stackCount += toAdd;
                    item.stackCount -= toAdd;

                    if (item.stackCount <= 0)
                    {
                        OnGridChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        // Ищем свободные клетки сверху вниз, слева направо
        for (int y = 0; y < gridHeight; y++)
        {
            for (int x = 0; x < gridWidth; x++)
            {
                if (PlaceItem(item, x, y, false)) return true;
                if (item.data.width != item.data.height && PlaceItem(item, x, y, true)) return true;
            }
        }

        return false; // Рюкзак полон
    }

    // Полностью удалить предмет из рюкзака
    public void RemoveItem(InventoryItem item)
    {
        RemoveItemFromSlots(item);
        allItems.Remove(item);
        OnGridChanged?.Invoke();
    }

    private void RemoveItemFromSlots(InventoryItem item)
    {
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (slots[x, y] == item)
                    slots[x, y] = null;
            }
        }
    }

    // Поиск самого полного магазина нужного калибра (замена метода из плоского инвентаря)
    public InventoryItem GetBestMagazine(CaliberType requiredCaliber)
    {
        InventoryItem bestMag = null;

        foreach (InventoryItem item in allItems)
        {
            if (item.data.category != ItemCategory.Magazine || item.data.caliber != requiredCaliber || item.currentAmmo <= 0)
                continue;

            if (bestMag == null || item.currentAmmo > bestMag.currentAmmo)
                bestMag = item;
        }

        return bestMag;
    }
}
