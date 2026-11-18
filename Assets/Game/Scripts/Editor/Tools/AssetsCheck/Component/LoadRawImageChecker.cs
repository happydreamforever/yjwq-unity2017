using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using Nirvana;
using System.IO;

namespace AssetsCheck
{
    class LoadRawImageChecker : BaseChecker
    {
        // 指定要检查的文件夹
        private string[] checkDirs = { "Assets/Game"};

        override protected void OnCheck()
        {
            string[] guids = AssetDatabase.FindAssets("t:prefab", checkDirs);
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject obj = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                LoadRawImage[] raw_images = obj.GetComponentsInChildren<LoadRawImage>(true);
                for (int i = 0; i < raw_images.Length; i++)
                {
                    if (raw_images[i].Asset.AssetName.IndexOf(".bytes") >= 0)
                    {
                        CheckItem item = new CheckItem();
                        item.asset = raw_images[i].Asset.ToString();
                        item.prefabPath = path;
                        this.outputList.Add(item);
                    }
                }
            }
        }

        override public string GetErrorDesc()
        {
            return string.Format("LoadRawImage不能再使用.bytes的方式");
        }

        override protected void OnFix(string[] lines)
        {
            string[] filters = { ".jpg", ".png" };
            Dictionary<string, string> guid_path_dic = new Dictionary<string, string>();
            for (int i = 0; i < filters.Length; i++)
            {
                string[] guides = AssetDatabase.FindAssets(filters[i], checkDirs);
                foreach (var guid in guides)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (Path.GetExtension(path) == ".bytes")
                    {
                        string old_path = Path.Combine(Application.dataPath, "../" + path);

                        string new_path = Path.Combine(Application.dataPath, 
                                                                        string.Format("Game/UIs/Rawimages/{0}", Path.GetFileNameWithoutExtension(old_path)));

                        if (File.Exists(new_path))
                        {
                            Debug.LogErrorFormat("已存在 {0", new_path);
                            return;
                        }

                        Debug.LogFormat("移动文件{0}===>{1}", old_path, new_path);
                        File.Move(old_path, new_path);
                        guid_path_dic.Add(guid, path.Replace(".bytes", ""));
                    }
                }
            }

            AssetDatabase.Refresh();

            Dictionary<string, string> guid_dic = new Dictionary<string, string>();
            foreach (var item in guid_path_dic)
            {
                string old_guid = item.Key;
                string new_guid = AssetDatabase.AssetPathToGUID(item.Value);
                guid_dic.Add(old_guid, new_guid);
            }

            string[] guids = AssetDatabase.FindAssets("t:prefab", checkDirs);
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject obj = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                LoadRawImage[] raw_images = obj.GetComponentsInChildren<LoadRawImage>(true);
                for (int i = 0; i < raw_images.Length; i++)
                {
                    string asset_name = raw_images[i].Asset.AssetName.Replace(".bytes", "");
                    string bundle_name = "uis/rawimages/" + asset_name;
                    bundle_name = bundle_name.Replace(".jpg", "");
                    bundle_name = bundle_name.Replace(".png", "");
                    bundle_name = bundle_name.ToLower();

                    AssetID new_asset = new AssetID(bundle_name, asset_name);
                    if (guid_dic.ContainsKey(raw_images[i].Asset.AssetGUID))
                    {
                        new_asset.AssetGUID = guid_dic[raw_images[i].Asset.AssetGUID];
                        raw_images[i].Asset = new_asset;

                        PrefabUtility.ResetToPrefabState(obj);
                        PrefabUtility.SetPropertyModifications(obj, new PropertyModification[] { });
                    }
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        struct CheckItem : ICheckItem
        {
            public string asset;
            public string prefabPath;

            public string MainKey
            {
                get { return string.Format("{0}", asset); }
            }

            public StringBuilder Output()
            {
                StringBuilder builder = new StringBuilder();
                builder.Append(this.asset);
                builder.Append(string.Format("      {0}", prefabPath));
                return builder;
            }
        }
    }
}
