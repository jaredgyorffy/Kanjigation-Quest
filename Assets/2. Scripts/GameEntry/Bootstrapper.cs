using UnityEngine;
using UnityEngine.LowLevel;
using static UnityEngine.PlayerLoop.FixedUpdate;
using static UnityEngine.PlayerLoop.Update;

public struct MyFixedUpdate { }
public struct MyUpdate { }

public static class Bootstrapper
{
    public static bool isQuitting;
    static GameEntryPoint gameEntryPoint;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    public static void Initialize()
    {
        isQuitting = false;
        Application.quitting += OnQuit;
        gameEntryPoint = new GameEntryPoint();
        gameEntryPoint.Initialize();

        InitializeFixedUpdateLoop();
        InitializeUpdateLoop();
    }

    private static void InitializeFixedUpdateLoop()
    {
        var myFixedUpdate = new PlayerLoopSystem
        {
            subSystemList = null,
            updateDelegate = ManualFixedUpdate,
            type = typeof(MyFixedUpdate)
        };

        PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();

        for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
        {
            if (currentPlayerLoop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.FixedUpdate))
            {
                currentPlayerLoop.subSystemList[i] = PlayerLoopUtil.AddSystem<AudioFixedUpdate>(currentPlayerLoop.subSystemList[i], myFixedUpdate); //AudioFixedUpdate runs directly before ScriptRunBehaviourFixedUpdate
                break;
            }
        }
        PlayerLoop.SetPlayerLoop(currentPlayerLoop);
    }

    private static void InitializeUpdateLoop()
    {
        var myUpdate = new PlayerLoopSystem
        {
            subSystemList = null,
            updateDelegate = ManualUpdate,
            type = typeof(MyUpdate)
        };

        PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();

        for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
        {
            if (currentPlayerLoop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.Update))
            {
                currentPlayerLoop.subSystemList[i] = PlayerLoopUtil.AddSystem<ScriptRunBehaviourUpdate>(currentPlayerLoop.subSystemList[i], myUpdate);
                break;
            }
        }
        PlayerLoop.SetPlayerLoop(currentPlayerLoop);
    }

    private static void ManualUpdate()
    {
        if (Application.isPlaying)
        {
            gameEntryPoint.ManualUpdate();
        }
    }

    private static void ManualFixedUpdate()
    {
        if (Application.isPlaying)
        {
            gameEntryPoint.ManualFixedUpdate();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void OnAfterSceneLoad()
    {
        gameEntryPoint.OnAfterSceneLoad();
    }


    private static void OnQuit()
    {
        isQuitting = true;

        gameEntryPoint.OnQuit();

        PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
        for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
        {
            if (currentPlayerLoop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.FixedUpdate))
            {
                currentPlayerLoop.subSystemList[i] = PlayerLoopUtil.RemoveSystem<MyFixedUpdate>(currentPlayerLoop.subSystemList[i]);
                break;
            }
        }

        for (int i = 0; i < currentPlayerLoop.subSystemList.Length; i++)
        {
            if (currentPlayerLoop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.Update))
            {
                currentPlayerLoop.subSystemList[i] = PlayerLoopUtil.RemoveSystem<MyUpdate>(currentPlayerLoop.subSystemList[i]);
                break;
            }
        }

        PlayerLoop.SetPlayerLoop(currentPlayerLoop);
        Application.quitting -= OnQuit;
    }
}
