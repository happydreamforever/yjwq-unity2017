using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using Game;
using Nirvana;

public class ResetGameObjectAttach : EditorWindow {


    [MenuItem("自定义工具/重置GameObjectAttach")]
    public static void ShowWindow()
    {
        EditorWindow window = EditorWindow.GetWindow(typeof(ResetGameObjectAttach), false, "重置GameObjectAttach");
        window.position = new Rect(Screen.width / 2, 400, 400, 300);
        window.minSize = new Vector2(150, 200);
    }

    private Object File;

    private void OnGUI()
    {
        File = EditorGUILayout.ObjectField(File, typeof(Object), false);

        if (GUILayout.Button("Reset"))
        {
            ResetObject(File);
            AssetDatabase.SaveAssets();
        }
    }

    private void ResetObject(Object File)
    {
        string FilePath = AssetDatabase.GetAssetPath(File);
        if (File.GetType().ToString() == "UnityEditor.DefaultAsset")
        {
            string[] FildPaths = _GetFiles(FilePath);
            foreach (var path in FildPaths)
            {
                ResetComponent(path);
            }
        }
        else
        {
            ResetComponent(FilePath);
        }
    }

    private void ResetComponent(string FilePath)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FilePath);
        var attachComponentGos = prefab.GetComponentsInChildren<GameObjectAttach>();

        if (null == attachComponentGos) return;

        foreach (var go in attachComponentGos)
        {
            var component = go.GetComponent<GameObjectAttach>();
            var componentV = go.GetComponent<UIVariableBindAttach>();
            if (null != componentV)
            {
                DestroyImmediate(componentV, true);
            }
            string assetName = component.Asset.AssetName;
            string bundleName = component.Asset.BundleName;
            var newGo = go.GetOrAddComponent<GameObjectAttachNew>();
            newGo.BundleName = bundleName;
            newGo.AssetName = assetName;

            DestroyImmediate(component, true);

        }
    }

    private string[] _GetFiles(string path, string fileName = "", bool recursive = true)
    {
        List<string> withExtensions = new List<string>() { ".prefab" };

        var resultList = new List<string>();
        string[] files = Directory.GetFiles(path, "*.*", recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);

        foreach (var strPath in files)
        {
            if (withExtensions.Contains(Path.GetExtension(strPath)))
            {
                if (strPath.Contains(fileName))
                {
                    resultList.Add(strPath.Replace('\\', '/'));
                }
            }
        }
        return resultList.ToArray();
    }
}
