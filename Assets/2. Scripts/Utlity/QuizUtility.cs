using System;
using System.Collections.Generic;
using Unity.Properties;
using Hieki.Search;
using UnityEngine;
using UnityEngine.UIElements;
using NaughtyAttributes;
using System.Linq;

public static class QuizUtility
{
    public static ConjugationType GetRandomQuestionType(WordType wordtype, ConjugationTypes conjugationTypes)
    {
        if (wordtype == WordType.Verb)
        {
            int index = UnityEngine.Random.Range(0, conjugationTypes.VerbConjugationTypes.Count);
            return conjugationTypes.VerbConjugationTypes[index];
        }
        else if (wordtype == WordType.Adjective)
        {
            int index = UnityEngine.Random.Range(0, conjugationTypes.AdjectiveConjugationTypes.Count);
            return conjugationTypes.AdjectiveConjugationTypes[index];
        }
        else if (wordtype == WordType.Noun)
        {
            int index = UnityEngine.Random.Range(0, conjugationTypes.NounConjugationTypes.Count);
            return conjugationTypes.NounConjugationTypes[index];
        }
        else
        {
            Debug.LogWarning("Unable to select question type because invalid wordtype was supplied");
            return 0;
        }
    }


    public static bool CheckAnswer(string userAnswer, Question question)
    {
        if (question.Category == QuestionCategory.Expression || question.Category == QuestionCategory.Vocab)
        {
            foreach (string answer in question.Answers)
            {
                userAnswer = userAnswer.Trim();
                double score = Fuzzy.Ratio(userAnswer, answer);
                if (score > 0.85)
                {
                    return true;
                }
            }
            return false;
        }

        else
        {
            foreach (string answer in question.Answers)
            {
                if (userAnswer == answer)
                {
                    return true;
                }
                else if (userAnswer == StringUtility.KatakanaToHiragana(answer))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public static string GetAnswer(List<string> correctAnswers, int extraAnswers = 2)
    {
        string answerPhrase = "";
        List<string> answersCopy = new List<string>(correctAnswers);
        answerPhrase += answersCopy[0];
        answersCopy.Remove(answersCopy[0]);

        if (answersCopy.Count < extraAnswers)
        {
            extraAnswers = answersCopy.Count;
        }

        if (answersCopy.Count == 0)
        {
            return answerPhrase;
        }

        answerPhrase += ". Also: ";
        for (int i = 0; i < extraAnswers; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, answersCopy.Count);

            if (extraAnswers == 1 && i < extraAnswers)
            {
                answerPhrase += answersCopy[randomIndex];
                return answerPhrase;
            }

            if (i < extraAnswers - 1)
            {
                answerPhrase += answersCopy[randomIndex] + ", ";
            }
            else
            {
                answerPhrase += "and " + answersCopy[randomIndex];
            }
            answersCopy.Remove(answersCopy[randomIndex]);
        }
        return answerPhrase;
    }

    public static (Question, Texture) GetKoSOADoQuestion(WordLists wordlist)
    {
        KoSoADo data = GetKoSOADo(wordlist);
        Noun word = new();
        Question question = new(data.Question, data.Answer, word, QuestionCategory.KoSoADo, "No Hint Implemented", "");
        return (question, data.Image);
    }

    public static KoSoADo GetKoSOADo(WordLists wordlist)
    {
        return wordlist.KoSoADos[UnityEngine.Random.Range(0, wordlist.KoSoADos.Count)];
    }

    public static Question GetExpressionQuestion(ref WordLists wordlist, QuestionDifficulty difficulty = QuestionDifficulty.Medium)
    {
        IWord word = QuestionSelectionUtility.SelectWordByOptions(
        GetWordListByType(wordlist, WordType.Expression),
        AnswerType.Meaning,
        QuestionSelectionUtility.GetOptionsByDifficulty(difficulty)
        );

        if (word == null || difficulty == QuestionDifficulty.New)
        {
            Debug.LogWarning("No valid Expression Found, defaulting to new word");
            word = QuestionSelectionUtility.SelectWordByOptions(
            GetWordListByType(wordlist, WordType.Expression),
            AnswerType.Meaning,
            QuestionSelectionUtility.GetOptionsByDifficulty(QuestionDifficulty.New)
        );
        }

        string questionType = "Expression Meaning";
        string hint = "No hints currently available for Expressions";
        return new Question(questionType, word.Meaning, word, QuestionCategory.Expression, hint, word.GUID);
    }

    public static Question GetNumbersQuestion(int number)
    {
        string questionType = "";
        string hint = "No hints currently available for Numbers";
        if (RandomUtility.PercentageChanceOfTrue(0.5f))
        {
            questionType = "Write the number";
            Noun word = new();
            word.kanji = NumberTranslator.GetNumberTranslation(number)[0];
            List <string> correctAnswers = new List<string>();
            correctAnswers.Add(number.ToString());
            return new Question(questionType, correctAnswers, word, QuestionCategory.Numbers, hint, word.GUID);
        }
        else
        {
            questionType = "Translate the number";
            Noun word = new();
            word.kanji = number.ToString();
            return new Question(questionType, NumberTranslator.GetNumberTranslation(number), word, QuestionCategory.Numbers, hint, word.GUID);
        }
    }

    public static Question GetVocabQuestion(ref WordLists wordlist, QuestionDifficulty questionDifficulty = QuestionDifficulty.Medium)
    {
        Debug.Log(questionDifficulty);
        string questionType = "Meaning";
        string hint = "No hints are available for meaning questions";

        WordType type = GetRandomWordType(wordlist);
        IWord word = QuestionSelectionUtility.SelectWordByOptions(
        GetWordListByType(wordlist, type),
        AnswerType.Meaning,
        QuestionSelectionUtility.GetOptionsByDifficulty(questionDifficulty)
        );

        if (word == null)
        {
            Debug.LogWarning("No valid Word Found, defaulting to new word");
            word = QuestionSelectionUtility.SelectWordByOptions(
            GetWordListByType(wordlist, WordType.Expression),
            AnswerType.Meaning,
            QuestionSelectionUtility.GetOptionsByDifficulty(QuestionDifficulty.New)
        );
        }

        return new Question(questionType, word.Meaning, word, QuestionCategory.Vocab, hint, word.GUID);
    }

    public static IEnumerable<IWord> GetWordListByType(WordLists wordlist, WordType wordType)
    {
        return wordType switch
        {
            WordType.Noun => wordlist.Nouns,
            WordType.Verb => wordlist.Verbs,
            WordType.Adjective => wordlist.Adjectives,
            WordType.Adverb => wordlist.Adverbs,
            WordType.Expression => wordlist.Expressions,
            WordType.Reading => wordlist.Reading,
            WordType.Grammer => wordlist.Grammers,
            _ => Enumerable.Empty<IWord>()
        };
    }

    public static int GetQuestionDifficulty(QuestionDifficulty difficulty)
    {
        return difficulty switch
        {
            QuestionDifficulty.New => -1,
            QuestionDifficulty.Trivial => 0,
            QuestionDifficulty.Easy => 25,
            QuestionDifficulty.Medium => 50,
            QuestionDifficulty.Hard => 75,
            QuestionDifficulty.Impossible => 100,
            _ => 50
        };
    }

    public static Question GetConjugationQuestion(WordType wordType, ConjugationType form, IWord word)
    {
        string questionType = "";
        List<string> answer = new();
        string hint = Hint.GetHint(word, form);

        if (wordType == WordType.Verb)
        {
            Verb Word = word as Verb;

            switch (form)
            {
            case ConjugationType.PolitePresent:
                answer.Add(Word.PoliteNonpast);
                questionType = "Polite Present Form";
                break;
            case ConjugationType.PolitePresentNegative:
                answer.Add(Word.PoliteNonPastNegative);
                questionType = "Polite Present Negative Form";
                break;
            case ConjugationType.PolitePast:
                answer.Add(Word.PolitePast);
                questionType = "Polite Past Form";
                break;
            case ConjugationType.PolitePastNegative:
                answer.Add(Word.PolitePastNegative);
                questionType = "Polite Past Negative Form";
                break;
            case ConjugationType.StandardPast:
                answer.Add(Word.StandardPast);
                questionType = "Standard Past Form";
                break;
            case ConjugationType.StandardPresent:
                answer.Add(Word.StandardNonpast);
                questionType = "Type the Hiragana";
                break;
            case ConjugationType.StandardPresentNegative:
                answer.Add(Word.StandardNonpastNegative);
                questionType = "Standard Present Negative Form";
                break;
            case ConjugationType.StandardPastNegative:
                answer.Add(Word.StandardPastNegative);
                questionType = "Standard Past Negative Form";
                break;
            case ConjugationType.PoliteVolitional:
                answer.Add(Word.PoliteVolitional);
                questionType = "Polite Volitional Form";
                break;
            case ConjugationType.TeForm:
                answer.Add(Word.TeForm);
                questionType = "Te-form";
                break;
            case ConjugationType.CasualVolitional:
                answer.Add(Word.CasualVolitional);
                questionType = "Casual Volitional Form";
                break;
            default:
                Debug.LogWarning("Error: Question Type not valid");
                break;
            }
        }
        else if (wordType == WordType.Adjective)
        {
            Adjective Word = word as Adjective;
            switch (form)
            {

            case ConjugationType.PolitePresentNegative:
                answer.Add(Word.PoliteNonpastNegative);
                questionType = "Polite Present Negative Form";
                break;
            case ConjugationType.PolitePast:
                answer.Add(Word.PolitePast);
                questionType = "Polite Past Form";
                break;
            case ConjugationType.PolitePastNegative:
                answer.Add(Word.PolitePastNegative);
                questionType = "Polite Past Negative Form";
                break;
            case ConjugationType.StandardPast:
                answer.Add(Word.StandardPast);
                questionType = "Standard Past Form";
                break;
            case ConjugationType.StandardPresentNegative:
                answer.Add(Word.StandardNonpastNegative);
                questionType = "Standard Present Negative Form";
                break;
            case ConjugationType.StandardPastNegative:
                answer.Add(Word.StandardPastNegative);
                questionType = "Standard Past Negative Form";
                break;
            case ConjugationType.StandardPresent:
                answer.Add(Word.StandardNonpast);
                questionType = "Type the Hiragana";
                break;
            default:
                Debug.LogWarning("Error: Question Type not valid");
                break;
            }
        }
        else if (wordType == WordType.Noun)
        {
            Noun Word = word as Noun;
            switch (form)
            {
            case ConjugationType.PolitePresentNegative:
                answer.Add(Word.PoliteNonpastNegative);
                questionType = "Polite Present Negative Form";
                break;
            case ConjugationType.PolitePast:
                answer.Add(Word.PolitePast);
                questionType = "Polite Past Form";
                break;
            case ConjugationType.PolitePastNegative:
                answer.Add(Word.PolitePastNegative);
                questionType = "Polite Past Negative Form";
                break;
            case ConjugationType.StandardPast:
                answer.Add(Word.StandardPast);
                questionType = "Standard Past Form";
                break;
            case ConjugationType.StandardPresentNegative:
                answer.Add(Word.StandardNonpastNegative);
                questionType = "Standard Present Negative Form";
                break;
            case ConjugationType.StandardPastNegative:
                answer.Add(Word.StandardPastNegative);
                questionType = "Standard Past Negative Form";
                break;
            case ConjugationType.StandardPresent:
                answer.Add(Word.StandardNonpast);
                questionType = "Type the Hiragana";
                break;
            default:
                Debug.LogWarning("Error: Question Type not valid");
                break;
            }
        }

        return new Question(questionType, answer, word, QuestionCategory.Conjugation, hint, "");
    }

    public static AnswerType GetAnswerType(QuestionCategory category)
    {
        switch (category)
        {
        case QuestionCategory.None:
            return AnswerType.Meaning;

        case QuestionCategory.Conjugation:
            return AnswerType.Reading;

        case QuestionCategory.Vocab:
            return AnswerType.Meaning;

        case QuestionCategory.Expression:
            return AnswerType.Meaning;

        case QuestionCategory.Verb:
            return AnswerType.Reading;

        case QuestionCategory.Noun:
            return AnswerType.Reading;

        case QuestionCategory.Adjective:
            return AnswerType.Reading;

        case QuestionCategory.Adverb:
            return AnswerType.Reading;

        case QuestionCategory.Grammar:
            return AnswerType.Reading;

        case QuestionCategory.Numbers:
            return AnswerType.Reading;

        case QuestionCategory.KoSoADo:
            return AnswerType.Reading;

        case QuestionCategory.Reading:
            return AnswerType.Meaning;

        case QuestionCategory.FinalBoss:
            return AnswerType.Meaning;

        default:
            return AnswerType.Meaning;
        }
    }

    public static WordType GetRandomWordType(ConjugationTypes words, WordLists lists)
    {
        WordType wordtype;
        bool containsVerb = words.VerbConjugationTypes.Count > 0 && lists.Verbs.Count > 0;
        bool containsAdjective = words.AdjectiveConjugationTypes.Count > 0 && lists.Adjectives.Count > 0;
        bool containsNoun = words.NounConjugationTypes.Count > 0 && lists.Nouns.Count > 0;
        if (containsVerb && containsAdjective == false && containsNoun == false)
        {
            wordtype = WordType.Verb;
        }
        else if (containsVerb == false && containsAdjective && containsNoun == false)
        {
            wordtype = WordType.Adjective;
        }
        else if (containsVerb == false && containsAdjective == false && containsNoun)
        {
            wordtype = WordType.Noun;
        }
        else if (containsVerb && containsAdjective && containsNoun == false)
        {
            wordtype = RandomUtility.PercentageChanceOfTrue(0.5f) ? WordType.Verb : WordType.Adjective;
        }
        else if (containsVerb == false && containsAdjective && containsNoun)
        {
            wordtype = RandomUtility.PercentageChanceOfTrue(0.5f) ? WordType.Noun : WordType.Adjective;
        }
        else if (containsVerb && containsAdjective == false && containsNoun)
        {
            wordtype = RandomUtility.PercentageChanceOfTrue(0.5f) ? WordType.Noun : WordType.Verb;
        }
        else
        {
            int random = UnityEngine.Random.Range(0, 3);
            if (random == 0)
            {
                wordtype = WordType.Noun;
            }
            else if (random == 1)
            {
                wordtype = WordType.Verb;
            }
            else
            {
                wordtype = WordType.Adjective;
            }
        }

        return wordtype;
    }

    public static WordType GetRandomWordType(WordLists words)
    {
        List<WordType> wordTypes = new();

        if (words.Adjectives.Count > 0)
        {
            for (int i = 0; i < words.Adjectives.Count; i++)
            {
                wordTypes.Add(WordType.Adjective);
            }
        }

        if (words.Nouns.Count > 0)
        {
            for (int i = 0; i < words.Nouns.Count; i++)
            {
                wordTypes.Add(WordType.Noun);
            }
        }

        if (words.Verbs.Count > 0)
        {
            for (int i = 0; i < words.Verbs.Count; i++)
            {
                wordTypes.Add(WordType.Verb);
            }
        }

        if (words.Adverbs.Count > 0)
        {
            for (int i = 0; i < words.Adverbs.Count; i++)
            {
                wordTypes.Add(WordType.Adverb);
            }
        }

        return wordTypes[UnityEngine.Random.Range(0, wordTypes.Count)];
    }

    public static Question GetRandomGrammerExample(WordLists words, QuestionDifficulty difficulty = QuestionDifficulty.Medium)
    {
        IWord word = QuestionSelectionUtility.SelectWordByOptions(
        GetWordListByType(words, WordType.Grammer),
        AnswerType.Reading,
        QuestionSelectionUtility.GetOptionsByDifficulty(difficulty)
        );

        if (word == null)
        {
            Debug.LogWarning("No valid Expression Found, defaulting to new word");
            word = QuestionSelectionUtility.SelectWordByOptions(
            GetWordListByType(words, WordType.Grammer),
            AnswerType.Reading,
            QuestionSelectionUtility.GetOptionsByDifficulty(QuestionDifficulty.New)
            );
        }


        return GetGrammerExample(word);
    }

    public static Question GetGrammerExample(IWord word)
    {
        Grammer grammer = word as Grammer;
        GrammerExample example = grammer.Examples[UnityEngine.Random.Range(0, grammer.Examples.Count)];
        List<string> answers = new List<string>();
        answers.Add(example.Answer);
        Grammer fakeWord = new Grammer(example.Question, "", example.Answer, grammer.GUID);
        return new Question(example.Hint, answers, fakeWord, QuestionCategory.Grammar, example.Translation, fakeWord.GUID);
    }

    public static Question GetRandomGrammer(WordLists words, QuestionDifficulty difficulty = QuestionDifficulty.Medium)
    {
        IWord word = QuestionSelectionUtility.SelectWordByOptions(
        GetWordListByType(words, WordType.Grammer),
        AnswerType.Reading,
        QuestionSelectionUtility.GetOptionsByDifficulty(difficulty)
        );

        if (word == null)
        {
            Debug.LogWarning("No valid Expression Found, defaulting to new word");
            word = QuestionSelectionUtility.SelectWordByOptions(
            GetWordListByType(words, WordType.Grammer),
            AnswerType.Reading,
            QuestionSelectionUtility.GetOptionsByDifficulty(QuestionDifficulty.New)
            );
        }

        Grammer grammer = word as Grammer;

        return new Question("Grammar Point", grammer.Meaning, grammer, QuestionCategory.Grammar, grammer.Examples[0].Question, grammer.GUID);
    }

    public static IWord GetRandomWordByType(ref WordLists words, WordType wordtype)
    {
        IWord word = null;
        int index = 0;
        if (wordtype == WordType.Verb && words.Verbs.Count > 0)
        {
            index = UnityEngine.Random.Range(0, words.Verbs.Count);

            word = words.Verbs[index];
        }
        else if (wordtype == WordType.Adjective && words.Adjectives.Count > 0)
        {
            index = UnityEngine.Random.Range(0, words.Adjectives.Count);

            word = words.Adjectives[index];
        }
        else if (wordtype == WordType.Noun && words.Nouns.Count > 0)
        {
            index = UnityEngine.Random.Range(0, words.Nouns.Count);

            word = words.Nouns[index];
        }
        else if (wordtype == WordType.Expression && words.Expressions.Count > 0)
        {
            index = UnityEngine.Random.Range(0, words.Expressions.Count);

            word = words.Expressions[index];
        }
        else if (wordtype == WordType.Adverb && words.Adverbs.Count > 0)
        {
            index = UnityEngine.Random.Range(0, words.Adverbs.Count);

            word = words.Adverbs[index];
        }
        return word;
    }

    public static Question GetRandomReading(WordLists wordLists, QuestionDifficulty difficulty = QuestionDifficulty.Medium)
    {
        IWord word = QuestionSelectionUtility.SelectWordByOptions(
        GetWordListByType(wordLists, WordType.Reading),
        AnswerType.Meaning,
        QuestionSelectionUtility.GetOptionsByDifficulty(difficulty)
        );

        if (word == null)
        {
            word = QuestionSelectionUtility.SelectWordByOptions(
            GetWordListByType(wordLists, WordType.Reading),
            AnswerType.Meaning,
            QuestionSelectionUtility.GetOptionsByDifficulty(QuestionDifficulty.New)
            );
        }

        int index = UnityEngine.Random.Range(0, wordLists.Reading.Count);
        ReadingQuestion reading = wordLists.Reading[index];
        return new Question("Choose the best translation.", reading.Meaning, reading, QuestionCategory.Reading, "", reading.GUID, reading.Answers);
    }
}
