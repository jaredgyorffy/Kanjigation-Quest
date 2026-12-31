using NaughtyAttributes;
using System;
using System.Collections.Generic;
using Unity.Properties;
using Hieki.Search;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class AdventureMode : MonoBehaviour
{
    [SerializeField] private UIDocument testScreen;
    private VisualElement testScreenRoot;

    [SerializeField] private UIDocument learningScreen;
    private VisualElement learningScreenRoot;

    [SerializeField] private QuizMediator quizMediator;
    [SerializeField] private LearningMenu learningMenu;

    [SerializeField] private UIDocument battleMenu;
    private VisualElement battleMenuRoot;

    [CreateProperty] public string BattleText => battleText;
    private string battleText = "";
    [CreateProperty] public string EnemyName => enemyName;
    private string enemyName = "Test Enemy";
    [CreateProperty] public float EnemyCurrentHP => enemyCurrentHP;
    private float enemyCurrentHP = 100;

    [CreateProperty] public StyleLength EnemyCurrentPercent => Length.Percent(EnemyCurrentHP / EnemyMaxHP * 100);
    [CreateProperty] public float PlayerCurrentHP => playerCurrentHP;
    private float playerCurrentHP = 100;
    [CreateProperty] public float EnemyMaxHP => enemyMaxHP;
    private float enemyMaxHP = 100;
    [CreateProperty] public float PlayerMaxHP => playerMaxHP;
    private float playerMaxHP = 100;
    [CreateProperty] public StyleLength PlayerCurrentPercent => Length.Percent(PlayerCurrentHP / playerMaxHP * 100);

    [CreateProperty] public string LeftText => leftText;
    private string leftText;

    [CreateProperty] public string RightText => rightText;
    private string rightText;

    [CreateProperty] public string ForwardText => forwardText;
    private string forwardText;

    private Action restartAction;
    private bool debugEnemyHealth = false;

    [SerializeField] private float inputDelay = 5;
    private QuizConfiguration config;
    private Monster currentMonster;
    [SerializeField] private GameObject monster;
    private Animator animator;
    private SpriteRenderer monsterSprite;
    private Image uiMonsterSprite;
    private Queue<MonsterDifficulty> campaignOrder;
    private VisualElement enemy;
    private VisualElement player;
    private VisualElement dialogueBox;
    [SerializeField] MonsterLibrary monsterLibrary;
    [SerializeField] private DungeonGenerator dungeonGenerator;
    private Button leftButton;
    private Button rightButton;
    private Button centerButton;

    private VisualElement playerHealth;
    private VisualElement playerHealthbarFlash;

    private VisualElement enemyHealth;
    private VisualElement enemyHealthbarFlash;

    private DungeonDirection currentDirectionInput;
    private QuestionCategory currentCategory;

    private PlayerInventory inventory;
    [SerializeField] private InputManager inputManager;
    IAudioManagerService audioManager;
    public bool Initialized { get; private set; }

    void Start()
    {
        battleMenuRoot = battleMenu.rootVisualElement;
        testScreenRoot = testScreen.rootVisualElement.MQ<VisualElement>("Panel");
        learningScreenRoot = learningScreen.rootVisualElement;
        SetlearningVisible(false);
        uiMonsterSprite = battleMenuRoot.MQ<Image>("EnemySprite");
        enemy = battleMenuRoot.MQ<VisualElement>("Enemy");
        player = battleMenuRoot.MQ<VisualElement>("Player");
        dialogueBox = battleMenuRoot.MQ<VisualElement>("DialogueBox");
        playerHealth = battleMenuRoot.MQ<VisualElement>("PlayerHP").MQ<VisualElement>("HealthBarBackground");
        enemyHealth = battleMenuRoot.MQ<VisualElement>("EnemyHP").MQ<VisualElement>("HealthBarBackground"); ;
        enemyHealthbarFlash = enemyHealth.MQ<VisualElement>("Flash");
        playerHealthbarFlash = playerHealth.MQ<VisualElement>("Flash");

        audioManager = ServiceLocator.Instance.Get<IAudioManagerService>();

        playerHealth.RegisterCallback<TransitionEndEvent>(evt => playerHealth.RemoveFromClassList("Jump"));
        playerHealthbarFlash.RegisterCallback<TransitionEndEvent>(evt => playerHealthbarFlash.RemoveFromClassList("Flash"));

        enemyHealth.RegisterCallback<TransitionEndEvent>(evt => enemyHealth.RemoveFromClassList("Jump"));
        enemyHealthbarFlash.RegisterCallback<TransitionEndEvent>(evt => enemyHealthbarFlash.RemoveFromClassList("Flash"));

        enemyHealth.MQ<VisualElement>("HealthBarMask").SetBinding("style.width", new DataBinding()
        {
            dataSource = this,
            dataSourcePath = new PropertyPath(nameof(this.EnemyCurrentPercent)),
        });

        enemyHealth.MQ<VisualElement>("PreviewMask").SetBinding("style.width", new DataBinding()
        {
            dataSource = this,
            dataSourcePath = new PropertyPath(nameof(this.EnemyCurrentPercent)),
        });

        playerHealth.MQ<VisualElement>("HealthBarMask").SetBinding("style.width", new DataBinding()
        {
            dataSource = this,
            dataSourcePath = new PropertyPath(nameof(this.PlayerCurrentPercent)),
        });

        playerHealth.MQ<VisualElement>("PreviewMask").SetBinding("style.width", new DataBinding()
        {
            dataSource = this,
            dataSourcePath = new PropertyPath(nameof(this.PlayerCurrentPercent)),
        });

        SetDialogueBoxText("");
        animator = monster.GetComponent<Animator>();
        monsterSprite = monster.GetComponent<SpriteRenderer>();
        battleMenuRoot.dataSource = this;
        SetBattleUIVisibility(false);
        SetMonsterVisible(false);
        monsterSprite.enabled = false;
        dungeonGenerator.TileSequenceComplete += GenerateEncounter;
        learningMenu.SubmitButtonPressed += DeployLearningMonster;
        leftButton = battleMenuRoot.MQ<Button>("Left");
        rightButton = battleMenuRoot.MQ<Button>("Right");
        centerButton = battleMenuRoot.MQ<Button>("Forward");
        inventory = ServiceLocator.Instance.Get<PlayerInventory>();
    }

    private void SetDialogueBoxText(string text)
    {
        if (text == "")
        {
            battleText = "";
            dialogueBox.RemoveFromClassList("Visible");
            dialogueBox.AddToClassList("Disabled");
        }
        else
        {
            battleText = text;
            dialogueBox.RemoveFromClassList("Disabled");
            dialogueBox.AddToClassList("Visible");
        }
    }

    private void Update()
    {
        if (currentMonster == null)
        {
            return;
        }

        uiMonsterSprite.sprite = monsterSprite.sprite;
        uiMonsterSprite.scaleMode = ScaleMode.StretchToFill;

        float scale = currentMonster.Scale;
        Rect rect = monsterSprite.sprite.rect;
        Vector2 pivot = monsterSprite.sprite.pivot;

        uiMonsterSprite.style.width = rect.width * scale;
        uiMonsterSprite.style.height = rect.height * scale;
    }

    private void MonsterTintRGB()
    {
        uiMonsterSprite.style.unityBackgroundImageTintColor = Color.HSVToRGB((Time.time / 2) % 1, 1, 1);
    }

    public void InitializeAdventure(float playerMaxHP, QuizConfiguration config, Action restartAction = null)
    {
        this.config = config;
        quizMediator.SetQuizType(QuestionCategory.Vocab);
        quizMediator.InitializeQuiz(config);
        learningMenu.InitializeQuiz(config);
        debugEnemyHealth = config.DebugEnemyHealth;
        this.playerMaxHP = playerMaxHP;
        playerCurrentHP = playerMaxHP;



        this.restartAction = restartAction;
        if (Initialized != true)
        {
            leftButton.clicked += () => SetNextDirection(DungeonDirection.Left);
            centerButton.clicked += () => SetNextDirection(DungeonDirection.Forward);
            rightButton.clicked += () => SetNextDirection(DungeonDirection.Right);
            inputManager.Submit_Performed += SubmitPerformed;
            inputManager.Forward_Performed += ForwardPerformed;
            inputManager.Left_Performed += LeftPerformed;
            inputManager.Right_Performed += RightPerformed;

            quizMediator.AnswerSubmitted += ResolveBattle;
        }

        Initialized = true;
        SetQuizQuestionType(GetRandomQuestionType(config.questionTypes));
        SetDirectionButtonVisibility(false);
        SetTestVisible(false);
        Invoke("StartAdventure", 1);
    }

    private void SubmitPerformed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SetNextDirection(DungeonDirection.Forward);
    }

    private void LeftPerformed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SetNextDirection(DungeonDirection.Left);
    }

    private void RightPerformed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SetNextDirection(DungeonDirection.Right);
    }

    private void ForwardPerformed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        SetNextDirection(DungeonDirection.Forward);
    }

    private void StartAdventure()
    {
        campaignOrder = GenerateMonsterOrder(config.AdventureLength);
        TryGenerateRandomMonster();
        DeployMonster();
        monsterSprite.enabled = true;
        animator.SetBool("Spawned", true);
    }

    private void SetQuizQuestionType(QuestionType questionType)
    {
        quizMediator.CurrentQuiz.SetQuestionType(questionType);
        currentCategory = questionType.Category;
    }

    private void SetDirectionButtonVisibility(bool visibility)
    {
        if (visibility)
        {
            leftButton.AddToClassList("Visible");
            rightButton.AddToClassList("Visible");
            centerButton.AddToClassList("Visible");
            leftButton.RemoveFromClassList("Hidden");
            rightButton.RemoveFromClassList("Hidden");
            centerButton.RemoveFromClassList("Hidden");
        }
        else
        {
            leftButton.AddToClassList("Hidden");
            rightButton.AddToClassList("Hidden");
            centerButton.AddToClassList("Hidden");
            leftButton.RemoveFromClassList("Visible");
            rightButton.RemoveFromClassList("Visible");
            centerButton.RemoveFromClassList("Visible");
            leftText = "";
            forwardText = "";
            rightText = "";
        }
    }

    private Queue<MonsterDifficulty> GenerateMonsterOrder(int monsterCount)
    {
        Queue<MonsterDifficulty> monsters = new Queue<MonsterDifficulty>();
        for (int i = 1; i <= monsterCount; i++)
        {
            if (i <= Mathf.Floor(monsterCount * 0.34f))
            {
                Debug.Log($"{i}: easy");
                monsters.Enqueue(MonsterDifficulty.Easy);
            }
            else if (i <= Mathf.Floor(monsterCount * 0.67f))
            {
                Debug.Log($"{i}: medium");
                monsters.Enqueue(MonsterDifficulty.Medium);
            }
            else if (i < monsterCount)
            {
                Debug.Log($"{i}: hard");
                monsters.Enqueue(MonsterDifficulty.Hard);
            }
            else if (i == monsterCount)
            {
                Debug.Log($"{i}: boss");
                monsters.Enqueue(MonsterDifficulty.Boss);
            }
        }

        return monsters;
    }

    public void Unsubscribe()
    {
        if (Initialized)
        {
            quizMediator.AnswerSubmitted -= ResolveBattle;
            SetTestVisible(true);
        }
        Initialized = false;
    }

    private void SetBattleScreenVisible(bool visible)
    {
        if (visible)
        {
            battleMenuRoot.SetEnabled(true);
            battleMenuRoot.visible = true;
        }
        else
        {
            battleMenuRoot.SetEnabled(false);
            battleMenuRoot.visible = false;
        }
    }

    private void SetTestVisible(bool visible)
    {
        if (visible)
        {
            testScreenRoot.RemoveFromClassList("Hidden");
            testScreenRoot.AddToClassList("Visible");
            testScreen.sortingOrder = 3;
            //testScreenRoot.SetEnabled(true);
            //testScreenRoot.pickingMode = PickingMode.Position;
        }
        else
        {
            testScreenRoot.RemoveFromClassList("Visible");
            testScreenRoot.AddToClassList("Hidden");
            testScreen.sortingOrder = 0;
            //testScreenRoot.SetEnabled(false);
            //testScreenRoot.pickingMode = PickingMode.Ignore;
        }
    }

    private void SetlearningVisible(bool visible)
    {
        if (visible)
        {
            learningScreenRoot.AddToClassList("Visible");
            learningScreenRoot.RemoveFromClassList("Hidden");
            learningScreen.sortingOrder = 3;
        }
        else
        {
            learningScreenRoot.AddToClassList("Hidden");
            learningScreenRoot.RemoveFromClassList("Visible");
            learningScreen.sortingOrder = 0;
        }
    }

    IEnumerator WaitForInputBeforeProceeding()
    {
        float timeDelay = inputDelay;
        if (enemyCurrentHP == 0)
        {
            SetBattleUIVisibility(false);
        }
        else if (enemyCurrentHP != enemyMaxHP)
        {
            timeDelay = 999;
        }

        float time = 0;
        currentDirectionInput = DungeonDirection.None;
        while (time < timeDelay)
        {
            time += Time.deltaTime;
            if (currentDirectionInput != DungeonDirection.None)
            {
                time = timeDelay;
                if (enemyCurrentHP == 0)
                {
                    SetMonsterVisible(false);
                }
            }
            yield return null;
        }
        SetDialogueBoxText("");

        if (currentMonster.MonsterType == MonsterType.Kodama && enemyCurrentHP > 0)
        {
            SetTestVisible(true);
            quizMediator.CurrentQuiz.SetNextQuestion(learningMenu.currentQuestion);
        }
        else
        {
            NextQuestionOrQuiz();
        }
    }

    private void SetMonsterVisible(bool Visible)
    {
        if (Visible)
        {
            uiMonsterSprite.RemoveFromClassList("Hidden");
            uiMonsterSprite.AddToClassList("Visible");

        }
        else
        {
            uiMonsterSprite.RemoveFromClassList("Visible");
            uiMonsterSprite.AddToClassList("Hidden");
        }
    }

    private void NextQuestionOrQuiz()
    {
        if (enemyCurrentHP <= 0)
        {
            CombatRewards();

            if (dungeonGenerator.CurrentTile.Endpoints.Count > 1)
            {
                if (campaignOrder.TryPeek(out _) == false)
                {
                    StartVictorySequence();
                    return;
                }
                dungeonGenerator.MoveToDecisionPoint(PathChoosingSequence);
                return;
            }
            else
            {
                SetQuizQuestionType(GetRandomQuestionType(config.questionTypes));
                if (TryGenerateRandomMonster() == false)
                {
                    return;
                }
                dungeonGenerator.GenerateNextTile(DungeonDirection.None);
                return;
            }
        }

        if (playerCurrentHP <= 0)
        {
            restartAction.Invoke();
            return;
        }

        if (currentCategory == QuestionCategory.FinalBoss)
        {
            quizMediator.CurrentQuiz.SetQuestionType(GetRandomQuestionType(config.questionTypes));
        }

        SetDialogueBoxText("");
        SetTestVisible(true);
        quizMediator.CurrentQuiz.PrepareNextQuestion(GetQuestionDifficulty());
    }

    private QuestionDifficulty GetQuestionDifficulty()
    {
        return currentMonster.MonsterDifficulty switch
        {
            MonsterDifficulty.Easy => QuestionDifficulty.Easy,
            MonsterDifficulty.Medium => QuestionDifficulty.Medium,
            MonsterDifficulty.Hard => QuestionDifficulty.Hard,
            MonsterDifficulty.Boss => QuestionDifficulty.Hard,
            _ => QuestionDifficulty.Medium
        };
    }

    private void CombatRewards()
    {
        ModifyPlayerHealth(2);
    }

    private void ModifyPlayerHealth(int health)
    {
        playerCurrentHP = Mathf.Clamp(playerCurrentHP + health, 0, playerMaxHP);
        if (health < 0)
        {
            playerHealth.AddToClassList("Jump");
            playerHealthbarFlash.AddToClassList("Flash");
            audioManager.Play("PlayerDamaged");
        }
        else
        {
            audioManager.Play("PlayerHealed");
        }
    }

    private void StartVictorySequence()
    {
        if (config.EndlessMode)
        {
            StartAdventure();
        }
        else
        {
            SetBattleUIVisibility(false);
            audioManager.Play("Victory");
            SetDialogueBoxText($"You are the Conjugation Master!");
            Invoke("VictoryCondition", inputDelay);
            return;
        }
    }

    private void PathChoosingSequence()
    {
        SetDialogueBoxText("");
        StartCoroutine(ChooseDungeonPath(null));
    }

    IEnumerator ChooseDungeonPath(Action action)
    {
        List<QuestionType> questionTypes = GenerateQuestionTypes(dungeonGenerator.CurrentTile.Endpoints);
        List<DungeonDirection> directions = InitializeDirectionButtons(dungeonGenerator.CurrentTile.Endpoints, questionTypes);
        SetDialogueBoxText ($"Waiting for Input");

        currentDirectionInput = DungeonDirection.None;
        audioManager.Play("Sweep");
        yield return new WaitUntil(() => IsValidDirectionChoice(directions, currentDirectionInput));
        SetDialogueBoxText($"");
        audioManager.Play("SceneTransition");
        SetDirectionButtonVisibility(false);
        int currentQuestionTypeIndex = GetSelectedDirectionIndex(currentDirectionInput, dungeonGenerator.CurrentTile.Endpoints);
        SetQuizQuestionType(questionTypes[currentQuestionTypeIndex]);
        if (currentCategory.IsLearning())
        {
            GenerateLearningMonster();
        }
        else
        {
            TryGenerateRandomMonster();
        }

        DungeonTile nextTile = dungeonGenerator.GenerateNextTile(currentDirectionInput);
    }

    private bool IsValidDirectionChoice(List<DungeonDirection> validDirections, DungeonDirection direction)
    {
        if (validDirections.Contains(direction))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private List<QuestionType> GenerateQuestionTypes(List<DungeonEndPoint> endpoints)
    {
        List<QuestionType> questionLibrary = new();
        if (campaignOrder.Count <= 1)
        {
            QuestionType finalBoss = new();
            finalBoss.Title = "らすぼす";
            finalBoss.Category = QuestionCategory.FinalBoss;
            foreach (var endpoint in endpoints)
            {
                questionLibrary.Add(finalBoss);
            }
            return questionLibrary;
        }

        questionLibrary.AddRange(config.questionTypes);

        List <QuestionType> choices = new();

        bool canStudy = !config.SelfTest && currentMonster.MonsterType != MonsterType.Kodama;
        for (int i = 0; i < endpoints.Count; i++)
        {
            if (quizMediator.CurrentQuiz.Perfect && canStudy)
            {
                QuestionType learningType = new QuestionType();
                switch (currentCategory)
                {
                case QuestionCategory.Vocab:
                    {
                        if (QuestionUnlockManager.GetAmountlocked(QuestionUnlockManager.GetRelevantWordsFromConfig(config, QuestionCategory.Vocab)) > 0)
                        {
                            learningType.Title = "Learn Vocab Word";
                            learningType.Category = QuestionCategory.VocabLearning;
                            choices.Add(learningType);
                            canStudy = false;
                            continue;
                        }
                        break;
                    }
                case QuestionCategory.Expression:
                    {
                        if (QuestionUnlockManager.GetAmountlocked(QuestionUnlockManager.GetRelevantWordsFromConfig(config, QuestionCategory.Expression)) > 0)
                        {
                            learningType.Title = "Learn Expression";
                            learningType.Category = QuestionCategory.ExpressionLearning;
                            choices.Add(learningType);
                            canStudy = false;
                            continue;
                        }

                        break;
                    }
                case QuestionCategory.Grammar:
                    {
                        if (QuestionUnlockManager.GetAmountlocked(QuestionUnlockManager.GetRelevantWordsFromConfig(config, QuestionCategory.Grammar)) > 0)
                        {
                            learningType.Title = "Learn Grammar";
                            learningType.Category = QuestionCategory.GrammarLearning;
                            choices.Add(learningType);
                            canStudy = false;
                            continue;
                        }
                        break;
                    }
                default:
                {
                    break;
                }

                }
            }

            QuestionType questionType = GetRandomQuestionType(questionLibrary);
            if (questionLibrary.Count > endpoints.Count - i)
            {
                questionLibrary.Remove(questionType);
            }
            choices.Add(questionType);
        }

        choices.Shuffle();
        return choices;
    }

    private QuestionType GetRandomQuestionType(List<QuestionType> questions)
    {
        List<QuestionType> questionTypes = new();
        if (questions.Count <= 1)
        {
            return questions[0];
        }
        foreach (QuestionType questionType in questions)
        {
            questionTypes.Add(questionType);
        }
        return questionTypes[UnityEngine.Random.Range(0, questionTypes.Count)];
    }

    private int GetSelectedDirectionIndex(DungeonDirection currentDirectionInput, List<DungeonEndPoint> Endpoints)
    {
        for (int i = 0; i < Endpoints.Count; i++)
        {
            if (currentDirectionInput == Endpoints[i].Direction)
            {
                return i;
            }
        }
        return 0;
    }

    private List<DungeonDirection> InitializeDirectionButtons(List<DungeonEndPoint> endpoints, List<QuestionType> options)
    {
        SetDirectionButtonVisibility(false);
        List<DungeonDirection> directions = new List< DungeonDirection>();
        for (int i = 0; i < endpoints.Count; i++)
        {
            if (endpoints[i].Direction == DungeonDirection.Left)
            {
                leftButton.AddToClassList("Visible");
                leftButton.RemoveFromClassList("Hidden");
                leftText = options[i].Title;
                directions.Add(DungeonDirection.Left);
            }
            else if (endpoints[i].Direction == DungeonDirection.Forward)
            {
                centerButton.AddToClassList("Visible");
                centerButton.RemoveFromClassList("Hidden");
                forwardText = options[i].Title;
                directions.Add(DungeonDirection.Forward);
            }
            else if (endpoints[i].Direction == DungeonDirection.Right)
            {
                rightButton.AddToClassList("Visible");
                rightButton.RemoveFromClassList("Hidden");
                rightText = options[i].Title;
                directions.Add(DungeonDirection.Right);
            }
        }
        return directions;
    }

    private void SetNextDirection(DungeonDirection direction)
    {
        currentDirectionInput = direction;
    }

    private void SetBattleUIVisibility(bool visibility)
    {
        if (visibility)
        {
            enemy.AddToClassList("Visible");
            enemy.RemoveFromClassList("Hidden");
            player.AddToClassList("Visible");
            player.RemoveFromClassList("Hidden");
        }
        else
        {
            enemy.AddToClassList("Hidden");
            enemy.RemoveFromClassList("Visible");
            player.AddToClassList("Hidden");
            player.RemoveFromClassList("Visible");
        }
    }

    private void GenerateEncounter()
    {
        if (currentCategory.IsLearning())
        {
            DeployShrine();
        }
        else
        {
            DeployMonster();
        }
    }

    private void DeployShrine()
    {
        SetBattleUIVisibility(false);
        SetMonsterVisible(true);
        SetDialogueBoxText($"Discovered a shrine to a forgotten concept.");
        SetMonsterSprite((int)currentMonster.MonsterType);
        animator.SetBool("Death", false);
        animator.SetBool("Spawned", false);
        monsterSprite.enabled = true;

        StartCoroutine("WaitForInputBeforeLearning");
    }

    IEnumerator WaitForInputBeforeLearning()
    {
        float timeDelay = inputDelay;

        float time = 0;
        currentDirectionInput = DungeonDirection.None;
        while (time < timeDelay)
        {
            time += Time.deltaTime;
            if (currentDirectionInput != DungeonDirection.None)
            {
                time = timeDelay;
            }
            yield return null;
        }
        SetDialogueBoxText("");
        NextLearning(currentCategory);
    }

    private void DeployLearningMonster()
    {
        SetlearningVisible(false);
        SetMonsterSprite((int)currentMonster.MonsterType);
        animator.SetBool("Death", false);
        animator.SetBool("Spawned", true);
        monsterSprite.enabled = true;
        currentMonster.Name = learningMenu.CurrentKanji + "神";
        enemyName = currentMonster.Name;
        enemyCurrentHP = currentMonster.MaxHP;
        enemyMaxHP = currentMonster.MaxHP;
        SetDialogueBoxText("");

        enemy.AddToClassList("Visible");
        SetBattleUIVisibility(true);
        SetDialogueBoxText($"{currentMonster.Name} appears!");
        StartCoroutine("WaitForInputBeforeProceeding");
    }

    private void GenerateLearningMonster()
    {
        currentMonster = new Monster();
        currentMonster.MaxHP = 1;
        currentMonster.MonsterType = MonsterType.Kodama;
        currentMonster.MonsterDifficulty = MonsterDifficulty.Easy;
    }

    private void NextLearning(QuestionCategory category)
    {
        SetDialogueBoxText("");
        learningMenu.PrepareNextLearning(category);
        SetlearningVisible(true);
    }

    private void DeployMonster()
    {
        if (debugEnemyHealth)
        {
            enemyMaxHP = 1;
        }
        else
        {
            enemyMaxHP = currentMonster.MaxHP;
        }
        enemyCurrentHP = enemyMaxHP;

        enemyName = currentMonster.Name;
        uiMonsterSprite.style.unityBackgroundImageTintColor = currentMonster.Tint;
        SetDialogueBoxText($"A wild {currentMonster.Name} appears!");

        SetMonsterSprite((int)currentMonster.MonsterType);
        animator.SetBool("Death", false);
        animator.SetBool("Spawned", true);
        monsterSprite.enabled = true;
        SetBattleUIVisibility(true);
        SetMonsterVisible(true);

        audioManager.Play(currentMonster.MonsterDifficulty + "Monster");
        StartCoroutine("WaitForInputBeforeProceeding");
    }

    private bool TryGenerateRandomMonster()
    {
        if (campaignOrder.TryPeek(out MonsterDifficulty difficulty))
        {
            currentMonster = monsterLibrary.GetRandomMonsterByDifficulty(campaignOrder.Dequeue());
            return true;
        }
        else
        {
            StartVictorySequence();
            return false;
        }
    }


    private void SetMonsterSprite(int monster)
    {
        for (int i = 0; i < animator.layerCount; i++)
        {
            if (monster == i)
            {
                animator.SetLayerWeight(i, 1);
            }
            else
            {
                animator.SetLayerWeight(i, 0);
            }
        }
    }

    private void VictoryCondition()
    {
        restartAction.Invoke();
    }

    private void ResolveBattle(bool answerCorrect, bool shouldContinue, string answer)
    {
        if (!shouldContinue)
        {
            return;
        }
        uiMonsterSprite.Focus();
        SetTestVisible(false);
        if (answerCorrect)
        {
            enemyCurrentHP -= 1;
            enemyHealth.AddToClassList("Jump");
            enemyHealthbarFlash.AddToClassList("Flash");

            SetDialogueBoxText($"{answer} is Correct! Dealt damage to {enemyName}!");
            
            if (enemyCurrentHP > 0)
            {
                Invoke("HurtEnemy", 0.1f);
            }
        }
        else
        {
            AttackPlayer();
            if (currentMonster.MonsterType != MonsterType.Kodama)
            {
                ModifyPlayerHealth(-1);
            }
            SetDialogueBoxText($"Incorrect! The correct answer was {answer}.");
        }

        if (enemyCurrentHP <= 0)
        {
            Invoke("EnemyDeath", 0.25f);
            animator.SetBool("Death", true);
            if (currentMonster.MonsterType == MonsterType.Kodama)
            {
                SetDialogueBoxText($"{answer} is Correct! You are filled with the power of {learningMenu.CurrentKanji}!");
            }
            else
            {
                SetDialogueBoxText($"{answer} is Correct! You defeated the {enemyName}!");
            }
        }

        if (playerCurrentHP <= 0)
        {
            SetDialogueBoxText($"Defeat: You have been Conjugated. The correct answer was {answer}.");
            audioManager.Play("Failure");
        }

        StartCoroutine("WaitForInputBeforeProceeding");
    }

    private void HurtEnemy()
    {
        animator.SetTrigger("Hurt");
        audioManager.Play("EnemyHit");
    }

    private void AttackPlayer()
    {
        animator.SetTrigger("Attack");
        audioManager.Play("EnemyAttack");
    }

    private void EnemyDeath()
    {
        animator.SetBool("Death", true);
        audioManager.Play("EnemyHit");
        audioManager.Play("EnemyDeath");
    }

    private void OnDestroy()
    {
        leftButton.clicked -= () => SetNextDirection(DungeonDirection.Left);
        centerButton.clicked -= () => SetNextDirection(DungeonDirection.Forward);
        rightButton.clicked -= () => SetNextDirection(DungeonDirection.Right);
        inputManager.Submit_Performed -= SubmitPerformed;
        inputManager.Forward_Performed -= ForwardPerformed;
        inputManager.Left_Performed -= LeftPerformed;
        inputManager.Right_Performed -= RightPerformed;
        quizMediator.AnswerSubmitted -= ResolveBattle;
    }
}
