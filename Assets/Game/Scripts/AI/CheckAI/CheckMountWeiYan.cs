// 检查坐骑尾焰挂点
#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using LuaInterface;

public sealed class CheckMountWeiYan : BaseCheckAI {

    public override void Init()
    {
        this.checkCD = 0.1f;
        this.luaFuncName = "CheckMountWeiYan";
    }

    protected override string[] GetGuids()
    {
        return AssetDatabase.FindAssets("t:GameObject", new string[] { "Assets/Game/Actors/Mount" });
    }

    protected override Object GetObject(string path)
    {
        var mount = AssetDatabase.LoadAssetAtPath(path, typeof(GameObject)) as GameObject;
        // 通过是否挂有ActorFadeout组件来区分坐骑与其它预制体
        if (mount.GetComponent<ActorFadeout>())
        {
            return mount;
        }
            
        return null;
    }

    protected override BaseWarningWindow GetWindow()
    {
        return EditorWindow.GetWindowWithRect<MountWarningWindow>(new Rect(Screen.width / 2, 600, 800, 600));
    }
}
#endif
