using UnityEngine;

public enum FriendlyFireMode
{
    Off,
    Soft,
    Full
}

public struct DamageInfo
{
    public float BaseDamage;
    public GameObject Attacker;
    public int AttackerTeamId;
    public FriendlyFireMode FFMode;
    public float SoftFFMultiplier;

    public float CalculateFinalDamage(int targetTeamId)
    {
        if (AttackerTeamId != targetTeamId)
            return BaseDamage;

        switch (FFMode)
        {
            case FriendlyFireMode.Off:
                return 0f;
            case FriendlyFireMode.Soft:
                return BaseDamage * SoftFFMultiplier;
            case FriendlyFireMode.Full:
            default:
                return BaseDamage;
        }
    }
}
