using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Nirvana;
using System.IO;

public class ChangeRawImage : BaseEditorWindow
{
    private List<GameObject> list = new List<GameObject>();
    private Vector2 scrollerPos = new Vector2();
    private Texture oldImage;
    private Texture newImage;
    private bool needChangeSprite = false;
    private Vector2 imageSize = new Vector2();
    private bool changeSize = true;
    private Object selectObj;
    private AssetID oldAssetId;
    private AssetID newAssetId;

    [MenuItem("自定义工具/换UI工具/替换RawImage")]

    private static void ShowWindow()
    {
        EditorWindow.GetWindow<ChangeRawImage>(false, "替换RawImage");
    }

    private void OnGUI()
    {
        OldImage = EditorGUILayout.ObjectField("OldImage: ", OldImage, typeof(Texture), true) as Texture;
        NeedChangeSprite = EditorGUILayout.ToggleLeft("NeedChangeImage: ", NeedChangeSprite);
        if (NeedChangeSprite)
        {
            NewImage = EditorGUILayout.ObjectField("NewImage: ", NewImage, typeof(Texture), true) as Texture;
        }
        changeSize = EditorGUILayout.ToggleLeft("ChangeSize: ", changeSize);
        if (!changeSize)
            GUI.enabled = false;
        imageSize = EditorGUILayout.Vector2Field("ImageSize: ", imageSize);
        GUI.enabled = true;
        GUILayout.Space(10);
        if (GUILayout.Button("ChangeAll"))
        {
            if (CheckSetting())
                ChangeAll();
        }

        scrollerPos = EditorGUILayout.BeginScrollView(scrollerPos);
        for (int i = 0; i < list.Count; ++i)
        {
            var obj = list[i];
            if (null == obj)
            {
                list.Remove(obj);
                break;
            }
            var style = EditorStyles.textField;
            if (obj == this.selectObj)
                style = EditorStyles.whiteLabel;
            if (GUILayout.Button(obj.name, style))
            {
                this.selectObj = obj;
                PingObj(obj);
            }
        }
        EditorGUILayout.EndScrollView();
    }

    public void ChangeAll()
    {
        if (null != list)
            list.Clear();
        SearchAll();
        AssetDatabase.SaveAssets();
    }

    private bool CheckSetting()
    {
        if (null == oldImage)
        {
            this.ShowNotification(new GUIContent("OldImage为空"));
            return false;
        }
        if (needChangeSprite && null == newImage)
        {
            this.ShowNotification(new GUIContent("NewImage为空"));
            return false;
        }
        return true;
    }

    private void SearchAll()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new string[] { "Assets/Game/UIs/Views" });
        int endIndex = guids.Length;
        if (endIndex < 1)
        {
            return;
        }
        float nextTime = 0;
        for (int i = 0; i < endIndex; i++)
        {
            var guid = guids[i];
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var obj = AssetDatabase.LoadAssetAtPath(path, typeof(GameObject)) as GameObject;
            this.Check(obj);
            if (nextTime <= Time.realtimeSinceStartup)
            {
                bool cancel = EditorUtility.DisplayCancelableProgressBar("替换中", path, (float)i / endIndex);
                nextTime = Time.realtimeSinceStartup + 0.1f;
                if (cancel)
                {
                    break;
                }
            }
        }
        EditorUtility.ClearProgressBar();
    }

    private void Check(GameObject obj)
    {
        var rawImages = obj.GetComponentsInChildren<LoadRawImage>(true);
        for (int i = 0; i < rawImages.Length; ++i)
        {
            var rawImage = rawImages[i];
            if (rawImage.Asset.AssetName == string.Empty)
                continue;
            if (rawImage.Asset.AssetName == this.oldAssetId.AssetName && rawImage.Asset.BundleName == this.oldAssetId.BundleName)
            {
                if (needChangeSprite)
                {
                    rawImage.Asset = newAssetId;
                }
                if (changeSize)
                {
                    rawImage.GetComponent<RectTransform>().sizeDelta = imageSize;
                }
                PrefabUtility.ResetToPrefabState(rawImage.gameObject);
                PrefabUtility.SetPropertyModifications(rawImage.gameObject, new PropertyModification[] { });
                list.Add(rawImage.gameObject);
            }
        }
    }

    private void UpdateImageSize()
    {
        if (needChangeSprite)
        {
            if (null != newImage)
            {
                imageSize = new Vector2(newImage.width, newImage.height);
            }
        }
        else
        {
            if (null != oldImage)
            {
                imageSize = new Vector2(oldImage.width, oldImage.height);
            }
        }
    }

    private Texture OldImage
    {
        set
        {
            if (oldImage != value)
            {
                oldImage = value;
                UpdateImageSize();
                var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(oldImage));
                var fullName = Path.GetFileName(AssetDatabase.GetAssetPath(oldImage));
                this.oldAssetId = new AssetID(importer.assetBundleName, fullName);
            }
        }
        get
        {
            return oldImage;
        }
    }

    private Texture NewImage
    {
        set
        {
            if (newImage != value)
            {
                newImage = value;
                UpdateImageSize();
                var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(newImage));
                var fullName = Path.GetFileName(AssetDatabase.GetAssetPath(newImage));
                this.newAssetId = new AssetID(importer.assetBundleName, fullName);
            }
        }
        get
        {
            return newImage;
        }
    }

    private bool NeedChangeSprite
    {
        get
        {
            return needChangeSprite;
        }
        set
        {
            if (needChangeSprite != value)
            {
                needChangeSprite = value;
                UpdateImageSize();
            }
        }
    }
}
