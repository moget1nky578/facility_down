using System;
using UnityEngine;

public enum CaliberType
{
    Pistol_9mm,
    Rifle_556,
    Heavy_762,
    Shotgun_12g
}

[Serializable]
public class Magazine
{
    public string magazineName;
    public CaliberType caliber;
    public int maxCapacity;
    public int currentAmmo;

    public Magazine(string name, CaliberType caliber, int capacity, int startAmmo)
    {
        this.magazineName = name;
        this.caliber = caliber;
        this.maxCapacity = capacity;
        this.currentAmmo = Mathf.Clamp(startAmmo, 0, capacity);
    }

    public bool TryConsumeAmmo()
    {
        if (currentAmmo <= 0)
            return false;

        currentAmmo--;
        return true;
    }
}
