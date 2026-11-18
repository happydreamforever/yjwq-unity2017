using Nirvana;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The description of Del.
/// </summary>
public sealed class DelStreamer : EditorWindow
{
    private UnityEngine.GameObject targetObj;

    [MenuItem("自定义工具/美术专用/移除流光")]
    public static void ShowDelStreamer()
    {
        EditorWindow window = EditorWindow.GetWindow(typeof(DelStreamer));
        window.titleContent = new GUIContent("DelStreamer");
    }


    private void OnGUI()
    {
        EditorGUILayout.Space();
        targetObj = EditorGUILayout.ObjectField("添加文件:", targetObj, typeof(UnityEngine.Object), true) as UnityEngine.GameObject;

        if (GUILayout.Button("DelStream"))
        {
            ProcessDel();
        }
    }

    private void ProcessDel()
    {
        if (null == this.targetObj)
        {
            return;
        }


        NirvanaRenderer nirvana_render = targetObj.GetComponentInChildren<NirvanaRenderer>();
        if (null == nirvana_render || nirvana_render.Materials.Length <= 0)
        {
            Debug.LogError("not exists NirvanaRenderer");
            return;
        }

        Renderer mesh_render = targetObj.GetComponentInChildren<Renderer>();
        if (null == mesh_render)
        {
            Debug.LogError("not exists Renderer");
            return;
        }

        Material material = nirvana_render.Materials[0];
        if (!material.IsKeywordEnabled("ENABLE_FLOW_ADD")
            && !material.IsKeywordEnabled("ENABLE_FLOW_MUL"))
        {
            Debug.LogError("not exists streamer");
            return;
        }

        string path = AssetDatabase.GetAssetPath(material.GetInstanceID());
        string new_path = path.Replace(".mat", "_1.mat");
        Material streamer_material = AssetDatabase.LoadAssetAtPath<Material>(new_path);
        if (null == streamer_material)
        {
            AssetDatabase.CopyAsset(path, new_path);
            streamer_material = AssetDatabase.LoadAssetAtPath<Material>(new_path);
        }

        material.DisableKeyword("ENABLE_FLOW_ADD");
        material.DisableKeyword("ENABLE_FLOW_MUL");
        material.EnableKeyword("_");
        material.SetTexture("_FlowTex", null);

        MaterialSwitcher switcher = targetObj.GetOrAddComponent<MaterialSwitcher>();
        switcher.ChangeRenderer(mesh_render);
        switcher.ChangeMaterial(0, material);
        switcher.ChangeMaterial(1, streamer_material);
    }
}
