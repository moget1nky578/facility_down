using System;
using System.Collections.Generic;
using UnityEngine;

// Структура для хранения россыпных патронов (пригодится в мастерской для дозарядки магазинов)
[Serializable]
public class AmmoStack
{
    public CaliberType caliber;
    public int amount;

    public AmmoStack(CaliberType caliber, int amount)
    {
        this.caliber = caliber;
        this.amount = amount;
    }
}

public class PlayerInventory : MonoBehaviour
{
    [Header("Содержимое рюкзака (видно в Inspector для тестов)")]
    [SerializeField] private List<Magazine> magazines = new List<Magazine>();
    [SerializeField] private List<AmmoStack> looseAmmo = new List<AmmoStack>();

    // Событие на будущее (когда сделаю UI инвентаря в Пункте 8)
    public Action OnInventoryChanged;

    public IReadOnlyList<Magazine> Magazines => magazines;
    public IReadOnlyList<AmmoStack> LooseAmmo => looseAmmo;

    private void Start()
    {
        // Стартовый набор для теста, если инвентарь в Inspector оставил пустым
        if (magazines.Count == 0 && looseAmmo.Count == 0)
        {
            AddMagazine(new Magazine("Pistol Mag 9mm", CaliberType.Pistol_9mm, 15, 15));
            AddMagazine(new Magazine("Pistol Mag 9mm (Half)", CaliberType.Pistol_9mm, 15, 7));
            AddAmmo(CaliberType.Pistol_9mm, 60);
        }
    }

    // Добавить магазин в инвентарь
    public void AddMagazine(Magazine mag)
    {
        if (mag == null) return;
        magazines.Add(mag);
        OnInventoryChanged?.Invoke();
    }

    // Забрать конкретный магазин из инвентаря (при вставке в оружие)
    public bool RemoveMagazine(Magazine mag)
    {
        bool removed = magazines.Remove(mag);
        if (removed) OnInventoryChanged?.Invoke();
        return removed;
    }

    // Поиск самого полного подходящего магазина под калибр оружия
    public Magazine GetBestMagazine(CaliberType requiredCaliber)
    {
        Magazine bestMag = null;

        foreach (Magazine mag in magazines)
        {
            // Пропускаем чужой калибр и полностью пустые магазины
            if (mag.caliber != requiredCaliber || mag.currentAmmo <= 0)
                continue;

            if (bestMag == null || mag.currentAmmo > bestMag.currentAmmo)
            {
                bestMag = mag;
            }
        }

        return bestMag;
    }

    // --- Методы для россыпных патронов (задел под Мастерскую из Пункта 7) ---

    public void AddAmmo(CaliberType caliber, int count)
    {
        if (count <= 0) return;

        AmmoStack existing = looseAmmo.Find(a => a.caliber == caliber);
        if (existing != null)
            existing.amount += count;
        else
            looseAmmo.Add(new AmmoStack(caliber, count));

        OnInventoryChanged?.Invoke();
    }

    public int ConsumeAmmo(CaliberType caliber, int requestedCount)
    {
        AmmoStack existing = looseAmmo.Find(a => a.caliber == caliber);
        if (existing == null || existing.amount <= 0) return 0;

        int taken = Mathf.Min(existing.amount, requestedCount);
        existing.amount -= taken;

        if (existing.amount <= 0)
            looseAmmo.Remove(existing);

        OnInventoryChanged?.Invoke();
        return taken;
    }
}
