//------------------------------------------------------------------------------
// Copyright (c) 2018-2018 Nirvana Technology Co. Ltd.
// All Right Reserved.
// Unauthorized copying of this file, via any medium is strictly prohibited.
// Proprietary and confidential.
//------------------------------------------------------------------------------

using System;
using System.Collections;
using LuaInterface;
using Nirvana;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO.Compression;
using System.IO;
using UnityEngine.UI;

/// <summary>
/// Used to start the game.
/// </summary>
public sealed class GameRoot : MonoBehaviour
{
    [SerializeField]
    private GameObject loadingPrefab;

    private LuaState luaState;
    private LuaBundleLoader luaLoader;

    private LuaFunction luaUpdate;
    private LuaFunction luaStop;
    private LuaFunction luaFocus;
    private LuaFunction luaPause;
    private LuaFunction luaExecuteGm;
    private LuaFunction luaCollectgarbage;


    /// <summary>
    /// Gets the singleton instance.
    /// </summary>
    public static GameRoot Instance { get; private set; }

    /// <summary>
    /// The stop event for lua.
    /// </summary>
    [NoToLua]
    public event Action StopEvent;

    /// <summary>
    /// The lua state.
    /// </summary>
    [NoToLua]
    public LuaState LuaState
    {
        get
        {
            return luaState;
        }
    }

    /// <summary>
    /// Clear old lua vm, restart the game.
    /// </summary>
    public void Restart()
    {
        // Stop the lua engine.
        if (this.luaState != null)
        {
            if (this.luaStop != null)
            {
                this.luaStop.Call();
            }

            if (this.StopEvent != null)
            {
                this.StopEvent();
            }

            var oldState = this.luaState;
            this.luaState = null;
            Scheduler.Delay(() => oldState.Dispose());
            this.luaLoader = null;
        }

        // Kill all dotween.
        DG.Tweening.DOTween.KillAll(false);

        // Clear all cache.
        GameObjectPool.Instance.Clear();
        PrefabPool.Instance.Clear();
        ScriptablePool.Instance.Clear();
        SpritePool.Instance.Clear();

        // Stop all controllers.
        AudioManager.StopAll();

        // Clear memory.
        Resources.UnloadUnusedAssets();
        GC.Collect();

        // Destroy self.
        GameObject.Destroy(this.gameObject);

        // Reload start scene.
        SceneManager.LoadScene(0);
    }

    /// <summary>
    /// Prune the lua bundles.
    /// </summary>
    public void PruneLuaBundles()
    {
        luaLoader.PruneLuaBundles();
    }

    /// <summary>
    /// Set the user ID for bugly
    /// </summary>
    public void SetBuglyUserID(string userID)
    {
        BuglyAgent.SetUserId(userID);
    }

    /// <summary>
    /// Set the scene ID for bugly
    /// </summary>
    public void SetBuglySceneID(int sceneID)
    {
        BuglyAgent.SetScene(sceneID);
    }

    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_Socket_Core(IntPtr l)
    {
        return LuaDLL.luaopen_socket_core(l);
    }

    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_Mime_Core(IntPtr l)
    {
        return LuaDLL.luaopen_mime_core(l);
    }

    private void Awake()
    {
        // 创建Loading界面.
        var loading = GameObject.Find("Loading");
        if (loading == null)
        {
            loading = GameObject.Instantiate(this.loadingPrefab);
            loading.name = loading.name.Replace("(Clone)", string.Empty);
            GameObject.DontDestroyOnLoad(loading);
        }

        // 初始化bugly
        this.InitBuglySDK();

        // 永久存在的单件.
        Instance = this;
        GameObject.DontDestroyOnLoad(this.gameObject);

        // 初始化日志工具.
        LogSystem.AddAppender(new LogUnity());

        // 监听低内存更新
        Application.lowMemory -= this.OnLowMemory;
        Application.lowMemory += this.OnLowMemory;

        // 修复ugui text 花屏问题
        FontTextureReBuild.Instance.SetIsOpen(true);

        // 监听下载事件
#if UNITY_EDITOR
        AssetManager.DownloadStartEvent += 
            url => Debug.LogFormat("##DownloadStart: {0} {1}", Time.realtimeSinceStartup, url);
        AssetManager.DownloadFinishEvent += 
            url => Debug.LogFormat("##DownloadFinish: {0} {1}", Time.realtimeSinceStartup, url);
#endif
    }

    private void InitBuglySDK()
    {
#if _DEBUG
        // 开启SDK的日志打印，发布版本请务必关闭
        BuglyAgent.ConfigDebugMode(true);
#endif

        // 配置标识参数, 必须在InitWithAppId之前调用.
        BuglyAgent.ConfigDefault(
            ChannelAgent.GetChannelID(), 
            Application.version,
            string.Empty, 
            0);

#if UNITY_IOS
        BuglyAgent.InitWithAppId("e47049b903");
#elif UNITY_ANDROID
        BuglyAgent.InitWithAppId("9bc29707af");
#endif

        // 如果你确认已在对应的iOS工程或Android工程中初始化SDK，那么在脚本中只
        // 需启动C#异常捕获上报功能即可
        BuglyAgent.EnableExceptionHandler();
    }

    private void OnDestroy()
    {
        Instance = null;
    }

    private void Start()
    {
#if UNITY_EDITOR
        UnityEngine.PlayerPrefs.SetInt("develop_mode", 1);  // 编辑器模式下启动默认开启开发者模式
        DeveloperHotupdate.CacheAllFileModifyTime();

//         string path = Path.Combine(Application.dataPath, "../AssetsCheck/ErrorStatistics.txt");
//         if (File.Exists(path))
//         {
//             string[] lines = File.ReadAllLines(path);
//             if (lines.Length > 0)
//             {
//                 Debug.LogError("检查结果显示存在不规范资源，请尽快解决！");
//                 for (int i = 0; i < lines.Length; i++)
//                 {
//                     Debug.LogError(lines[i]);
//                 }
//             }
//         }
#endif

#if UNITY_IOS
        UnzipAssetBundle unzip = new UnzipAssetBundle();
        unzip.Start(()=>
        {
            Scheduler.RunCoroutine(this.StartGame());
        });
		return;

#endif

        Scheduler.RunCoroutine(this.StartGame());
    }

    private IEnumerator StartGame()
    {
        // 初始化资源管理器.
        Debugger.Log("Start loading local manifest.");
        yield return AssetManager.Dispose();
        var waitMainfest = AssetManager.LoadLocalManifest("AssetBundle");
        yield return waitMainfest;
        if (waitMainfest.Error != null)
        {
            Debug.LogError(
                "Load local manifest failed: " + waitMainfest.Error);
            yield break;
        }

        Debugger.Log("Local manifest loaded.");
        AssetManager.IgnoreHashCheck = true;

        // 构造Lua脚本加载器.
        this.luaLoader = new LuaBundleLoader();
        this.luaLoader.SetupLoadTable();

        // 初始化Lua虚拟机.
        this.luaState = new LuaState();
        this.luaState.Start();
        this.luaState.OpenLibs(LuaDLL.luaopen_struct);
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
        luaState.OpenLibs(LuaDLL.luaopen_bit);
#endif
        this.OpenLuaSocket();
        this.OpenCJson();
        LuaLog.OpenLibs(this.luaState);

        this.luaState.LuaSetTop(0);
        LuaBinder.Bind(this.luaState);
        DelegateFactory.Init();
        LuaCoroutine.Register(this.luaState, this);

        try
        {
            // 执行启动文件.
            this.luaState.DoFile("main.lua");

            // 获取Update函数
            this.luaUpdate = this.luaState.GetFunction("GameUpdate");
            this.luaStop = this.luaState.GetFunction("GameStop");
            this.luaFocus = this.luaState.GetFunction("GameFocus");
            this.luaPause = this.luaState.GetFunction("GamePause");
            this.luaExecuteGm = this.luaState.GetFunction("ExecuteGm");
            this.luaCollectgarbage = this.luaState.GetFunction("Collectgarbage");
        }
        catch (LuaException exp)
        {
            Debug.LogError(exp.Message);
        }
    }

    private void Update()
    {
        if (this.luaState != null)
        {
            this.luaState.Collect();
            this.luaUpdate.Call();
        }

        FontTextureReBuild.Instance.Update();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (this.luaState != null)
        {
            this.luaFocus.Call(hasFocus);
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (this.luaState != null)
        {
            this.luaPause.Call(pauseStatus);
        }
    }

#if UNITY_EDITOR
    private void OnApplicationQuit()
    {
        if (this.luaState != null)
        {
            if (this.luaStop != null)
            {
                this.luaStop.Call();
            }

            if (this.StopEvent != null)
            {
                this.StopEvent();
            }

            this.luaState.Dispose();
            this.luaState = null;
        }
    }
#endif

    private void OpenLuaSocket()
    {
        LuaConst.openLuaSocket = true;
        this.luaState.BeginPreLoad();
        this.luaState.RegFunction("socket.core", LuaOpen_Socket_Core);
        this.luaState.RegFunction("mime.core", LuaOpen_Mime_Core);
        this.luaState.EndPreLoad();
    }

    private void OpenCJson()
    {
        this.luaState.LuaGetField(LuaIndexes.LUA_REGISTRYINDEX, "_LOADED");
        this.luaState.OpenLibs(LuaDLL.luaopen_cjson);
        this.luaState.LuaSetField(-2, "cjson");

        this.luaState.OpenLibs(LuaDLL.luaopen_cjson_safe);
        this.luaState.LuaSetField(-2, "cjson.safe");
    }

    private void OnLowMemory()
    {
        // Clear all cache.
        GameObjectPool.Instance.ClearAllUnused();
        PrefabPool.Instance.ClearAllUnused();
        ScriptablePool.Instance.ClearAllUnused();
        SpritePool.Instance.ClearAllUnused();

        Collectgarbage("collect");

        // Clear lua memory.
        if (this.luaState != null)
        {
            this.luaState.Collect();
        }

        // Clear the unity memory.
        Resources.UnloadUnusedAssets();
#if !UNITY_EDITOR
        GC.Collect();
#endif
    }

    /// <summary>
    /// Reduce the memory.
    /// </summary>
    public void ReduceMemory(bool isClearAllPool = false)
    {
        if (isClearAllPool)
        {
            GameObjectPool.Instance.ClearAllUnused();
            PrefabPool.Instance.ClearAllUnused();
            ScriptablePool.Instance.ClearAllUnused();
            SpritePool.Instance.ClearAllUnused();
            AssetManager.UnloadAllUnUsedAssetBundle();
        }

        Collectgarbage("collect");

        // Clear lua memory.
        if (this.luaState != null)
        {
            this.luaState.Collect();
        }

#if !UNITY_EDITOR
        GC.Collect();
#endif

        // Clear the unity memory.
        Resources.UnloadUnusedAssets();
    }

    [NoToLua]
    public void ExecuteGm(string gm)
    {
        if (null != this.luaExecuteGm)
        {
            this.luaExecuteGm.Call(gm);
        }
    }

    [NoToLua]
    public double Collectgarbage(string param)
    {
        if (null != this.luaCollectgarbage)
        {
            return this.luaCollectgarbage.Invoke<string, double>(param);
        }
        return 0;
    }

#if UNITY_EDITOR
    private static string notice;
    private static float timer;
    [NoToLua]
    public static void ShowMessage(string str, float time)
    {
        notice = str;
        timer = Time.realtimeSinceStartup + time;
    }

    private void OnGUI()
    {
        if (timer > Time.realtimeSinceStartup)
        {
            Rect area = new Rect(Screen.width / 2 - 100, Screen.height / 2 - 50, 200, 100);
            GUI.Box(area, "");
            GUI.Label(area, notice, MessageStyle.NoticeStyle);
        }
    }

    [NoToLua]
    public static class MessageStyle
    {
        public static GUIStyle NoticeStyle { get; private set; }
        static MessageStyle()
        {
            NoticeStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 40,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(0, 0, 0, 0),
            };
        }
    }
#endif
}
