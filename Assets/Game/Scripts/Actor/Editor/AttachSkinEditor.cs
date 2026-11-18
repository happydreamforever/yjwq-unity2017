using UnityEditor;
using UnityEngine;
using UnityEngine.Assertions;

/// <summary>
/// The editor for <see cref="ActorAttachment"/>
/// </summary>
[CustomEditor(typeof(Game.AttachSkin))]
public class AttachSkinEditor : Editor
{
    private SerializedProperty rootBone;
    private SerializedProperty attachPrefab;
    private SerializedProperty headBone;
    private SerializedProperty isCG;
    private SerializedProperty attachRootBone;

    private GameObject weapon;

    private void OnEnable()
    {
        this.rootBone = this.serializedObject.FindProperty("rootBone");
        this.attachPrefab = this.serializedObject.FindProperty("attachPrefab");
        this.headBone = this.serializedObject.FindProperty("headBone");
        this.isCG = this.serializedObject.FindProperty("isCG");
        this.attachRootBone = this.serializedObject.FindProperty("attachRootBone");
    }
    public override void OnInspectorGUI()
    {
        var attach = (Game.AttachSkin)this.target;

        this.serializedObject.Update();
        EditorGUILayout.PropertyField(this.rootBone, new GUIContent("RootBone:"));
        EditorGUILayout.PropertyField(this.attachPrefab, new GUIContent("AttachPrefab:"));
        EditorGUILayout.PropertyField(this.headBone, new GUIContent("HeadBone:"));
        EditorGUILayout.PropertyField(this.isCG, new GUIContent("IsCG:"));
        if(this.isCG.boolValue)
        {
            GUILayout.BeginHorizontal(EditorStyles.inspectorDefaultMargins);
            EditorGUILayout.PropertyField(this.attachRootBone, new GUIContent("AttachRootBone:"));
            GUILayout.EndHorizontal();
        }

        //自动拾取
        if (this.rootBone.objectReferenceValue == null)
        {
            this.rootBone.objectReferenceValue = attach.transform;
        }
        if (this.headBone.objectReferenceValue == null)
        {
            this.headBone.objectReferenceValue = attach.transform.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head");
        }

        this.serializedObject.ApplyModifiedProperties();
        if (Application.isPlaying)
        {
            var attachSkin = this.target as Game.AttachSkin;
            if (null == this.weapon)
            {
                if (GUILayout.Button("装备武器"))
                {
                    this.ShowTestWeapon(attachSkin);
                }
            }
            else
            {
                if (GUILayout.Button("卸下武器"))
                {
                    this.HideTestWeapon(attachSkin);
                }
            }
        }
    }

    private void ShowTestWeapon(Game.AttachSkin attachSkin)
    {
        Assert.IsTrue(Application.isPlaying);
        if (null != attachSkin.AttachPrefab)
        {
            this.weapon = GameObject.Instantiate(attachSkin.AttachPrefab);
            attachSkin.AttachMesh(this.weapon);
        }
    }

    private void HideTestWeapon(Game.AttachSkin attachSkin)
    {
        Assert.IsTrue(Application.isPlaying);
        attachSkin.ClearMeshes(this.weapon);
        GameObject.Destroy(this.weapon);
        this.weapon = null;
    }
}
