using System;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UIElements;

public class QuizMenu : MonoBehaviour
{
    [SerializeField] private UIDocument quizMenu;
    private VisualElement quizMenuRoot;
    private Button submitButton;
    private Button hintButton;
    private TextField textField;
    private KanaRomajiTranslator textConverter;
    private VisualElement informationBox;

    private VisualElement QuestionTextElement;
    private VisualElement QuestionImageElement;
    private Button[] MultipleChoiceButton;
    private Label[] MultipleChoiceLabels;
    private VisualElement MultipleChoice;
    private VisualElement TextAnswer;
    private string[] MultipleChoiceAnswers;
    [CreateProperty] public string InformationText => informationText;
    private string informationText;

    [CreateProperty] public string CurrentKanji => currentKanji;
    private string currentKanji;

    [CreateProperty] public string CurrentKana => currentKana;
    private string currentKana;

    private Texture questionImage;
    [CreateProperty] public string QuestionType => question;
    private string question;

    private bool hintVisible = false;

    private bool useEnglishCharacters = false;

    public Action<bool> HintPressed;
    public Action<string> SubmitButtonPressed;
    public bool Initialized { get; private set; }
    private PlayerInventory playerInventory;
    private IAudioManagerService audioService;

    private void Start()
    {
        TryInitialize();
    }

    public void TryInitialize()
    {
        if (Initialized) return;
        playerInventory = ServiceLocator.Instance.Get<PlayerInventory>();
        quizMenuRoot = quizMenu.rootVisualElement;
        quizMenuRoot.dataSource = this;
        textField = quizMenuRoot.MQ<TextField>("TextField");
        submitButton = quizMenuRoot.MQ<Button>("Submit");
        submitButton.clicked += OnPressSubmit;
        QuestionTextElement = quizMenuRoot.MQ<VisualElement>("QuestionText");
        QuestionImageElement = quizMenuRoot.MQ<VisualElement>("QuestionImage");
        hintButton = quizMenuRoot.MQ<Button>("Hint");
        hintButton.clicked += OnPressHint;

        textConverter = quizMenu.GetComponent<KanaRomajiTranslator>();
        textConverter.InputChanged += OnInputChanged;
        informationBox = quizMenuRoot.MQ<VisualElement>("InformationBox");
        textField.RegisterCallback<NavigationSubmitEvent>(OnPressEnterToSubmit, TrickleDown.TrickleDown);

        MultipleChoice = quizMenuRoot.MQ<VisualElement>("MultipleChoice");
        MultipleChoiceButton = new Button[4];
        MultipleChoiceButton[0] = MultipleChoice.MQ<Button>("Option1");
        MultipleChoiceButton[1] = MultipleChoice.MQ<Button>("Option2");
        MultipleChoiceButton[2] = MultipleChoice.MQ<Button>("Option3");
        MultipleChoiceButton[3] = MultipleChoice.MQ<Button>("Option4");

        MultipleChoiceButton[0].clicked += Choice1;
        MultipleChoiceButton[1].clicked += Choice2;
        MultipleChoiceButton[2].clicked += Choice3;
        MultipleChoiceButton[3].clicked += Choice4;
        MultipleChoiceAnswers = new string[4];
        MultipleChoiceLabels = new Label[4];
        MultipleChoiceLabels[0] = MultipleChoiceButton[0].MQ<Label>();
        MultipleChoiceLabels[1] = MultipleChoiceButton[1].MQ<Label>();
        MultipleChoiceLabels[2] = MultipleChoiceButton[2].MQ<Label>();
        MultipleChoiceLabels[3] = MultipleChoiceButton[3].MQ<Label>();

        TextAnswer = quizMenuRoot.MQ<VisualElement>("TextAnswer");

        SetInformationText("");
        audioService = ServiceLocator.Instance.Get<IAudioManagerService>();


        Initialized = true;
    }

    public void SetUseEnglishCharacters(bool value)
    {
        useEnglishCharacters = value;
    }

    public void SetMenuType(MenuType type)
    {
        switch (type)
        {
        case MenuType.TextAnswer:
            MultipleChoice.RemoveFromClassList("Visible");
            MultipleChoice.AddToClassList("Disabled");
            TextAnswer.RemoveFromClassList("Disabled");
            TextAnswer.AddToClassList("Visible");
            submitButton.AddToClassList("Visible");
            submitButton.RemoveFromClassList("Disabled");
            break;
        case MenuType.MultipleChoice:
            TextAnswer.RemoveFromClassList("Visible");
            TextAnswer.AddToClassList("Disabled");
            MultipleChoice.RemoveFromClassList("Disabled");
            MultipleChoice.AddToClassList("Visible");
            submitButton.RemoveFromClassList("Visible");
            submitButton.AddToClassList("Disabled");
            break;
        default:
            break;
        }
    }

    public void SetMultipleChoiceQuestions(List<string> IncorrectAnswers, string correctAnswer)
    {
        string[] answers = new string[4];
        List<string> arrayCopy = new List<string>(IncorrectAnswers);
        for (int i = 0; i < 3; i++)
        {
            int random = UnityEngine.Random.Range(0, arrayCopy.Count - 1);
            Debug.Log(random);
            string answer = arrayCopy[random];
            arrayCopy.RemoveAt(random);
            answers[i] = answer;
        }

        answers[3] = correctAnswer;
        answers.Shuffle();
        MultipleChoiceAnswers = answers;
        for (int i = 0; i < MultipleChoiceLabels.Length; i++)
        {
            MultipleChoiceLabels[i].text = answers[i];
        }
    }

    private void Choice1()
    {
        OnSelectedChoice(0);
    }
    private void Choice2()
    {
        OnSelectedChoice(1);
    }
    private void Choice3()
    {
        OnSelectedChoice(2);
    }
    private void Choice4()
    {
        OnSelectedChoice(3);
    }

    public void OnSelectedChoice(int choice)
    {
        SubmitButtonPressed?.Invoke(MultipleChoiceAnswers[choice]);
    }

    public void Unsubscribe()
    {
        if (Initialized)
        {
            submitButton.clicked -= OnPressSubmit;
            hintButton.clicked -= OnPressHint;
            textConverter.InputChanged -= OnInputChanged;
            textField.UnregisterCallback<NavigationSubmitEvent>(OnPressEnterToSubmit, TrickleDown.TrickleDown);
            Initialized = false;
        }
    }

    private void OnPressEnterToSubmit(NavigationSubmitEvent evt)
    {
        evt.StopImmediatePropagation();
        OnPressSubmit();
    }

    private void Update()
    {
        if (Initialized == false)
        {
            return;
        }

        var keyboard = textField.touchScreenKeyboard;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.status == TouchScreenKeyboard.Status.Done)
        {
            OnPressSubmit();
        }
    }

    public void SetInformationText(string text)
    {
        informationText = text;
        informationBox.style.visibility = string.IsNullOrEmpty(text)
            ? Visibility.Hidden
            : Visibility.Visible;
    }

    private void OnInputChanged()
    {
        textField.style.color = Color.black;
    }

    private void OnPressSubmit()
    {
        if (hintVisible)
        {
            ToggleHint();
        }
        audioService.Play("HeavyButton");

        SetHintButtonVisibility();

        if (textField.value == "")
        {
            SetInformationText("Please submit an Answer");
            textField.style.color = Color.maroon;
            textField.Focus();
            return;
        }
        else if (useEnglishCharacters)
        {
            if (textField.value.ContainsEnglishCharacters() == false)
            {
                SetInformationText("please answer in english");
                textField.style.color = Color.maroon;
                textField.Focus();
                return;
            }
        }
        else
        {
            if (textField.value.ContainsEnglishCharacters() == true)
            {
                SetInformationText("please answer in japanese");
                textField.style.color = Color.maroon;
                textField.Focus();
                return;
            }
        }

        SubmitButtonPressed?.Invoke(textField.value);
        textField.value = "";
    }

    public void SetKanaKeyboard(bool useKanaKeyboard)
    {
        textConverter.SetEnabled(useKanaKeyboard);
    }

    public void SetKana(string kana, string Kanji)
    {
        SetKanaVisibility(true);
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

    private void SetKanaVisibility(bool visible)
    {
        if (visible)
        {
            QuestionTextElement.style.display = DisplayStyle.Flex;
            SetImageVisibility(false);
        }
        else
        {
            QuestionTextElement.style.display = DisplayStyle.None;
        }
    }

    public void SetQuestionImage(Texture image)
    {
        SetImageVisibility(true);
        questionImage = image;
        Background background = new();
        background.texture = (Texture2D)questionImage;
        QuestionImageElement.style.backgroundImage = background;
    }

    private void SetImageVisibility(bool visible)
    {
        if (visible)
        {
            SetKanaVisibility(false);
            QuestionImageElement.style.display = DisplayStyle.Flex;
        }
        else
        {
            QuestionImageElement.style.display = DisplayStyle.None;
        }
    }

    public void SetTextQuestion(string question)
    {
        textField.value = "";
        textField.Focus();
        this.question = question;
    }

    private void OnPressHint()
    {
        audioService.Play("HeavyButton");
        ToggleHint();
    }

    public void ToggleHint()
    {
        if (hintVisible)
        {
            hintVisible = false;
            hintButton.RemoveFromClassList("Pressed");
            SetInformationText("");
            HintPressed?.Invoke(true);
        }
        else if (playerInventory.TryUseHint())
        {
            hintVisible = true;
            hintButton.AddToClassList("Pressed");
            hintButton.Focus();
            SetInformationText(question);
            HintPressed?.Invoke(false);
        }
        SetHintButtonVisibility();
    }

    private void SetHintButtonVisibility()
    {
        if (playerInventory.Hints > 0)
        {
            hintButton.RemoveFromClassList("Hidden");
            hintButton.AddToClassList("Visible");
        }
        else
        {
            hintButton.RemoveFromClassList("Visible");
            hintButton.AddToClassList("Hidden");
        }
    }

    private void OnDestroy()
    {
        if (Initialized)
        {
            Unsubscribe();
        }
    }
}

public enum MenuType
{
    TextAnswer = 0,
    MultipleChoice = 1,
}