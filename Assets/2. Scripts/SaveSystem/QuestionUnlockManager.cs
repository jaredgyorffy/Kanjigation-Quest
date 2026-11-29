using System;
using System.Collections.Generic;
using UnityEngine;

public static class QuestionUnlockManager
{
    public static int GetAmountUnlocked(List<IWord> words)
    {
        int amountUnlocked = 0;
        foreach (var word in words)
        {
            QuestionStatistics stats = QuestionStatisticsManager.Get(word.GUID);
            if (stats == null)
            {
                continue;
            }

            if (QuestionStatisticsManager.Get(word.GUID).TotalAttempts > 0)
            {
                amountUnlocked++;
            }
        }
        return amountUnlocked;
    }

    public static List<IWord> GetRelevantWordsFromList(VocabData source, QuestionCategory category)
    {
        List<IWord> words = new List<IWord>();
        switch (category)
        {
        case QuestionCategory.Expression:
            words.AddRange(source.ExpressionList);
            return words;
        case QuestionCategory.Vocab:
            words.AddRange(source.AdjectiveList);
            words.AddRange(source.AdverbList);
            words.AddRange(source.NounList);
            words.AddRange(source.VerbList);
            return words;
        case QuestionCategory.Reading:
            words.AddRange(source.ReadingList);
            return words;
        default:
            return null;
        }
    }
}
