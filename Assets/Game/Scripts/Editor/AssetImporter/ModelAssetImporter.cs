
using UnityEditor;
using UnityEngine;

class ModelAssetImporter : AssetPostprocessor
{
    private static string SceneEnviromentDir = "Assets/Game/Environments/";

    public void OnPostprocessModel(GameObject model)
    {
        Renderer[] renders = model.GetComponentsInChildren<Renderer>();
        if (null != renders)
        {
            foreach (var render in renders)
            {
                render.sharedMaterials = new Material[render.sharedMaterials.Length];
            }
        }

    }

    private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
    {
        foreach (var importedAsset in importedAssets)
        {
            ModelImporter model_importer = AssetImporter.GetAtPath(importedAsset) as ModelImporter;
            if (model_importer == null)
            {
                continue;
            }

            var obj = AssetDatabase.LoadMainAssetAtPath(importedAsset);
            if (null == obj)
            {
                continue;
            }

            if (ImporterUtils.IsIgnoreImportRule(obj))
            {
                continue;
            }

            ProcessGlobalScele(model_importer);
            ProcessIsReadable(model_importer);
            ProcessOptimizeMesh(model_importer);
            ProcessMeshCompression(model_importer);
            ProcessTangents(model_importer);
            ProcessMaterials(model_importer);
            ProcessCollider(model_importer);
        }
    }

    private static void ProcessGlobalScele(ModelImporter assetImporter)
    {
        assetImporter.globalScale = 1;
    }

    private static void ProcessIsReadable(ModelImporter assetImporter)
    {
        if (assetImporter.assetPath.StartsWith(SceneEnviromentDir))   // 开启isReadable
        {
            assetImporter.isReadable = true;
            return;
        }

        assetImporter.isReadable = false;
    }

    private static void ProcessOptimizeMesh(ModelImporter assetImporter)
    {
        assetImporter.optimizeMesh = true;
    }

    private static void ProcessMeshCompression(ModelImporter assetImporter)
    {
        if (assetImporter.meshCompression < ModelImporterMeshCompression.Medium)
        {
            assetImporter.meshCompression = ModelImporterMeshCompression.Medium;
        }
    }

    private static void ProcessTangents(ModelImporter assetImporter)
    {
        assetImporter.importTangents = ModelImporterTangents.None;
    }

    private static void ProcessMaterials(ModelImporter assetImporter)
    {
        assetImporter.importMaterials = false;
    }

    private static void ProcessCollider(ModelImporter assetImporter)
    {
        assetImporter.addCollider = false;
    }
}

