using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine.UI;

public class ChangeTextEditor : BaseEditorWindow
{
    private bool checkColor;
    private int changeColor;
    private Color oldColor;
    private Color newColor;

    private bool checkFont;
    private int changeFont;
    private Font newFont;
    private Font oldFont;

    private bool checkSize;
    private int changeSize;
    private int newSize;
    private int oldSize;

    private int changeShadow;
    private bool checkShadow;
    private Color shadowEffectColor;
    private float shadowEffectDistanceX;
    private float shadowEffectDistanceY;
    private bool shadowUseAlpha;

    private int changeOutline;
    private bool checkOutline;
    private Color outlineEffectColor;
    private float outlineEffectDistanceX;
    private float outlineEffectDistanceY;
    private bool outlineUseAlpha;

    private List<GameObject> list = new List<GameObject>();
    private Vector2 scrollerPos;
    private GameObject selectObj;

    [MenuItem("自定义工具/换UI工具/替换字体")]
    private static void ShowWindow()
    {
        EditorWindow.GetWindow<ChangeTextEditor>(false, "替换字体");
    }
    private void OnGUI()
    {

        this.checkColor = GUILayout.Toggle(this.checkColor, new GUIContent("CheckColor:"), EditorStyles.foldout);
        if (this.checkColor)
        {
            GUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
            this.changeColor = EditorGUILayout.IntPopup(this.changeColor, new string[] { "CheckColor", "NotCare" }, new int[] { 0, 1 });
            if (this.changeColor == 0)
            {
                this.oldColor = EditorGUILayout.ColorField("OldColor: ", this.oldColor);
                this.newColor = EditorGUILayout.ColorField("NewColor: ", this.newColor);
            }
            GUILayout.EndVertical();
        }
           
        this.checkFont = GUILayout.Toggle(this.checkFont, new GUIContent("CheckFont:"), EditorStyles.foldout);
        if (this.checkFont)
        {
            GUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
            this.changeFont = EditorGUILayout.IntPopup(this.changeFont, new string[] { "CheckFont", "NotCare" }, new int[] { 0, 1 });
            if (this.changeFont == 0)
            {
                this.oldFont = EditorGUILayout.ObjectField("OldFont: ", this.oldFont, typeof(Font), true) as Font;
                this.newFont = EditorGUILayout.ObjectField("NewFont: ", this.newFont, typeof(Font), true) as Font;
            }
            GUILayout.EndVertical();
        }

        this.checkSize = GUILayout.Toggle(this.checkSize, new GUIContent("CheckSize:"), EditorStyles.foldout);
        if (this.checkSize)
        {
            GUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
            this.changeSize = EditorGUILayout.IntPopup(this.changeSize, new string[] { "CheckSize", "NotCare" }, new int[] { 0, 1 });
            if (this.changeSize == 0)
            {
                this.oldSize = EditorGUILayout.IntField("OldSize: ", this.oldSize);
                this.newSize = EditorGUILayout.IntField("NewSize: ", this.newSize);
            }
            GUILayout.EndVertical();
        }

        this.checkShadow = GUILayout.Toggle(this.checkShadow, new GUIContent("ChangeShadow:"), EditorStyles.foldout);
        if (this.checkShadow)
        {
            GUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
            this.changeShadow = EditorGUILayout.IntPopup(this.changeShadow, new string[] {"AddShadow", "RemoveShadow", "NotCare" }, new int[] { 0, 1, 2 });
            if (this.changeShadow == 0)
            {
                this.shadowEffectColor = EditorGUILayout.ColorField("EffectColor: ", this.shadowEffectColor);
                this.shadowEffectDistanceX = EditorGUILayout.FloatField("EffectDistanceX: ", this.shadowEffectDistanceX);
                this.shadowEffectDistanceY = EditorGUILayout.FloatField("EffectDistanceY: ", this.shadowEffectDistanceY);
                this.shadowUseAlpha = EditorGUILayout.Toggle("UseAlpha: ", this.shadowUseAlpha);
            }
            GUILayout.EndVertical();
        }

        this.checkOutline = GUILayout.Toggle(this.checkOutline, new GUIContent("ChangeOutline:"), EditorStyles.foldout);
        if (this.checkOutline)
        {
            GUILayout.BeginVertical(EditorStyles.inspectorDefaultMargins);
            this.changeOutline = EditorGUILayout.IntPopup(this.changeOutline, new string[] { "AddOutline", "RemoveOutline", "NotCare" }, new int[] { 0, 1, 2 });
            if (this.changeOutline == 0)
            {
                this.outlineEffectColor = EditorGUILayout.ColorField("EffectColor: ", this.outlineEffectColor);
                this.outlineEffectDistanceX = EditorGUILayout.FloatField("EffectDistanceX: ", this.outlineEffectDistanceX);
                this.outlineEffectDistanceY = EditorGUILayout.FloatField("EffectDistanceY: ", this.outlineEffectDistanceY);
                this.outlineUseAlpha = EditorGUILayout.Toggle("UseAlpha: ", this.outlineUseAlpha);
            }
            GUILayout.EndVertical();
        }
        GUILayout.Space(10);
        if (GUILayout.Button("替换选中"))
        {
            this.ChangeText();
        }
        if (GUILayout.Button("全局替换"))
        {
            this.ChangeAllText();
        }
        if (list.Count > 0)
        {
            GUILayout.Label("修改数量：" + list.Count.ToString());
            scrollerPos = EditorGUILayout.BeginScrollView(scrollerPos, EditorStyles.textField, GUILayout.Height(200));
            foreach(var obj in list)
            {
                if (null == obj)
                {
                    this.list.Remove(obj);
                    break;
                }
                var style = EditorStyles.textField;
                if (obj == this.selectObj)
                    style = EditorStyles.whiteLabel;
                if (GUILayout.Button(obj.name, style))
                {
                    this.selectObj = obj;
                    EditorGUIUtility.PingObject(obj);
                }
            }
            EditorGUILayout.EndScrollView();
        }
    }

    private void Check(GameObject go)
    {
        var texts = go.GetComponentsInChildren<Text>(true);
        foreach (var text in texts)
        {
            if (this.Change(text.gameObject))
                list.Add(text.gameObject);
        }
    }

    private void ChangeText()
    {
        list.Clear();
        GameObject[] gameObjects = Selection.gameObjects;
        if (gameObjects == null || gameObjects.Length == 0)
        {
            Debug.LogError("No Select!!");
            return;
        }
        foreach (var go in gameObjects)
        {
            this.Check(go);
        }
        AssetDatabase.SaveAssets();
    }

    private void ChangeAllText()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/Game/UIs/Views" });
        int endIndex = guids.Length;
        if (endIndex < 1)
        {
            return;
        }
        float nextTime = 0;
        for (int i = 0; i < endIndex; i++)
        {
            var guid = guids[i];
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var obj = AssetDatabase.LoadAssetAtPath(path, typeof(GameObject)) as GameObject;
            this.Check(obj);
            if (nextTime <= Time.realtimeSinceStartup)
            {
                bool cancel = EditorUtility.DisplayCancelableProgressBar("searching", path, (float)i / endIndex);
                nextTime = Time.realtimeSinceStartup + 0.1f;
                if (cancel)
                {
                    break;
                }
            }
        }
        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
    }

    private bool Change(GameObject go)
    {
        var text = go.GetComponent<Text>();
        if (this.changeColor == 0)
        {
            if (text.color != this.oldColor)
                return false;
        }
        if (this.changeSize == 0)
        {
            if (this.oldSize != text.fontSize)
                return false;
        }
        if (this.changeFont == 0)
        {
            if (this.oldFont != text.font)
                return false;
        }
        if (this.changeColor == 0)
        {
            text.color = this.newColor;
        }
        if (this.changeFont == 0)
        {
            text.font = this.newFont;
        }
        if (this.changeSize == 0)
        {
            text.fontSize = this.newSize;
        }
        var shadow = go.GetComponent<Shadow>();
        switch (this.changeShadow)
        {
            case 0:
                if (null == shadow)
                {
                    shadow = go.AddComponent<Shadow>();
                }
                shadow.effectColor = this.shadowEffectColor;
                shadow.effectDistance = new Vector2(this.shadowEffectDistanceX, this.shadowEffectDistanceY);
                shadow.useGraphicAlpha = this.shadowUseAlpha;
                break;
            case 1:
                if (null != shadow)
                {
                    GameObject.DestroyImmediate(shadow);
                }
                break;
        }
        var outline = go.GetComponent<Outline>();
        switch (this.changeOutline)
        {
            case 0:
                if (null == outline)
                {
                    outline = go.AddComponent<Outline>();
                }
                outline.effectColor = this.outlineEffectColor;
                outline.effectDistance = new Vector2(this.outlineEffectDistanceX, this.outlineEffectDistanceY);
                outline.useGraphicAlpha = this.outlineUseAlpha;
                break;
            case 1:
                if (null != outline)
                {
                    GameObject.DestroyImmediate(outline);
                }
                break;
        }
        EditorUtility.SetDirty(go);
        return true;
    }
}
