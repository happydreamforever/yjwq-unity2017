using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Nirvana;

public class BatchChangeAniOpt : EditorWindow {
    [MenuItem("自定义工具/批量修改AnimatorOptimizer")]
    static void init()
    {
        BatchChangeAniOpt myWindow = (BatchChangeAniOpt)EditorWindow.GetWindow(typeof(BatchChangeAniOpt), false, "批量修改");//创建窗口
        myWindow.position = new Rect(new Vector2(795, 365), new Vector2(333, 240));
        myWindow.Show();//展示
    }

    GUIStyle fontStyle;

    Object target_directory;
    GameObject target;
    AnimatorOptimizer target_ani_opt;

    int batch_time = 0;
    List<string> batch_asset_list = new List<string>();
    bool cancel = false;

    void OnGUI()
    {
        EditorGUILayout.Space();
        
        target_directory = EditorGUILayout.ObjectField("源目录: ", target_directory, typeof(DefaultAsset), true) as DefaultAsset;
        target = EditorGUILayout.ObjectField("源物体: ", target, typeof(GameObject), true) as GameObject;

        EditorGUILayout.Space();
        fontStyle = new GUIStyle(GUI.skin.button);
        fontStyle.normal.textColor = Color.white;
        fontStyle.fontSize = 20;
        if (GUILayout.Button("批量修改", fontStyle))
        {
            if (target_directory == null || target == null)
            {
                return;
            }
            string path = AssetDatabase.GetAssetPath(target_directory);
            target_ani_opt = target.GetOrAddComponent<AnimatorOptimizer>();
            if (target_ani_opt == null)
            {
                return;
            }

            var assets = AssetDatabase.FindAssets("t:prefab", new string[] { path });
            batch_asset_list = new List<string>(assets);
        }

        //描述
        GUILayout.Space(10);
        fontStyle = new GUIStyle(GUI.skin.textArea);
        fontStyle.normal.textColor = Color.red;
        fontStyle.fontSize = 20;
        EditorGUILayout.LabelField("根据已修改过的原物体在对应的目录下批量修改。\n原物体必须得进行过正确的节点收起操作！！！", fontStyle);
    }

    void Update()
    {
        var count = batch_asset_list.Count;
        if (count <= 0)
        {
            return;
        }

        //手动点击取消，初始化列表，停止替换
        if (cancel)
        {
            batch_time = 0;
            EditorUtility.ClearProgressBar();
            batch_asset_list.Clear();
            AssetDatabase.SaveAssets();
            cancel = false;
            return;
        }

        //批量替换完毕
        if (batch_time >= count)
        {
            batch_time = 0;
            EditorUtility.ClearProgressBar();
            batch_asset_list.Clear();
            AssetDatabase.SaveAssets();
            return;
        }

        var guid = batch_asset_list[batch_time];
        ChangeAniOpt(guid);
        batch_time = batch_time + 1;
        cancel = EditorUtility.DisplayCancelableProgressBar("批量替换中", guid, (float)batch_time / count);
    }

    void ChangeAniOpt(string guid)
    {
        var path = AssetDatabase.GUIDToAssetPath(guid);
        var project_prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        //源物体不处理
        if (project_prefab.GetInstanceID() == target.GetInstanceID())
            return;

        //先加载到场景上
        var scene_prefab = PrefabUtility.InstantiatePrefab(project_prefab) as GameObject;
        var ani_opt = scene_prefab.GetComponent<AnimatorOptimizer>();
        if (ani_opt)
        {
            ani_opt.ExposedTransforms = (string[])target_ani_opt.ExposedTransforms.Clone();
            ani_opt.Deoptimize();
            ani_opt.Optimize();
            EditorUtility.SetDirty(ani_opt);

            //保存修改
            PrefabUtility.ReplacePrefab(scene_prefab, project_prefab);

            DestroyImmediate(scene_prefab);
        }
    }
}
