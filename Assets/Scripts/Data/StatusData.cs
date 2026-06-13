using System;

[Serializable]
public class StatusData
{
    public string id;
    public string displayName;

    public StatusType type;

    public float duration;
    public float tickInterval;
    public float value;

    public StatusValueType valueType;

    public bool stackable;
    public int maxStack;

    public string description;
}

public enum StatusType
{
    DamageOverTime,
    StatModifier,
    CrowdControl,
    Shield,
    Buff,
    Debuff
}

public enum StatusValueType
{
    None,
    Flat,
    Percent,
    Multiplier
}