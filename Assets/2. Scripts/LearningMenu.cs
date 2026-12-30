using System;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;


public class LearningMenu : MonoBehaviour//, IQuiz
{
    [SerializeField] private UIDocument learningMenu;
    private VisualElement menuRoot;
    private Button submitButton;
    private Button hintButton;
    private VisualElement informationBox;

    private bool isEnabled;


    public WordLists WordLists;
    public Question currentQuestion;

    private VisualElement QuestionTextElement;
    [CreateProperty] public string InformationText => informationText;
    private string informationText;

    [CreateProperty] public string CurrentKanji => currentKanji;
    private string currentKanji;

    [CreateProperty] public string CurrentKana => currentKana;
    private string currentKana;
    [CreateProperty] public string QuestionType => question;
    private string question;

    private string hint = "Test Hint";
    private string information = "Test Info";

    private bool hintVisible = false;

    public Action<bool> HintPressed;
    public Action SubmitButtonPressed;
    public bool Initialized { get; private set; }

    [SerializeField] private InputManager inputManager;

    public void InitializeQuiz(QuizConfiguration config)
    {
        if (Initialized) return;
        WordLists = new WordLists(config.Verbs, config.Adjectives, config.Nouns, config.Expressions, config.Adverbs, config.Grammers, config.KoSOADo, config.Readings);
        menuRoot = learningMenu.rootVisualElement;
        menuRoot.dataSource = this;
        informationBox = menuRoot.MQ<VisualElement>("InformationBox");
        submitButton = menuRoot.MQ<Button>("Submit");
        submitButton.clicked += OnPressSubmit;
        QuestionTextElement = menuRoot.MQ<VisualElement>("QuestionText");
        hintButton = menuRoot.MQ<Button>("Example");
        hintButton.clicked += OnPressHint;
        inputManager.Submit_Performed += OnPressSubmit;
        Initialized = true;
    }
    public void SetTypeText(string type)
    {
        question = type;
        QuestionTextElement.style.visibility = string.IsNullOrEmpty(type)
            ? Visibility.Hidden
            : Visibility.Visible;
    }
    public void SetInformationText(string text)
    {
        informationText = text;
        informationBox.style.visibility = string.IsNullOrEmpty(text)
            ? Visibility.Hidden
            : Visibility.Visible;
    }

    private void OnPressSubmit()
    {
        SubmitButtonPressed.Invoke();
        isEnabled = false;
    }

    private void OnPressSubmit(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        if (isEnabled)
        {
            OnPressSubmit();
        }
    }

    public void PrepareNextLearning(QuestionCategory category)
    {
        currentQuestion = GetQuestion(category);
        isEnabled = true;
    }

    private Question GetQuestion(QuestionCategory category)
    {
        Question newQuestion;
        switch (category)
        {
        case QuestionCategory.VocabLearning:
            newQuestion = QuizUtility.GetVocabQuestion(ref WordLists, QuestionDifficulty.New);
            informationText = QuizUtility.GetAnswer(newQuestion.Answers);
            question = currentQuestion.Category.ToString();
            SetKana(newQuestion.Word.Kana, newQuestion.Word.Kanji);
            return newQuestion;
        case QuestionCategory.ExpressionLearning:
            newQuestion = QuizUtility.GetExpressionQuestion(ref WordLists, QuestionDifficulty.New);
            informationText = QuizUtility.GetAnswer(newQuestion.Answers);
            question = newQuestion.Category.ToString();
            SetKana(newQuestion.Word.Kana, newQuestion.Word.Kanji);
            return newQuestion;
        case QuestionCategory.GrammarLearning:
            newQuestion = QuizUtility.GetRandomGrammer(WordLists, QuestionDifficulty.New);
            informationText = QuizUtility.GetAnswer(newQuestion.Answers);
            question = newQuestion.Category.ToString();
            SetKana(newQuestion.Word.Kana, newQuestion.Word.Kanji);
            hint = newQuestion.Hint;
            return QuizUtility.GetGrammerExample(newQuestion.Word);
        default:
            Debug.LogError($"invalid Question Category {category}");
            return null;
        }
    }

    public void SetKana(string kana, string Kanji)
    {
        if (string.IsNullOrEmpty(Kanji))
        {
            currentKanji = kana;
            currentKana = "";
        }
        else
        {
            currentKanji = Kanji;
            currentKana = kana;
        }
    }
    private void OnPressHint()
    {
        ToggleHint(!hintVisible);
    }
    public void ToggleHint(bool hintVisible)
    {
        if (hintVisible)
        {
            hintVisible = false;
            hintButton.RemoveFromClassList("Pressed");
            SetInformationText(information);
            HintPressed?.Invoke(true);
        }
        else
        {
            hintVisible = true;
            hintButton.AddToClassList("Pressed");
            SetInformationText(hint);
            HintPressed?.Invoke(false);
        }
    }
}
