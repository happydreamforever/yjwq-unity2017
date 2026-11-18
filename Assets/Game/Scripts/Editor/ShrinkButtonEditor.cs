using UnityEngine;
using UnityEditor;
using UnityEditorInternal;
using Nirvana.Editor;

[CustomEditor(typeof(ShrinkButton))]
public class ShrinkButtonEditor : Editor
{
    private SerializedProperty normalWidth;
    private SerializedProperty spaceing;
    private SerializedProperty changeTime;
    private SerializedProperty redPoint;
    private SerializedProperty transList;

    private ReorderableList transAssetList;

    public override void OnInspectorGUI()
    {
        this.serializedObject.Update();

        EditorGUILayout.PropertyField(normalWidth);
        EditorGUILayout.PropertyField(spaceing);
        EditorGUILayout.PropertyField(changeTime);
        EditorGUILayout.PropertyField(redPoint);
        this.transAssetList.DoLayoutList();

        this.serializedObject.ApplyModifiedProperties();
    }

    private void OnEnable()
    {
        // Access all properties.
        this.normalWidth = this.serializedObject.FindProperty("normalWidth");
        this.spaceing = this.serializedObject.FindProperty("spaceing");
        this.changeTime = this.serializedObject.FindProperty("changeTime");
        this.redPoint = this.serializedObject.FindProperty("redPoint");
        this.transList = this.serializedObject.FindProperty("transList");

        // Create list editor.
        this.transAssetList = new ReorderableList(
            this.serializedObject, this.transList);
        this.transAssetList.SetupListFoldable("transList:");
    }
}