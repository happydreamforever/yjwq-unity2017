#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public sealed class MountWarningWindow : BaseWarningWindow
{
    public override void Init()
    {
        this.title = "坐骑尾焰";
        this.notice = "坐骑尾焰配置异常，请检查！！！";
    }
}
#endif
