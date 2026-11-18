using UnityEngine;
using UnityEditor;
using Nirvana;
using System;

public class LogConsole : EditorWindow
{
    private LogFile logFile = null;
    private bool isLoging = false;
	private static bool[] isLogActTypeCustom = new bool[2];

	[MenuItem("自定义工具/性能测试/日志控制台", false, 110)]
    public static void ShowWindow()
    {
        EditorWindow window = EditorWindow.GetWindow(typeof(LogConsole));
        window.titleContent = new GUIContent("LogConsole");
    }

    private void OnGUI()
    {
        if (!this.isLoging)
        {
            if (GUILayout.Button("开始输出"))
            {
                this.StartLog();
            }
        }
        else
        {
            if (GUILayout.Button("停止输出"))
            {
                this.StopLog();
            }
        }

        if (GUILayout.Button("清除日志"))
        {
            this.ClearLog();
        }

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
             "在游戏启动后才能使用",
             MessageType.Info);

            this.StopLog();

            return;
        }

        this.DrawLogActToggle(LogActType.PrefabReferenceCount, "Prefab引用计数");
        this.DrawLogActToggle(LogActType.AssetBundleReferenceCount, "AssetBundle引用计数");
        this.DrawLogActToggle(LogActType.LoadIndependAssetBundle, "加载独立AssetBundle");
        this.DrawLogActToggle(LogActType.LoadDependAssetBundel, "加载依赖AssetBundle");
        this.DrawLogActToggle(LogActType.LoadAssetBundleFromCache, "加载AssetBundle");
        this.DrawLogActToggle(LogActType.UnloadAssetBundle, "卸载AssetBundle");
        //this.DrawLogActToggle(LogActType.LoadAssetBundleComplete, "AssetBundle加载完成");
        //this.DrawLogActToggle(LogActType.AsyncLoadPrefab, "异步加载prefab");
        //this.DrawLogActToggle(LogActType.AsyncLoadPrefabComplete, "异步加载prefab完成");

        this.DrawLogActToggle(LogActTypeCustom.SendProtocol, "发送协议");
		this.DrawLogActToggle(LogActTypeCustom.DecodeProtocol, "接收协议");
    }

    private void DrawLogActToggle(LogActType logActType, string showName)
    {
        bool is_act = EditorGUILayout.Toggle(showName, LogSystem.IsLogAct(logActType));
        LogSystem.SetLogAct(logActType, is_act);
    }


	private void DrawLogActToggle(LogActTypeCustom logActTypeCustom,string showName)
	{
		//bool is_act = EditorGUILayout.Toggle(showName, );
		
		bool is_act = EditorGUILayout.Toggle(showName, this.IsLogAct(logActTypeCustom));
		string GMContent = string.Format("/cmd SetLogAct {0},{1}", logActTypeCustom.ToString(),is_act);
		isLogActTypeCustom[(int)logActTypeCustom] = is_act;
		GameRoot.Instance.ExecuteGm(GMContent);
		//GameRoot.Instance.ExecuteGm(GMContent);
	}

	private bool IsLogAct(LogActTypeCustom logActTypeCustom)
	{
		bool flag = false;
		switch (logActTypeCustom)
		{
			case LogActTypeCustom.SendProtocol:
				flag = isLogActTypeCustom[0];
				break;
			case LogActTypeCustom.DecodeProtocol:
				flag = isLogActTypeCustom[1];
				break;
			default:
				break;
		}
		return flag;
	}

    private void StartLog()
    {
        if (this.isLoging)
        {
            return;
        }

        this.isLoging = true;
        if (null == this.logFile)
        {
            Debug.Log("Start Log");
            this.logFile = new LogFile(false);
            LogSystem.AddAppender(this.logFile);
        }
    }

    private void StopLog()
    {
        if (!this.isLoging)
        {
            return;
        }

        this.isLoging = false;
        if (null != this.logFile)
        {
            Debug.Log("Stop Log");
            LogSystem.RemoveAppender(this.logFile);
            this.logFile = null;
        }
    }

    private void ClearLog()
    {
        if (null == this.logFile)
        {
            this.logFile = new LogFile(false);
        }

        Debug.Log("Clear Log");
        this.logFile.ClearLog();
    }
}

public enum LogActTypeCustom
{
	/// <summary>
	/// 发送协议
	/// </summary>
	SendProtocol = 0,
	DecodeProtocol = 1,
}