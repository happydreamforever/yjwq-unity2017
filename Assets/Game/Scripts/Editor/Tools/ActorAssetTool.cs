using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEngine;
using Nirvana;

using UnityObject = UnityEngine.Object;

class ActorAssetTool : EditorWindow
{
    class AssetTemplateInfo
    {
        public AssetTemplateInfo(string handleFuncName, string materialPath)
        {
            HandleFuncName = handleFuncName;
            if (!string.IsNullOrEmpty(materialPath))
            {
                var path = "Assets/Game/Actors/MaterialTemplate/" + materialPath + ".mat";
                Material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (Material == null)
                {
                    Debug.LogError("Load Material failed: " + path);
                }
            }
        }

        public string HandleFuncName;
        public Material Material;
        public AnimatorOverrideController AnimatorOverrideCtrl;
    }

    private static string pathPrefix = "Assets/Game/Actors/";
    private static string monsterPrefix = pathPrefix + "Monster";
    private static string rolePrefix = pathPrefix + "Role";
    private static string mountPrefix = pathPrefix + "Mount";
    private static string NPCPrefix = pathPrefix + "NPC";
    private static string goddessPrefix = pathPrefix + "Goddess";
    private static string mingjiangPrefix = pathPrefix + "MingJiang";
    private static string pifengPrefix = pathPrefix + "Pifeng";

    private GameObject modelFBX;
    private GameObject animationFBX;
    private UnityObject animationSplitFile;

    private Dictionary<string, AssetTemplateInfo> assetTemplateDict = new Dictionary<string, AssetTemplateInfo>();

    [MenuItem("Tools/资源导入工具", false, 105)]
    public static void ShowWindow()
    {
        EditorWindow window = EditorWindow.GetWindow(typeof(ActorAssetTool), false, "资源导入工具");
        window.position = new Rect(Screen.width / 2, 400, 400, 300);
        window.minSize = new Vector2(150, 200);
    }

    private static string GetSafePath(string path)
    {
        return path.ToLower().Replace("\\", "/");
    }

    private void OnEnable()
    {
        Type t = typeof(ActorAssetTool);
        assetTemplateDict = new Dictionary<string, AssetTemplateInfo>
        {
            { GetSafePath(monsterPrefix), new AssetTemplateInfo("AutoAddMonsterComponent",  "Monster")},
            { GetSafePath(rolePrefix), new AssetTemplateInfo("AutoAddRoleComponent",  "Role")},
            { GetSafePath(mountPrefix), new AssetTemplateInfo("AutoAddMountComponent",  "Mount")},
            { GetSafePath(NPCPrefix), new AssetTemplateInfo("AutoAddNPCComponent",  "NPC")},
            { GetSafePath(goddessPrefix), new AssetTemplateInfo("AutoAddGoddessComponent",  "Goddess")},
            { GetSafePath(mingjiangPrefix), new AssetTemplateInfo("AutoAddMingJiangComponent",  "MingJiang")},
            { GetSafePath(pifengPrefix), new AssetTemplateInfo("AutoAddpifengComponent",  "PiFeng")},
        };
    }

    private void OnGUI()
    {
        // EditorGUI.BeginChangeCheck();

        modelFBX = EditorGUILayout.ObjectField("模型FBX文件: ", modelFBX, typeof(GameObject), false) as GameObject;
        animationFBX = EditorGUILayout.ObjectField("动画FBX文件: ", animationFBX, typeof(GameObject), false) as GameObject;
        animationSplitFile = EditorGUILayout.ObjectField("动画描述文件: ", animationSplitFile, typeof(UnityObject), false);

        if (modelFBX == null || animationFBX == null || animationSplitFile == null)
        {
            return;
        }

        GUILayout.Space(10);

        if (GUILayout.Button("导入资源"))
        {
            if (modelFBX == null || animationFBX == null)
            {
                ShowError("没有设置相应的FBX");
                return;
            }

            var modelFBXOriginPath = AssetDatabase.GetAssetPath(modelFBX);
            var animationFBXOriginPath = AssetDatabase.GetAssetPath(animationFBX);
            var animationSplitFileOriginPath = AssetDatabase.GetAssetPath(animationSplitFile);

            var dir = Path.GetDirectoryName(modelFBXOriginPath);
            if (dir != Path.GetDirectoryName(animationFBXOriginPath))
            {
                ShowError("模型FBX文件和动画FBX文件不在同个目录下");
                return;
            }
            dir = GetSafePath(dir);
            AssetTemplateInfo assetTemplateInfo = null;

            foreach (var path in assetTemplateDict.Keys)
            {
                if (dir.StartsWith(path))
                {
                    assetTemplateInfo = assetTemplateDict[path];
                    break;
                }
            }

            if (assetTemplateInfo == null)
            {
                ShowError("不能自动处理该目录下的资源");
                return;
            }

            var dirName = Path.GetFileName(dir);

            var modelFBXPath = Path.Combine(dir, dirName + "_body.FBX");
            var animationFBXPath = Path.Combine(dir, dirName + "_animation.FBX");
            var animationSplitFilePath = Path.Combine(dir, dirName + "_animation.split");

            AssetDatabase.MoveAsset(modelFBXOriginPath, modelFBXPath);
            AssetDatabase.MoveAsset(animationFBXOriginPath, animationFBXPath);
            AssetDatabase.MoveAsset(animationSplitFileOriginPath, animationSplitFilePath);

            AssetDatabase.Refresh();

            ModelImporter animationFBXImporter = AssetImporter.GetAtPath(animationFBXPath) as ModelImporter;
            animationFBXImporter.optimizeMesh = true;
            animationFBXImporter.isReadable = false;
            animationFBXImporter.meshCompression = ModelImporterMeshCompression.Off;
            animationFBXImporter.animationType = ModelImporterAnimationType.Generic;
            animationFBXImporter.importAnimation = true;
            animationFBXImporter.SaveAndReimport();

            animationFBXImporter = AssetImporter.GetAtPath(animationFBXPath) as ModelImporter;

            ModelImporter modelFBXImporter = AssetImporter.GetAtPath(modelFBXPath) as ModelImporter;
            modelFBXImporter.optimizeMesh = true;
            modelFBXImporter.isReadable = false;
            modelFBXImporter.meshCompression = ModelImporterMeshCompression.High;
            modelFBXImporter.animationType = ModelImporterAnimationType.Generic;
            modelFBXImporter.importAnimation = false;
            modelFBXImporter.sourceAvatar = animationFBXImporter.sourceAvatar;
            modelFBXImporter.SaveAndReimport();

            AssetDatabase.Refresh();

            modelFBX = AssetDatabase.LoadAssetAtPath<GameObject>(modelFBXPath);
            animationFBX = AssetDatabase.LoadAssetAtPath<GameObject>(animationFBXPath);
            animationSplitFile = AssetDatabase.LoadAssetAtPath<UnityObject> (animationSplitFilePath);

            var prefabPath = Path.Combine(dir, dirName + ".prefab").Replace("\\", "/");
            PrefabUtility.CreatePrefab(prefabPath, modelFBX);

            AddComponent(prefabPath, assetTemplateInfo);
        }

    }

    private void ShowError(string message)
    {
        EditorUtility.DisplayDialog("错误", message, "确定");
    }

    private void AddComponent(string prefabPath, AssetTemplateInfo assetTemplateInfo)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject go = Instantiate(asset);

        if (assetTemplateInfo.Material != null)
        {

            Material material = new Material(assetTemplateInfo.Material);
            var materialPath = Path.GetDirectoryName(prefabPath) + "/mat_" + Path.GetFileNameWithoutExtension(prefabPath) + ".mat";
            AssetDatabase.CreateAsset(material, materialPath);

            AssetDatabase.Refresh();
            material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);

            Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                renderer.sharedMaterial = material;
            }
        }

        Type t = typeof(ActorAssetTool);
        System.Reflection.MethodInfo methodInfo = t.GetMethod(assetTemplateInfo.HandleFuncName);
        methodInfo.Invoke(null, new GameObject[] { go });

        PrefabUtility.ReplacePrefab(go, asset);
        AssetDatabase.Refresh();

        DestroyImmediate(go);
    }

    public static bool checkPrefab(GameObject obj)
    {
        Debug.Log(PrefabUtility.GetPrefabType(obj));
        if (obj == null || (PrefabUtility.GetPrefabType(obj) != PrefabType.Prefab && PrefabUtility.GetPrefabType(obj) != PrefabType.PrefabInstance))
        {
            EditorUtility.DisplayDialog("错误", "只能自动给prefab添加控件", "确定");
            return false;
        }

        return true;
    }

    private static bool commonCheck(GameObject go, string prefix)
    {
        return true;
    }

    private static T addComponent<T>(GameObject obj) where T : Component
    {
        T component = obj.GetComponent<T>();
        if (component != null)
        {
            return component;
        }

        return obj.AddComponent<T>();
    }

    private static void addSimpleShadow(GameObject obj)
    {
        SimpleShadow simpleShadow = addComponent<SimpleShadow>(obj);
        simpleShadow.RawSetShadowMaterial(AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Actors/Shared/Shadow.mat"));
    }

    private static void addAnimatorOptimizerComponent(GameObject asset, string[] searchPatterns)
    {
        AnimatorOptimizer animatorOptimizer = addComponent<AnimatorOptimizer>(asset);
        animatorOptimizer.SearchPatterns = searchPatterns;
        animatorOptimizer.SearchExposed();
        animatorOptimizer.Optimize();
    }

    private static void addCollider(GameObject asset)
    {
        GameObject clickable = new GameObject("Clickable");
        clickable.AddComponent<CapsuleCollider>();
        clickable.AddComponent<Clickable>();

        Rigidbody rigidbody = clickable.AddComponent<Rigidbody>();
        rigidbody.isKinematic = true;

        var transform = clickable.transform;
        transform.SetParent(asset.transform);

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    private static void addCommonComponent(GameObject asset, string[] searchPatterns)
    {
        addAnimatorOptimizerComponent(asset, searchPatterns);

        addComponent<ClickableObject>(asset);
        addSimpleShadow(asset);

        addComponent<ActorBlinker>(asset);
        addComponent<ActorTriggers>(asset);
        addComponent<ActorController>(asset);

        addCollider(asset);
    }

    public static void AutoAddMonsterComponent(GameObject go)
    {
        if(!commonCheck(go, monsterPrefix))
        {
            return;
        }

        addCommonComponent(go, new string[] { "buff_*", "ui_*", "hurt_*" });

        ActorAttachment actorAttachment = addComponent<ActorAttachment>(go);
        actorAttachment.AutoPick();

        EditorUtility.SetDirty(go);
    }

    private static void addRoleComponent(GameObject go, string prefix)
    {
        if (!commonCheck(go, prefix))
        {
            return;
        }

        AnimatorOptimizer animatorOptimizer = addComponent<AnimatorOptimizer>(go);
        animatorOptimizer.SearchPatterns = new string[] { "buff_.*", "hurt_.*", "_.*point", "ui", "guadian" };
        animatorOptimizer.SearchExposed();
        animatorOptimizer.Optimize();

        ActorAttachment actorAttachment = addComponent<ActorAttachment>(go);
        actorAttachment.AutoPick();

        addComponent<ActorBlinker>(go);
        addComponent<ActorTriggers>(go);
        addComponent<ActorTimelineEvent>(go);
        addComponent<ActorController>(go);
        addComponent<ClickableObject>(go);
        addComponent<AnimatorEventDispatcher>(go);

        addCollider(go);

        addSimpleShadow(go);

        EditorUtility.SetDirty(go);
    }

    public static void AutoAddRoleComponent(GameObject go)
    {
        addRoleComponent(go, rolePrefix);
    }

    public static void AutoAddMountComponent(GameObject go)
    {
        if (!commonCheck(go, mountPrefix))
        {
            return;
        }

        addCommonComponent(go, new string[] { "mount_point", "guadian" });
        addComponent<LimitSceneEffects>(go);

        EditorUtility.SetDirty(go);
    }


    public static void AutoAddNPCComponent(GameObject go)
    {
        if (!commonCheck(go, NPCPrefix))
        {
            return;
        }

        addAnimatorOptimizerComponent(go, new string[] { "ui" });

        ActorAttachment actorAttachment = addComponent<ActorAttachment>(go);
        actorAttachment.AutoPick();

        addSimpleShadow(go);
        addComponent<ClickableObject>(go);
        addCollider(go);

        EditorUtility.SetDirty(go);
    }


    public static void AutoAddGoddessComponent(GameObject go)
    {
        if (!commonCheck(go, goddessPrefix))
        {
            return;
        }

        addCommonComponent(go, new string[] { "ui_*", "wing_point", "weapon_point", "effect_*", "texiao_guadian01", "ui" });

        ActorAttachment actorAttachment = addComponent<ActorAttachment>(go);
        actorAttachment.AutoPick();

        addComponent<AnimatorEventDispatcher>(go);
        addComponent<QualityControlActive>(go);

        EditorUtility.SetDirty(go);
    }

    public static void AutoAddMingJiangComponent(GameObject go)
    {
        addRoleComponent(go, pifengPrefix);
    }

    public static void AutoAddpifengComponent(GameObject go)
    {
        if (!commonCheck(go, pifengPrefix))
        {
            return;
        }

        addAnimatorOptimizerComponent(go, new string[] { "wing_point", "guadian_*" });
        addComponent<AttachObject>(go);
        addComponent<LimitSceneEffects>(go);

        EditorUtility.SetDirty(go);
    }
}
