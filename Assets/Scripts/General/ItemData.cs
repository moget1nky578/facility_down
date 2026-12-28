using UnityEngine;

public enum ItemCategory
{
    Weapon,
    Magazine,
    Ammo,
    Medical,
    Junk // Лут для мастерской/продажи
}

public enum InjuryType
{
    None,
    Bleeding, // Кровотечение (снимает HP каждую секунду)
    Fracture, // Перелом ноги (замедляет и запрещает спринт)
    Shrapnel  // Осколок/пуля в теле (мешает перевязать рану и бьёт при беге)
}

[CreateAssetMenu(fileName = "NewItemData", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Основное")]
    public string itemId;          // Уникальный ID (например, "mag_9mm_15") - пригодится для сохранений в JSON
    public string itemName;
    public Sprite icon;
    public ItemCategory category;

    [Header("Размер в сетке")]
    [Min(1)] public int width = 1;
    [Min(1)] public int height = 1;

    [Header("Стаки (для патронов и расходников)")]
    public bool isStackable = false;
    [Min(1)] public int maxStackSize = 1;

    [Header("Если это магазин или патроны")]
    public CaliberType caliber;
    public int magazineCapacity = 15;

    [Header("Если это медикамент (Medical)")]
    public InjuryType curesInjury = InjuryType.None; // Какую травму убирает
    public float healAmount = 0f;                    // Сколько HP восстанавливает
}
