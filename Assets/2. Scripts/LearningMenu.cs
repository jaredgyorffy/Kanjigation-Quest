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

    public void OnPressSubmit()
    {
        SubmitButtonPressed.Invoke();
    }

    public void PrepareNextLearning()
    {
        currentQuestion = GetQuestion(QuestionCategory.Vocab);
        informationText = QuizUtility.GetAnswer(currentQuestion.Answers);
        question = currentQuestion.Category.ToString();
        SetKana(currentQuestion.Word.Kana, currentQuestion.Word.Kanji);
    }

    private Question GetQuestion(QuestionCategory category)
    {
        switch (category)
        {
        case QuestionCategory.Vocab:
            return QuizUtility.GetVocabQuestion(ref WordLists, QuestionDifficulty.New);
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
            hintButton.Focus();
            SetInformationText(hint);
            HintPressed?.Invoke(false);
        }
    }
}
