using System;
using UnityEngine;

[Serializable]
public class InventoryItem
{
    public ItemData data;
    public int gridX;
    public int gridY;
    public bool isRotated;

    // Изменяемые характеристики конкретного экземпляра:
    public int stackCount = 1;      // Количество в стаке (для патронов/бинтов)
    public int currentAmmo = 0;     // Текущие патроны (если это магазин)
    public float condition = 100f;  // Состояние 0..100% (задел под Мастерскую)

    // Актуальная ширина и высота с учётом поворота предмета!
    public int CurrentWidth => isRotated ? data.height : data.width;
    public int CurrentHeight => isRotated ? data.width : data.height;

    public InventoryItem(ItemData itemData, int count = 1, int ammo = 0)
    {
        data = itemData;
        stackCount = Mathf.Clamp(count, 1, itemData.maxStackSize);
        currentAmmo = ammo;
    }
}
