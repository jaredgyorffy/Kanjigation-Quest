using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private AdventureMode adventure;
    [SerializeField] private VisualTreeAsset togglePrefab;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private GlobalVariables globalVariables;

    private UIDocument uiDocument;
    private VisualElement root;
    private Button adventureButton;
    private IntegerField AdventureLength;
    private IntegerField StartingHealth;
    private Label warningText;

    private List<List<Toggle>> contentToggles = new();
    private List<Toggle> optionsToggles = new();

    IAudioManagerService audioService;

    void Start()
    {
        GetReferences();
        InitializeOptions();
    }

    private void GetReferences()
    {
        uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;
        root.dataSource = this;
        AdventureLength = root.MQ<IntegerField>("AdventureLength");
        StartingHealth = root.MQ<IntegerField>("StartingHealth");
        warningText = root.MQ<Label>("Warning");
        adventureButton = root.MQ<Button>("Adventure");
        adventureButton.clicked += Adventure;
        warningText.visible = false;
        audioService = ServiceLocator.Instance.Get<IAudioManagerService>();
    }

    private void Adventure()
    {
        QuizConfiguration config = InitializeQuiz();
        SetPlayerPrefs();
        int adventureLength = PlayerPrefs.GetInt("AdventureLength", 4);
        config.AdventureLength = adventureLength;
        int startingHealth = PlayerPrefs.GetInt("StartingHealth", 6);
        if (startingHealth <= 0 || adventureLength <= 0)
        {
            warningText.visible = true;
            warningText.style.display = DisplayStyle.Flex;
            warningText.text = "Invalid Adventure Configuration, both health and length must be > 0";
            return;
        }
        if (config.questionTypes.Count <= 0)
        {
            warningText.visible = true;
            warningText.style.display = DisplayStyle.Flex;
            warningText.text = "Not enough question types selected to start an adventure";
            return;
        }
        else
        {
            warningText.visible = false;
            warningText.style.display = DisplayStyle.None;
        }

        adventure.InitializeAdventure(startingHealth, config, Restart);
        audioService.Play("Adventure");
        SetVisible(false);
    }
    private void SetVisible(bool visible)
    {
        if (visible)
        {
            root.AddToClassList("Visible");
            root.RemoveFromClassList("Hidden");
            root.SetEnabled(true);
            root.pickingMode = PickingMode.Position;
            root.style.display = DisplayStyle.Flex;
            root.visible = true;
        }
        else
        {
            root.SetEnabled(false);
            root.RemoveFromClassList("Visible");
            root.AddToClassList("Hidden");
            root.pickingMode = PickingMode.Ignore;
            Invoke("DisableMenu", 0.5f);
        }
    }

    private void DisableMenu()
    {
        root.style.display = DisplayStyle.None;
    }

    private void InitializeOptions()
    {
        QuizConfiguration config = new QuizConfiguration();

        InitializeToggles();

        int adventureLength = PlayerPrefs.GetInt("AdventureLength", 4);
        AdventureLength.value = adventureLength;
        config.AdventureLength = adventureLength;
        int startingHealth = PlayerPrefs.GetInt("StartingHealth", 6);
        StartingHealth.value = startingHealth;


        VisualElement option = root.MQ<VisualElement>("Options");

        CreateOption("PracticeMode", "Practice Mode", option);

        CreateOption("PlacementTest", "Placement Mode", option);

        CreateOption("AutoKeyboard", "Use Kana Keyboard", option);

        CreateOption("DebugEnemyHealth", "Debug Enemy Health", option);

        CreateOption("EndlessMode", "Endless Mode", option);
    }

    private void InitializeToggles()
    {
        VisualElement content = root.MQ<VisualElement>("Content");
        for (int i = 0; i < globalVariables.WordLists.Count; i++)
        {
            string SavedSourceEnabled = PlayerPrefs.GetString($"Source.{globalVariables.WordLists[i].SourceName}", "false");

            List<string> items = SavedSourceEnabled
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

            //Debug.Log($"Source.{globalVariables.WordLists[i].SourceName}: {SavedSourceEnabled}");

            bool sourceEnabled = items[0] == "true";

            List<Toggle> subjectToggles = new List<Toggle>();
            contentToggles.Add(subjectToggles);

            AnimatedFoldout section = new AnimatedFoldout();
            subjectToggles.Add(section.Toggle);
            section.AddToClassList("Foldout");
            section.value = sourceEnabled;

            content.Add(section);
            section.name = globalVariables.WordLists[i].SourceName;
            section.text = globalVariables.WordLists[i].SourceName;
            section.Toggle.AddToClassList("FoldoutToggle");

            for (int j = 0; j < globalVariables.WordLists[i].QuestionTypes.Count; j++)
            {
                var subject = togglePrefab.Instantiate();
                string title = globalVariables.WordLists[i].QuestionTypes[j].Title;
                List<IWord> questions = QuestionUnlockManager.GetRelevantWordsFromList(globalVariables.WordLists[i].VocabData, globalVariables.WordLists[i].QuestionTypes[j].Category);

                if (questions != null && questions.Count > 0)
                {
                    int questionCount = questions.Count;
                    int amountUnlocked = QuestionUnlockManager.GetAmountUnlocked(questions, QuizUtility.GetAnswerType(globalVariables.WordLists[i].QuestionTypes[j].Category));
                    string completion = $" ({amountUnlocked} / {questionCount})";
                    title += completion;
                }
                Label label = subject.MQ<Label>();
                label.text = title;
                label.name = globalVariables.WordLists[i] + globalVariables.WordLists[i].QuestionTypes[j].Title;
                var toggle = subject.MQ<Toggle>();
                toggle.RegisterValueChangedCallback(ToggleSound);

                if (j + 1 >= items.Count)
                {
                    toggle.value = false;
                }
                else
                {
                    toggle.value = items[j+1] == "true";
                }

                subjectToggles.Add(toggle);
                section.contentContainer.Add(subject);
            }
        }
    }

    private void ToggleSound(ChangeEvent<bool> evt)
    {
        if (evt.newValue == true)
        {
            audioService.Play("ToggleOn");
        }
        else
        {
            audioService.Play("ToggleOff");
        }
    }

    private void UpdateStats()
    {
        QuestionStatisticsManager.Load();
        for (int i = 0; i < globalVariables.WordLists.Count; i++)
        {
            for (int j = 0; j < globalVariables.WordLists[i].QuestionTypes.Count; j++)
            {
                string title = globalVariables.WordLists[i].QuestionTypes[j].Title;
                List<IWord> questions = QuestionUnlockManager.GetRelevantWordsFromList(globalVariables.WordLists[i].VocabData, globalVariables.WordLists[i].QuestionTypes[j].Category);

                if (questions != null && questions.Count > 0)
                {
                    int questionCount = questions.Count;
                    int amountUnlocked = QuestionUnlockManager.GetAmountUnlocked(questions, QuizUtility.GetAnswerType(globalVariables.WordLists[i].QuestionTypes[j].Category));
                    string completion = $" ({amountUnlocked} / {questionCount})";
                    title += completion;
                }
                VisualElement content = root.MQ<VisualElement>("Content");
                Label label = content.MQ<Label>(globalVariables.WordLists[i] + globalVariables.WordLists[i].QuestionTypes[j].Title);
                if (label.text != title)
                {
                    title += " (Updated!)";
                }
                label.text = title;
            }
        }
    }

    private void CreateOption(string playerPrefsID, string optionName, VisualElement optionsRoot)
    {
        var togglePrefab = this.togglePrefab.Instantiate();
        togglePrefab.MQ<Label>().text = optionName;
        Toggle toggle = togglePrefab.MQ<Toggle>();
        toggle.RegisterValueChangedCallback(ToggleSound);
        int startingValue = PlayerPrefs.GetInt(playerPrefsID, 1);
        bool initialValue = startingValue == 1 ? true : false;
        toggle.value = initialValue;

        optionsToggles.Add(toggle);
        optionsRoot.Add(togglePrefab);
    }

    private QuizConfiguration InitializeQuiz()
    {
        QuizConfiguration config = new QuizConfiguration();

        for (int i = 0; i < contentToggles.Count; i++)
        {
            if (contentToggles[i] != null && contentToggles[i][0].value)
            {
                config.Verbs.AddRange(globalVariables.WordLists[i].VocabData.VerbList);
                config.Adjectives.AddRange(globalVariables.WordLists[i].VocabData.AdjectiveList);
                config.Nouns.AddRange(globalVariables.WordLists[i].VocabData.NounList);
                config.Adverbs.AddRange(globalVariables.WordLists[i].VocabData.AdverbList);

                foreach (var question in globalVariables.WordLists[i].QuestionTypes)
                {
                    if (question.Category == QuestionCategory.Grammar)
                    {
                        config.Grammers.AddRange(globalVariables.WordLists[i].VocabData.GrammerList);
                    }
                    else if (question.Category == QuestionCategory.Expression)
                    {
                        config.Expressions.AddRange(globalVariables.WordLists[i].VocabData.ExpressionList);
                    }
                    else if (question.Category == QuestionCategory.KoSoADo)
                    {
                        config.KoSOADo.AddRange(globalVariables.WordLists[i].VocabData.KoSoDoAs);
                    }
                    else if (question.Category == QuestionCategory.Reading)
                    {
                        config.Readings.AddRange(globalVariables.WordLists[i].VocabData.ReadingList);
                    }
                }

                for (int j = 0; j < contentToggles[i].Count -1 ; j++)
                {
                    if (contentToggles[i][j+1].value)
                    {
                        bool includesType = true;
                        foreach (var question in config.questionTypes)
                        {
                            if (globalVariables.WordLists[i].QuestionTypes[j].Title == question.Title)
                            {
                                includesType = false;
                            }
                        }
                        if (includesType)
                        {
                            config.questionTypes.Add(globalVariables.WordLists[i].QuestionTypes[j]);
                        }
                    }
                }
            }
        }

        config.PracticeMode = optionsToggles[0].value;
        config.SelfTest = optionsToggles[1].value;
        config.UseKanaKeyboard = optionsToggles[2].value;
        config.DebugEnemyHealth = optionsToggles[3].value;
        config.EndlessMode = optionsToggles[4].value;
        return config;
    }

    private void SetPlayerPrefs()
    {
        for (int i = 0; i < contentToggles.Count; i++)
        {
            string packedData = "";
            for (int j = 0; j < contentToggles[i].Count; j++)
            {
                packedData += contentToggles[i][j].value ? "true" : "false";
                packedData += ",";
            }

            PlayerPrefs.SetString($"Source.{globalVariables.WordLists[i].SourceName}", packedData);
        }

        PlayerPrefs.SetInt("AdventureLength", AdventureLength.value);
        PlayerPrefs.SetInt("StartingHealth", StartingHealth.value);

        PlayerPrefs.SetInt("PracticeMode", optionsToggles[0].value ? 1 : 0);
        PlayerPrefs.SetInt("PlacementTest", optionsToggles[1].value ? 1 : 0);
        PlayerPrefs.SetInt("AutoKeyboard", optionsToggles[2].value ? 1 : 0);
        PlayerPrefs.SetInt("DebugEnemyHealth", optionsToggles[3].value ? 1 : 0);
        PlayerPrefs.SetInt("EndlessMode", optionsToggles[3].value ? 1 : 0);
    }

    public void Restart()
    {
        UpdateStats();
        SetVisible(true);
    }
}

public class QuizConfiguration
{
    public bool AdventureMode;
    public bool DebugEnemyHealth;

    public int AdventureLength;
    public int StartingHealth;

    public bool PracticeMode = false;
    public bool UseKanaKeyboard = false;
    public bool EndlessMode = false;
    public bool SelfTest = false;

    public List<QuestionType> questionTypes = new();
    public List<Verb> Verbs = new();
    public List<Adjective> Adjectives = new();
    public List<Adverb> Adverbs = new();
    public List<Expression> Expressions = new();
    public List<Noun> Nouns = new();
    public List<Grammer> Grammers = new();
    public List<KoSoADo> KoSOADo = new();
    public List<ReadingQuestion> Readings = new();

    public bool IsValid()
    {
        if (questionTypes.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}