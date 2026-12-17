using UnityEngine;

public enum FireMode
{
    SemiAuto, // Одиночный (пистолеты)
    Burst,    // Очередь с отсечкой (по 2-3 патрона)
    FullAuto  // Автоматический (автоматы, пулемёты)
}

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Основное")]
    public string weaponName = "Assault Rifle";
    public FireMode[] availableFireModes = { FireMode.FullAuto, FireMode.SemiAuto };
    public int burstCount = 3;
    public CaliberType compatibleCaliber = CaliberType.Rifle_556;

    [Header("Боевые характеристики")]
    public float baseDamage = 25f;
    public float fireRate = 0.15f;
    public float spreadAngle = 4f;
    public float range = 20f;
    public int projectilesPerShot = 1;

    [Header("Эргономика и стартовый магазин")]
    [Range(0.5f, 1.2f)]
    public float moveSpeedMultiplier = 1f;
    public int defaultMagCapacity = 30;
}
