#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using LuaInterface;
using Nirvana;

public static class AIController {
    static bool hasChecked = false;

    // 把继承于BaseCheckAI的脚步在这里实例化
    private static BaseCheckAI[] checkAIs = {
        new CheckMountWeiYan(),
    };

    public static void Start(LuaState luaState)
    {
        if (hasChecked)
        {
            Debug.LogWarning("不能检查两次！");
            return;
        }
        hasChecked = true;
        BaseCheckAI.LuaState = luaState;
        Scheduler.RunCoroutine(StartCheck());
    }

    private static IEnumerator StartCheck()
    {
        foreach(var checkAI in checkAIs)
        {
            yield return Wait(checkAI);
        }
    }

    private static IEnumerator Wait(BaseCheckAI checker)
    {
        checker.Init();
        yield return checker.Start();
        checker.ShowWindow();
    }
}
#endif
