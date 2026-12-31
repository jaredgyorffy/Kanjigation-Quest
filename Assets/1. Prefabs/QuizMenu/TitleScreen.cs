using UnityEngine;
using UnityEngine.UIElements;

public class TitleScreen : MonoBehaviour
{
    private UIDocument titleScreen;
    private VisualElement root;
    private VisualElement tapToContinue;

    [SerializeField] private UIDocument mainMenu;
    IAudioManagerService audioService;
    private void Awake()
    {
        PlayerInventory playerInventory = new PlayerInventory();
        playerInventory.Initialize();
    }
    private void Start()
    {
        titleScreen = GetComponent<UIDocument>();
        root = titleScreen.rootVisualElement;
        audioService = ServiceLocator.Instance.Get<IAudioManagerService>();
        root.MQ<Button>("Continue").clicked += OnTouched;
        SetupYoyo();
    }

    private void SetupYoyo()
    {
        tapToContinue = titleScreen.rootVisualElement.MQ<VisualElement>("Prompt");
        //tapToContinue.RegisterCallback<TransitionEndEvent>(evt => tapToContinue.ToggleInClassList("Visible"));
        //root.schedule.Execute(() => tapToContinue.ToggleInClassList("Hidden")).StartingIn(100);
    }

    private void OnTouched()
    {
        titleScreen.rootVisualElement.MandatoryQ<VisualElement>("Background").AddToClassList("SlowFadeOut");
        audioService.Play("TitleScreen");
        mainMenu.rootVisualElement.MQ<Button>("Adventure").Focus();
        Invoke("TurnOff", 1);
    }

    private void TurnOff()
    {
        root.AddToClassList("Disabled");
        root.pickingMode = PickingMode.Ignore;
        titleScreen.sortingOrder = -1;
    }
}
