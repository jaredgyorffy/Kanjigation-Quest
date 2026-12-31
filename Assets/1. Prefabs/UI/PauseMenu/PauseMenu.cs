using System;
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
    private Button exitButton;
    private Button settingsButton;

    private Button backToMenuButton;
    private Button saveSettingsButton;

    private bool isGamePaused = false;

    [SerializeField] private MainMenu mainMenu;
    private IAudioManagerService audioService;

    Toggle mute;

    Slider volumeSliderMaster;
    Slider volumeSliderSFX;
    Slider volumeSliderUI;

    private void Awake()
    {
        root = uiDocument.rootVisualElement;
        pauseMenuElement = root.MQ("PauseMenu");
        settingsMenuElement = root.MQ("SettingsMenu");

        volumeSliderMaster = settingsMenuElement.MQ<Slider>("Slider_Volume_Master");
        volumeSliderSFX = settingsMenuElement.MQ<Slider>("Slider_Volume_SFX");
        volumeSliderUI = settingsMenuElement.MQ<Slider>("Slider_Volume_SFX");
        mute = settingsMenuElement.MQ<Toggle>("Mute");
    }

    private void OnEnable()
    {
        BindEvents();
        BindSettingsMenuEvents();
    }
    
    private void Start()
    {
        ResumeGame();
        audioService = ServiceLocator.Instance.Get<IAudioManagerService>();
        volumeSliderMaster.value = PlayerPrefs.GetFloat("MasterVolume", 1);
        volumeSliderSFX.value = PlayerPrefs.GetFloat("SFXVolume", 1);
        volumeSliderUI.value = PlayerPrefs.GetFloat("UIVolume", 1);

        mute.value = PlayerPrefs.GetInt("Mute", 0) == 1;
        audioService.SetAudioSettings(volumeSliderMaster.value, volumeSliderSFX.value, volumeSliderUI.value);
        audioService.SetMute(mute.value);
    }


    private void BindEvents()
    {
        inputManager.Exit_Performed += ExitPressed;

        resumeButton = pauseMenuElement.MQ<Button>("Resume");
        resumeButton.clicked += OnResumeButtonClicked;

        exitButton = pauseMenuElement.MQ<Button>("Exit");
        exitButton.clicked += OnExitButtonClicked;

        settingsButton = pauseMenuElement.MQ<Button>("Settings");
        settingsButton.clicked += OnSettingsButtonClicked;
    }

    private void BindSettingsMenuEvents()
    {
        backToMenuButton = settingsMenuElement.MQ<Button>("Btn_Back");
        backToMenuButton.clicked += OnBackButtonClicked;

        saveSettingsButton = settingsMenuElement.MQ<Button>("Btn_Save");
        saveSettingsButton.clicked += OnSaveSettingsButtonClicked;
        mute.RegisterValueChangedCallback(OnPressMute);
    }

    private void OnPressMute(ChangeEvent<bool> evt)
    {
        if (evt.newValue)
        {
            PlayerPrefs.SetInt("Mute", 1);
            audioService.SetMute(true);
        }
        else
        {
            PlayerPrefs.SetInt("Mute", 0);
            audioService.SetMute(false);
            audioService.Play("ToggleOff");
        }
    }

    private void OnSaveSettingsButtonClicked()
    {
        PlayerPrefs.SetFloat("MasterVolume", volumeSliderMaster.value);
        PlayerPrefs.SetFloat("SFXVolume", volumeSliderSFX.value);
        PlayerPrefs.SetFloat("UIVolume", volumeSliderUI.value);
        audioService.SetAudioSettings(volumeSliderMaster.value, volumeSliderSFX.value, volumeSliderUI.value);
        audioService.Play("ButtonClick");
    }

    private void OnBackButtonClicked()
    {
        pauseMenuElement.style.display = DisplayStyle.Flex;
        settingsMenuElement.style.display = DisplayStyle.None;
        audioService.Play("ButtonClick");
    }

    private void PausePerformed()
    {
        audioService.Play("Pause");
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

    private void OnSettingsButtonClicked()
    {
        pauseMenuElement.style.display = DisplayStyle.None;
        settingsMenuElement.style.display = DisplayStyle.Flex;
        audioService.Play("ButtonClick");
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
        audioService.Play("ButtonClick");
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
        audioService.Play("ButtonClick");
        audioService.Play("Pause");
    }

    private void OnExitButtonClicked()
    {
        ExitToStartScreen();
        audioService.Play("ButtonClick");
    }

    private void OnQuitButtonClicked()
    {
        ExitGame();
    }

    private void OnDisable()
    {
        inputManager.Exit_Performed -= ExitPressed;
        settingsButton.clicked -= OnSettingsButtonClicked;
        resumeButton.clicked -= OnResumeButtonClicked;
        exitButton.clicked -= OnExitButtonClicked;
    }
}
