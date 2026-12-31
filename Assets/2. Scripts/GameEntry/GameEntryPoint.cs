using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public class GameEntryPoint
{

    private AudioManager audioManager;

    public void Initialize()
    {
        LocalSerializedData.WarnAboutNonDefaultSettings();

        if (ServiceLocator.Instance != null)
        {
            ServiceLocator.Instance.OnBootstrapped();
        }

        var asyncHandle = Addressables.LoadAssetAsync<GlobalVariables>("GlobalTuner.asset");
        GlobalVariables GlobalTuner = asyncHandle.WaitForCompletion();
        audioManager = new AudioManager(GlobalTuner.SoundLibrary);
        ServiceLocator.Instance.Register<IAudioManagerService>(audioManager);
    }

    public void ManualUpdate()
    {

    }

    public void ManualFixedUpdate()
    {
        if (!SceneManager.GetActiveScene().name.Equals("StartScreen"))
        {

        }
    }

    public void OnAfterSceneLoad()
    {
        string activeSceneName = SceneManager.GetActiveScene().name;
        bool isOnStartScreen = activeSceneName.Equals("StartScreen");

        if (!isOnStartScreen)
        {
            audioManager.OnAfterGameplaySceneLoad();
        }
        else
        {
            ServiceLocator.Instance.UnregisterAllServices();
        }

    }

    public void OnAfterGameplaySceneUnload()
    {
    }

    public void OnQuit()
    {
        if (Bootstrapper.isQuitting)
        {
        }
    }
}
