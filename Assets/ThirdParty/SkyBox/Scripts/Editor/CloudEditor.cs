using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Cloud))]
public class CloudEditor : Editor
{

    private SerializedObject _serObj;
    private SerializedProperty _skyDome;
    private SerializedProperty _cloudShader;
    private SerializedProperty _cloudTexture;
    private SerializedProperty _cloudTextureTiling;
    private SerializedProperty _alphaSaturation;
    private SerializedProperty _rotateSpeed;
    private SerializedProperty _skyColor;
    private SerializedProperty _lightEnabled;
    private SerializedProperty _lightColor;
    private SerializedProperty _lightStep;
    private SerializedProperty _lightStrength;
    private SerializedProperty _lightTransform;

    void OnEnable()
    {
        _serObj = new SerializedObject(target);

        _skyDome = _serObj.FindProperty("SkyDome");
        _cloudShader = _serObj.FindProperty("CloudShader");
        _cloudTexture = _serObj.FindProperty("CloudTexture");
        _cloudTextureTiling = _serObj.FindProperty("CloudTextureTiling");

        _alphaSaturation = _serObj.FindProperty("AlphaSaturation");
        _rotateSpeed = _serObj.FindProperty("RotateSpeed");
        _skyColor = _serObj.FindProperty("SkyColor");

        _lightEnabled = _serObj.FindProperty("EnableLightColor");
        _lightColor = _serObj.FindProperty("LightColor");
        _lightStep = _serObj.FindProperty("LightStep");
        _lightStrength = _serObj.FindProperty("LightStrength");
        _lightTransform = _serObj.FindProperty("LightTransform");
    }

    public override void OnInspectorGUI()
    {
        Cloud dc = target as Cloud;
        _serObj.Update();

        EditorGUILayout.PropertyField(_skyDome, new GUIContent("天空盒模型"));
        EditorGUILayout.PropertyField(_cloudShader, new GUIContent("Shader"));
        EditorGUILayout.PropertyField(_cloudTexture, new GUIContent("云彩纹理"));
        EditorGUILayout.PropertyField(_cloudTextureTiling, new GUIContent("纹理循环"));
        EditorGUILayout.Separator();

        EditorGUILayout.PropertyField(_alphaSaturation, new GUIContent("浓度"));
        EditorGUILayout.PropertyField(_rotateSpeed, new GUIContent("旋转速率"));
        EditorGUILayout.PropertyField(_skyColor, new GUIContent("天空颜色"));
        EditorGUILayout.Separator();

        EditorGUILayout.PropertyField(_lightEnabled, new GUIContent("使用光源"));
        if (dc.EnableLightColor)
        {
            EditorGUILayout.PropertyField(_lightTransform, new GUIContent("光源物体"));
            EditorGUILayout.PropertyField(_lightColor, new GUIContent("光源颜色"));
            EditorGUILayout.PropertyField(_lightStep, new GUIContent("光源穿透步长"));
            EditorGUILayout.PropertyField(_lightStrength, new GUIContent("光源穿透力"));
        }
        EditorGUILayout.Separator();

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.PrefixLabel("绘制Layer");
        EditorGUI.BeginChangeCheck();
        int layer = EditorGUILayout.LayerField(dc.DrawLayer);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(dc, "Inspector");
            dc.DrawLayer = layer;
        }
        EditorGUILayout.EndHorizontal();

        _serObj.ApplyModifiedProperties();
    }

}