using UnityEngine;
using UnityEditor;

public static class ImporterUtils
{
    public static string ignoreImportedLabel = "IgnoreImportRule";
    public static string ImportedLabel = "imported";

    public static bool IsIgnoreImportRule(Object obj)
    {
        var labels = AssetDatabase.GetLabels(obj);
        foreach (var label in labels)
        {
            if (label == ignoreImportedLabel)
            {
                return true;
            }
        }

        return false;
    }

    public static bool CheckLabel(string assetPath)
    {
        return CheckLabel(AssetDatabase.LoadMainAssetAtPath(assetPath));
    }

    public static bool CheckLabel(Object obj)
    {
        var labels = AssetDatabase.GetLabels(obj);
        foreach (var label in labels)
        {
            if (label == ImportedLabel)
            {
                return true;
            }
        }

        return false;
    }

    public static void SetLabel(string assetPath)
    {
        SetLabel(AssetDatabase.LoadMainAssetAtPath(assetPath));
    }

    public static void SetLabel(Object obj)
    {
        if (obj == null)
        {
            return;
        }

        var labels = AssetDatabase.GetLabels(obj);
        var newLabels = new string[labels.Length + 1];
        bool hasLabel = false;

        for (int i = 0; i < labels.Length; ++i)
        {
            if (labels[i] == ImportedLabel)
            {
                hasLabel = true;
                break;
            }
            newLabels[i] = labels[i];
        }

        if (!hasLabel)
        {
            newLabels[labels.Length] = ImportedLabel;

            AssetDatabase.SetLabels(obj, newLabels);
            EditorUtility.SetDirty(obj);
        }
    }

    public static void ClearLabel(Object obj)
    {
        AssetDatabase.SetLabels(obj, new string[] { });
        EditorUtility.SetDirty(obj);
    }
}