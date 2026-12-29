using System;
using System.Collections.Generic;
using UnityEngine;

public static class QuestionUnlockManager
{
    public static int GetAmountUnlocked(List<IWord> words, AnswerType type = AnswerType.Meaning)
    {
        int amountUnlocked = 0;
        foreach (var word in words)
        {
            QuestionStatistics stats = QuestionStatisticsManager.Get(word.GUID);
            if (stats == null)
            {
                continue;
            }

            if (QuestionStatisticsManager.Get(word.GUID).IsUnlocked(type))
            {
                amountUnlocked++;
            }
        }
        return amountUnlocked;
    }

    public static int GetAmountlocked(List<IWord> words, AnswerType type = AnswerType.Meaning)
    {
        int amountLocked = 0;
        foreach (var word in words)
        {
            QuestionStatistics stats = QuestionStatisticsManager.Get(word.GUID);
            if (stats == null)
            {
                continue;
            }

            if (!QuestionStatisticsManager.Get(word.GUID).IsUnlocked(type))
            {
                amountLocked++;
            }
        }
        return amountLocked;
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
        case QuestionCategory.Grammar:
            words.AddRange(source.GrammerList);
            return words;
        default:
            return null;
        }
    }

    public static List<IWord> GetRelevantWordsFromConfig(QuizConfiguration source, QuestionCategory category)
    {
        List<IWord> words = new List<IWord>();
        switch (category)
        {
        case QuestionCategory.Expression:
            words.AddRange(source.Expressions);
            return words;
        case QuestionCategory.Vocab:
            words.AddRange(source.Adjectives);
            words.AddRange(source.Adverbs);
            words.AddRange(source.Nouns);
            words.AddRange(source.Verbs);
            return words;
        case QuestionCategory.Reading:
            words.AddRange(source.Readings);
            return words;
        case QuestionCategory.Grammar:
            words.AddRange(source.Grammers);
            return words;
        default:
            return null;
        }
    }
}
