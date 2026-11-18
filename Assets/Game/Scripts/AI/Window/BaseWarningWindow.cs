#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public abstract class BaseWarningWindow : EditorWindow
{
    protected string title = "Warning Window";
    protected string notice = string.Empty;

    private static List<AIObject> list = new List<AIObject>();
    private static Object selectObj;
    private Vector2 scrollerPos = new Vector2();

    public List<AIObject> List
    {
        set
        {
            list = value;
            selectObj = null;
            scrollerPos = Vector2.zero;
        }
        get
        {
            return list;
        }
    }

    private void OnGUI()
    {
        // Title
        GUILayout.Space(10f);
        EditorGUILayout.LabelField(
            this.title, GUIWarningWindow.LabelTitleStyle);
        GUILayout.Space(20f);

        EditorGUILayout.LabelField(
            this.notice, GUI.skin.label);

        scrollerPos = EditorGUILayout.BeginScrollView(this.scrollerPos);
        var count = list.Count;
        if (count > 0)
        {
            EditorGUILayout.LabelField("数量: " + count);
        }
        foreach (var aiObj in list)
        {
            var style = EditorStyles.textField;
            if (aiObj.obj == selectObj)
                style = EditorStyles.whiteLabel;
            if (GUILayout.Button(aiObj.exception + "   " + aiObj.obj.name, style))
            {
                selectObj = aiObj.obj;
                EditorGUIUtility.PingObject(aiObj.obj);
            }
        }
        EditorGUILayout.EndScrollView();

        this.ShowNotification(new GUIContent(this.notice));
    }

    public abstract void Init();
}

public static class GUIWarningWindow
{
    public static GUIStyle LabelTitleStyle { get; private set; }
    static GUIWarningWindow()
    {
        LabelTitleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 18,
            alignment = TextAnchor.MiddleCenter,
            padding = new RectOffset(0, 0, 0, 0),
        };
    }
}
#endif