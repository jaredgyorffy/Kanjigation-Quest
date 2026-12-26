using System;
using UnityEngine;

[Serializable]
public class Monster
{
    public string Name;
    public string Description;
    //public ConjugationTypes ConjugationTypes;
    public float MaxHP;
    public Color Tint;
    public float Scale = 5;
    public MonsterType MonsterType;
    public MonsterDifficulty MonsterDifficulty;
}

public enum MonsterType
{
    Slime = 0,
    Skeleton = 1,
    Orc = 2,
    Boss_Golem = 3,
    Chochin = 4,
    Kasa = 5,
    Grub = 6,
    Kodama = 7,
    Mushroom = 8,
    Tengu = 9,
    Tanuki = 10,
    Boss_Shadow = 11,
    Shrine = 12,
}

public enum MonsterDifficulty
{
    Easy,
    Medium,
    Hard,
    Boss
}