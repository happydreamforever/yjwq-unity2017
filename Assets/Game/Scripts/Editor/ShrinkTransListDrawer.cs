using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ShrinkTransList))]
public sealed class ShrinkTransListDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect rect, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(rect, label, property);

        var gameObj = property.FindPropertyRelative("gameObj");
        var move = property.FindPropertyRelative("move");
        var redPoint = property.FindPropertyRelative("redPoint");

        var rectLine = new Rect(
            rect.x,
            rect.y,
            rect.width,
            EditorGUIUtility.singleLineHeight);

        EditorGUI.PropertyField(rectLine, gameObj);

        rectLine.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(rectLine, move);

        rectLine.y += EditorGUIUtility.singleLineHeight;
        EditorGUI.PropertyField(rectLine, redPoint);

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(
    SerializedProperty property, GUIContent label)
    {
        return 4 * EditorGUIUtility.singleLineHeight;
    }
}
