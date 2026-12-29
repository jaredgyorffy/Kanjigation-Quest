using System;

[Serializable]
public class QuestionType
{
    public string Title;
    public QuestionCategory Category;
    public ConjugationTypes ConjugationTypes;
    public string Data;
    public bool EnabledByDefault = true;
}

public enum QuestionCategory
{
    None = 0,
    Conjugation = 1,

    Vocab = 300,
    Expression = 301,
    VocabLearning = 302,
    ExpressionLearning = 303,

    Verb = 401,
    Noun = 402,
    Adjective = 403,
    Adverb = 404,

    Grammar = 500,
    Numbers = 501,
    KoSoADo = 502,
    GrammarLearning = 503,

    Reading = 601,

    FinalBoss = 1000,
}

public static class QuestionCategoryExtension
{
    public static bool IsLearning(this QuestionCategory category)
    {
        return category.ToString().EndsWith("Learning");
    }

    public static bool UseKanaKeyboard(this QuestionCategory category)
    {
        switch(category)
        {
        case QuestionCategory.None:
            return false;
        case QuestionCategory.Vocab:
            return false;
        case QuestionCategory.Reading:
            return false;
        case QuestionCategory.VocabLearning:
            return false;
        case QuestionCategory.Expression: 
            return false;
        case QuestionCategory.ExpressionLearning:
            return false;
        case QuestionCategory.GrammarLearning:
            return false;
        default:
            return true;
        }
    }
}