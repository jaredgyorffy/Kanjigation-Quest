using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;

public static class PlayerLoopUtil
{
    public static PlayerLoopSystem AddSystem<T>(in PlayerLoopSystem loopSystem, PlayerLoopSystem systemToAdd) where T : struct
    {
        PlayerLoopSystem newPlayerLoop = new()
        {
            loopConditionFunction = loopSystem.loopConditionFunction,
            type = loopSystem.type,
            updateDelegate = loopSystem.updateDelegate,
            updateFunction = loopSystem.updateFunction
        };

        List<PlayerLoopSystem> newSubSystemList = new();

        foreach (var subSystem in loopSystem.subSystemList)
        {
            newSubSystemList.Add(subSystem);

            if (subSystem.type == typeof(T))
                newSubSystemList.Add(systemToAdd);
        }

        newPlayerLoop.subSystemList = newSubSystemList.ToArray();
        return newPlayerLoop;
    }

    public static PlayerLoopSystem RemoveSystem<T>(in PlayerLoopSystem loopSystem) where T : struct
    {
        PlayerLoopSystem newPlayerLoop = new()
        {
            loopConditionFunction = loopSystem.loopConditionFunction,
            type = loopSystem.type,
            updateDelegate = loopSystem.updateDelegate,
            updateFunction = loopSystem.updateFunction
        };

        List<PlayerLoopSystem> newSubSystemList = new();

        foreach (var subSystem in loopSystem.subSystemList)
        {
            if (subSystem.type != typeof(T))
                newSubSystemList.Add(subSystem);
        }

        newPlayerLoop.subSystemList = newSubSystemList.ToArray();
        return newPlayerLoop;
    }


    //var sb = new StringBuilder();
    //PlayerLoopUtil.RecursivePlayerLoopPrint(currentPlayerLoop, sb, 0);
    //Debug.Log(sb.ToString());
    public static void RecursivePlayerLoopPrint(PlayerLoopSystem def, StringBuilder sb, int depth)
    {
        if (depth == 0)
        {
            sb.AppendLine("ROOT NODE");
        }
        else if (def.type != null)
        {
            for (int i = 0; i < depth; i++)
            {
                sb.Append("\t");
            }
            sb.AppendLine(def.type.Name);
        }
        if (def.subSystemList != null)
        {
            depth++;
            foreach (var s in def.subSystemList)
            {
                RecursivePlayerLoopPrint(s, sb, depth);
            }
            depth--;
        }
    }
}
