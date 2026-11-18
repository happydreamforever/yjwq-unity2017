using Nirvana.Editor;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using System.Text.RegularExpressions;
using System.Collections.Generic;

/// <summary>
/// The editor for <see cref="ActorTriggerAsset"/>
/// </summary>
[CustomEditor(typeof(ActorTriggerEffectAsset))]
public class ActorTriggerEffectAssetEditor : Editor
{
    private SerializedProperty effects;
    private ReorderableList effectList;

    private SerializedProperty fovs;
    private ReorderableList fovList;

    private List<ActorTriggers> list = new List<ActorTriggers>();

    /// <inheritdoc/>
    public override void OnInspectorGUI()
    {
        if (GUILayout.Button("ChangeEffect"))
        {
            this.AutoAddPrefab();
            this.ChangeEffect();
            AssetDatabase.SaveAssets();
        }
        if (GUILayout.Button("ChangeFOV"))
        {
            this.AutoAddPrefab();
            this.ChangeFOV();
            AssetDatabase.SaveAssets();
        }
        this.serializedObject.Update();
        this.effectList.DoLayoutList();
        this.fovList.DoLayoutList();
        this.serializedObject.ApplyModifiedProperties();
    }

    private void ChangeEffect()
    {
        ActorTriggerEffectAsset asset = target as ActorTriggerEffectAsset;
        foreach(var actorTrigger in list)
        {
            this.CheckEffect(actorTrigger, asset);
        }
    }

    private void CheckEffect(ActorTriggers actorTrigger, ActorTriggerEffectAsset asset)
    {
        if (null != actorTrigger)
        {
            actorTrigger.Effects = new ActorTriggerEffect[asset.effects.Length];
            for (int i = 0; i < asset.effects.Length; ++i)
            {
                var effect = asset.effects[i];
                Transform node = null;
                if (null != effect.ReferenceNode)
                {
                    node = actorTrigger.transform.Find(effect.ReferenceNode.name);
                    if (null != node)
                    {
                        effect.ReferenceNode = node;
                    }
                }
                actorTrigger.Effects[i] = new ActorTriggerEffect();
                actorTrigger.Effects[i].SetData(effect, node);
            }
            PrefabUtility.ResetToPrefabState(actorTrigger.gameObject);
            PrefabUtility.SetPropertyModifications(actorTrigger.gameObject, new PropertyModification[] { });
        }
    }

    private void ChangeFOV()
    {
        ActorTriggerEffectAsset asset = target as ActorTriggerEffectAsset;
        foreach (var actorTrigger in list)
        {
            this.CheckFOV(actorTrigger, asset);
        }
    }

    private void CheckFOV(ActorTriggers actorTrigger, ActorTriggerEffectAsset asset)
    {
        if (null != actorTrigger)
        {
            actorTrigger.CameraFOVs = asset.fovs;

            PrefabUtility.ResetToPrefabState(actorTrigger.gameObject);
            PrefabUtility.SetPropertyModifications(actorTrigger.gameObject, new PropertyModification[] { });
        }
    }

    private void OnEnable()
    {
        if (this.target == null)
        {
            return;
        }

        // Effects
        this.effects = this.serializedObject.FindProperty("effects");
        this.effectList = new ReorderableList(
            this.serializedObject, this.effects);
        this.effectList.SetupListFoldable("Effects:");

        // FOV
        this.fovs = this.serializedObject.FindProperty("fovs");
        this.fovList = new ReorderableList(
            this.serializedObject, this.fovs);
        this.fovList.SetupListFoldable("FOV:");
    }

    private void AutoAddPrefab()
    {
        var path = AssetDatabase.GetAssetPath(this.target.GetInstanceID());
        var newPath = Regex.Replace(path, "/[0-9]*Shared.*$", "");
        Search(newPath);
    }

    void Search(string prefabPath)
    {
        string[] guids = AssetDatabase.FindAssets("t:GameObject", new string[] { prefabPath });
        int endIndex = guids.Length;
        if (endIndex < 1)
        {
            return;
        }

        ActorTriggerEffectAsset asset = target as ActorTriggerEffectAsset;

        float nextTime = 0;
        for (int i = 0; i < endIndex; i++)
        {
            var guid = guids[i];
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var go = AssetDatabase.LoadAssetAtPath(path, typeof(GameObject)) as GameObject;

            var actortrigger = go.GetComponent<ActorTriggers>();
            if (actortrigger)
            {
                list.Add(actortrigger);
            }

            if (nextTime <= Time.realtimeSinceStartup)
            {
                bool cancel = EditorUtility.DisplayCancelableProgressBar("查找中", path, (float)i / endIndex);
                nextTime = Time.realtimeSinceStartup + 0.1f;
                if (cancel)
                {
                    break;
                }
            }
        }
        EditorUtility.ClearProgressBar();
    }
}
