using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Nirvana;

public static class NewUtilU3d
{
    // 通知SDK游戏启动，关闭闪屏页
    public static void CloseSplash()
    {
        ChannelAgent.CloseSplash();
    }


    public static void StartCheck()
    {
#if UNITY_EDITOR
        AIController.Start(GameRoot.Instance.LuaState);
#endif
    }
}
