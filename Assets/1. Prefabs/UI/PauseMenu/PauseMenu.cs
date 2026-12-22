using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    
    [SerializeField] private  UIDocument uiDocument;
    private VisualElement root;

    private VisualElement pauseMenuElement;
    private VisualElement settingsMenuElement;
    
    private Button resumeButton;
    private Button settingsButton;
    private Button exitButton;
    private Button quitButton;

    //private Button backToMenuButton;
    //private Button saveSettingsButton;

    private bool isGamePaused = false;

    /*Slider volumeSliderMaster;
    Slider volumeSliderMusic;
    Slider volumeSliderSFX;
    Slider volumeSliderEnvironment;*/

    [SerializeField] private MainMenu mainMenu;


    private void Awake()
    {
        root = uiDocument.rootVisualElement;
        pauseMenuElement = root.MQ("PauseMenu");
        settingsMenuElement = root.MQ("SettingsMenu");
        
        /*volumeSliderMaster = settingsMenuElement.MQ<Slider>("Slider_Volume_Master");
        volumeSliderMusic = settingsMenuElement.MQ<Slider>("Slider_Volume_Music");
        volumeSliderSFX = settingsMenuElement.MQ<Slider>("Slider_Volume_SFX");
        volumeSliderEnvironment = settingsMenuElement.MQ<Slider>("Slider_Volume_Environment");*/
    }

    private void OnEnable()
    {
        BindEvents();
    }
    
    private void Start()
    {
        OnResumeButtonClicked();
    }


    private void BindEvents()
    {
        BindPauseMenuEvents();
    }

    private void PausePerformed()
    {
        if (isGamePaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        isGamePaused = true;
        ShowUI();
        PauseTime();
    }

    private void ResumeGame()
    {
        isGamePaused = false;
        HideUI();
        UnpauseTime();
    }

    private void RestartLevel()
    {
        HideUI();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ExitToStartScreen()
    {
        mainMenu.Restart();
        UnpauseTime();
        HideUI();
    }

    private void ExitGame()
    {
#if UNITY_STANDALONE
        Application.Quit();
#endif
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void UnlockCursor()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    private void LockCursor()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }

    private void PauseTime()
    {
        Time.timeScale = 0;
        isGamePaused = true;
    }

    private void UnpauseTime()
    {
        Time.timeScale = 1;
        isGamePaused = false;
    }

    public bool GetIsGamePaused()
    {
        return isGamePaused;
    }


    private void ExitPressed(InputAction.CallbackContext context)
    {
        PausePerformed();
    }

    private void BindPauseMenuEvents()
    {
        resumeButton = pauseMenuElement.MQ<Button>("Resume");
        resumeButton.clicked += OnResumeButtonClicked;
        
        exitButton = pauseMenuElement.MQ<Button>("Exit");
        exitButton.clicked += OnExitButtonClicked;
    }


    private void OnBackButtonClicked()
    {
        pauseMenuElement.style.display = DisplayStyle.Flex;
        settingsMenuElement.style.display = DisplayStyle.None;
    }

    public void ShowUI()
    {
        pauseMenuElement.style.display = DisplayStyle.Flex;
        settingsMenuElement.style.display = DisplayStyle.None;
        
        root.AddToClassList("ScaleStart");
        root.RemoveFromClassList("ScaleEnd");
    }

    public void HideUI()
    {
        pauseMenuElement.style.display = DisplayStyle.None;
        settingsMenuElement.style.display = DisplayStyle.None;

        root.RemoveFromClassList("ScaleStart");
        root.AddToClassList("ScaleEnd");
    }

    private void OnResumeButtonClicked()
    {
        ResumeGame();
    }

    private void OnSettingsButtonClicked()
    {
        pauseMenuElement.style.display = DisplayStyle.None;
        settingsMenuElement.style.display = DisplayStyle.Flex;
    }

    private void OnExitButtonClicked()
    {
        ExitToStartScreen();
    }

    private void OnQuitButtonClicked()
    {
        ExitGame();
    }

    private void OnDisable()
    {
        resumeButton.clicked -= OnResumeButtonClicked;
        exitButton.clicked -= OnExitButtonClicked;
    }
}
