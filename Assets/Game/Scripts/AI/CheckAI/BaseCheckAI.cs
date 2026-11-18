#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using LuaInterface;

public abstract class BaseCheckAI {
    private static LuaState luaState;
    protected string luaFuncName;
    protected float checkCD = 0;
    private float nextTime = 0f;
    private string[] guids;
    private List<AIObject> list = new List<AIObject>();

    public static LuaState LuaState
    {
        set
        {
            luaState = value;
            if (null != luaState)
            {
                luaState.DoFile("editor/check_ai");
            }
        }
    }

    public IEnumerator Start()
    {
        this.list.Clear();
        this.guids = this.GetGuids();
        return this.Update(luaState);
    }

    private IEnumerator Update(LuaState luaState)
    {
        if (this.luaFuncName == string.Empty)
        {
            Debug.LogError("LuaFunc is Empty!");
            yield break;
        }
        if (null == luaState)
        {
            Debug.LogError("LuaState is Null!");
            yield break;
        }
        var luaFunc = luaState.GetFunction(this.luaFuncName);
        if (null == luaFunc)
        {
            Debug.LogError("Not Exist " + this.luaFuncName);
            yield break;
        }
        int index = 0;
        int totalCount = this.guids.Length;
        while(index < totalCount)
        {
            if (this.nextTime <= Time.realtimeSinceStartup)
            {
                var guid = this.guids[index++];
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var obj = this.GetObject(path);
                if (null != obj)
                {
                    string exception = luaFunc.Invoke<Object, string>(obj);
                    if (exception != string.Empty && exception != null && exception != "")
                    {
                        list.Add(new AIObject(obj, exception));
                    }
                }
                this.nextTime += this.checkCD;
            }
            yield return null;
        }
    }

    private bool Check(Object obj)
    {
        return false;
    }

    public List<AIObject> GetObjList()
    {
        return this.list;
    }

    public void ShowWindow()
    {
        if (this.list.Count <= 0)
            return;
        var window = this.GetWindow();
        window.Init();
        window.List = this.list;
        window.Show();
    }

    public abstract void Init();

    protected abstract string[] GetGuids();

    protected abstract Object GetObject(string path);

    protected abstract BaseWarningWindow GetWindow();

}

public struct AIObject
{
    public Object obj;
    public string exception;

    public AIObject(Object obj, string exception)
    {
        this.obj = obj;
        this.exception = exception;
    }
}
#endif
