using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum QuestionDifficulty
{
    New,
    Trivial,
    Easy,
    Medium,
    Hard,
    Impossible,
}

public enum AdventureDifficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2,
}

public enum AdventureLength
{
    Short = 0,
    Medium = 1,
    Long = 2,
}

public static class CampaignMonsters
{
    public static int MonsterCountByDifficulty(AdventureLength difficulty)
    {
        switch(difficulty)
        {
            case AdventureLength.Short:
                return 2;
            case AdventureLength.Medium:
                return 4;
            case AdventureLength.Long:
                return 6;
            default:
                return 3;
            }
        }

    public static Queue<MonsterDifficulty> GenerateCampaign(AdventureDifficulty difficulty, AdventureLength length)
    {
        int monsterCount = MonsterCountByDifficulty(length);

        switch (difficulty)
        {
        case AdventureDifficulty.Easy:
            return EasyCampaign(monsterCount);
        case AdventureDifficulty.Medium:
            return MediumCampaign(monsterCount);
        case AdventureDifficulty.Hard:
            return HardCampaign(monsterCount);
        default:
            Debug.LogError("Invalid Difficulty Selected");
            return MediumCampaign(monsterCount);
        }
    }

    public static Queue<MonsterDifficulty> EasyCampaign(int length)
    {
        Queue<MonsterDifficulty> Campaign = new();
        for (int i = 0; i <= length; i++)
        {
            if (i <= Mathf.Floor(length * 0.5f))
            {
                Debug.Log($"{i}: Easy");
                Campaign.Enqueue(MonsterDifficulty.Easy);
            }
            else if (i < length)
            {
                Debug.Log($"{i}: Medium");
                Campaign.Enqueue(MonsterDifficulty.Medium);
            }
            else if (i == length)
            {
                Debug.Log($"{i}: Hard");
                Campaign.Enqueue(MonsterDifficulty.Hard);
            }
        }
        return Campaign;
    }

    public static Queue<MonsterDifficulty> MediumCampaign(int length)
    {
        Queue<MonsterDifficulty> Campaign = new();
        for (int i = 0; i <= length; i++)
        {
            if (i <= Mathf.Floor(length * 0.34f))
            {
                Debug.Log($"{i}: Easy");
                Campaign.Enqueue(MonsterDifficulty.Easy);
            }
            else if (i <= Mathf.Floor(length * 0.67f))
            {
                Debug.Log($"{i}: Medium");
                Campaign.Enqueue(MonsterDifficulty.Medium);
            }
            else if (i < length)
            {
                Debug.Log($"{i}: Hard");
                Campaign.Enqueue(MonsterDifficulty.Hard);
            }
            else if (i == length)
            {
                Debug.Log($"{i}: Boss");
                Campaign.Enqueue(MonsterDifficulty.Boss);
            }
        }
        return Campaign;
    }

    public static Queue<MonsterDifficulty> HardCampaign(int length)
    {
        Queue<MonsterDifficulty> Campaign = new();
        for (int i = 0; i <= length; i++)
        {
            if (i <= Mathf.Floor(length * 0.5f))
            {
                Debug.Log($"{i}: Medium");
                Campaign.Enqueue(MonsterDifficulty.Medium);
            }
            else if (i < length)
            {
                Debug.Log($"{i}: Hard");
                Campaign.Enqueue(MonsterDifficulty.Hard);
            }
            else if (i == length)
            {
                Debug.Log($"{i}: Boss");
                Campaign.Enqueue(MonsterDifficulty.Boss);
            }
        }
        return Campaign;
    }
}