using Nirvana;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AssetsCheck
{
    class UIEffectErrorBundleNameChecker : BaseChecker
    {
        public struct SearchItem
        {
            public string path;
            public GameObjectAttach gameObjectAttach;
            public GameObject gameObject;
            public string scenePath;
            public string actorPath;
        }

        // 指定要检查的特效文件夹
        private string[] checkDirs = {
                                        "Assets/Game",
                                    };

        private string[] oldBundleNames = { "effects2/prefab/ui_x_prefab",
                                            "effects2/prefab/ui_prefab",
                                            "effects2/prefab/ui/ui_jinglinminghun_prefab",
                                            "effects2/prefab/misc_prefab"};

        private string[] newBundleNames = { "effects2/prefab/ui_x/{0}_prefab",
                                            "effects2/prefab/ui/{0}_prefab",
                                            "effects2/prefab/ui/ui_jinglinminghun/{0}_prefab",
                                            "effects2/prefab/misc/{0}_prefab"};

        private Dictionary<AssetID, List<SearchItem>> gameobjectAttachsDic = new Dictionary<AssetID, List<SearchItem>>(); 

        override public string GetErrorDesc()
        {
            return string.Format("特效的AssetBundleName规则变了，请处理");
        }

        override protected void OnCheck()
        {
            CalcGameObjectAttachDic();

            foreach (var kv in gameobjectAttachsDic)
            {
                List<SearchItem> list = kv.Value;
                for (int i = 0; i < list.Count; i++)
                {
                    CheckItem item = new CheckItem();
                    item.asset = kv.Key.ToString();
                    item.ref_path = list[i].path;
                    this.outputList.Add(item);
                }
            }
        }

        private void CalcGameObjectAttachDic()
        {
            this.gameobjectAttachsDic.Clear();
            CheckGameObjectAttach();
            CheckSceneEffect();
            CheckActorController();
        }

        // 搜索GameObjectAttach
        private void CheckGameObjectAttach()
        {
            string[] guids = AssetDatabase.FindAssets("t:prefab", checkDirs);
            foreach (var guid in guids)
            {
                var asset_path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject gameobj = AssetDatabase.LoadAssetAtPath<GameObject>(asset_path);
                GameObjectAttach[] compontents = gameobj.GetComponentsInChildren<GameObjectAttach>(true);

                for (int i = 0; i < compontents.Length; i++)
                {
                    for (int j = 0; j < oldBundleNames.Length; j++)
                    {
                        if (compontents[i].Asset.BundleName == oldBundleNames[j])
                        {
                            List<SearchItem> list;
                            if (!gameobjectAttachsDic.TryGetValue(compontents[i].Asset, out list))
                            {
                                list = new List<SearchItem>();
                                gameobjectAttachsDic.Add(compontents[i].Asset, list);
                            }

                            SearchItem search_item = new SearchItem();
                            search_item.path = asset_path;
                            search_item.gameObjectAttach = compontents[i];
                            search_item.gameObject = gameobj;
                            list.Add(search_item);
                        }
                    }
                }
            }
        }

        // 搜索场景的SceneEffect
        private void CheckSceneEffect()
        {
            string[] guids = AssetDatabase.FindAssets("t:scene", checkDirs);
            foreach (var guid in guids)
            {
                var asset_path = AssetDatabase.GUIDToAssetPath(guid);
                Scene scene = EditorSceneManager.OpenScene(asset_path);
                GameObject[] root_objs = scene.GetRootGameObjects();
                for (int i = 0; i < root_objs.Length; i++)
                {
                    var compontents = root_objs[i].GetComponentsInChildren<SceneEffect>(true);
                    for (int j = 0; j < compontents.Length; j++)
                    {
                        for (int k = 0; k < oldBundleNames.Length; k++)
                        {
                            if (compontents[j].AssetID.BundleName == oldBundleNames[k])
                            {
                                List<SearchItem> list;
                                if (!gameobjectAttachsDic.TryGetValue(compontents[j].AssetID, out list))
                                {
                                    list = new List<SearchItem>();
                                    gameobjectAttachsDic.Add(compontents[j].AssetID, list);
                                }

                                SearchItem search_item = new SearchItem();
                                search_item.path = asset_path;
                                search_item.scenePath = asset_path;
                                list.Add(search_item);
                            }
                        }
                    }
                }

                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private void CheckActorController()
        {
            string[] guids = AssetDatabase.FindAssets("t:prefab", checkDirs);
            foreach (var guid in guids)
            {
                var asset_path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject gameobj = AssetDatabase.LoadAssetAtPath<GameObject>(asset_path);
                ActorController[] compontents = gameobj.GetComponentsInChildren<ActorController>(true);

                for (int i = 0; i < compontents.Length; i++)
                {
                    ActorController actor_col = compontents[i];
                    List<AssetID> asset_list = new List<AssetID>();
                    asset_list.Add(actor_col.beHurtEffecct);

                    var projectiles = actor_col.Projectiles;
                    for (int i1 = 0; i1 < projectiles.Length; i1++)
                    {
                        asset_list.Add(projectiles[i1].Projectile);
                    }

                    var hurts = actor_col.Hurts;
                    for (int i1 = 0; i1 < hurts.Length; i1++)
                    {
                        asset_list.Add(hurts[i1].HurtEffect);
                        asset_list.Add(hurts[i1].HitEffect);
                    }

                    foreach (var asset in asset_list)
                    {
                        for (int j = 0; j < oldBundleNames.Length; j++)
                        {
                            if (asset.BundleName == oldBundleNames[j])
                            {
                                List<SearchItem> list;
                                if (!gameobjectAttachsDic.TryGetValue(asset, out list))
                                {
                                    list = new List<SearchItem>();
                                    gameobjectAttachsDic.Add(asset, list);
                                }

                                SearchItem search_item = new SearchItem();
                                search_item.path = asset_path;
                                search_item.actorPath = asset_path;
                                search_item.gameObject = gameobj;
                                list.Add(search_item);
                            }
                        }
                    }
                }
            }
        }


        override protected void OnFix(string[] lines)
        {
            CalcGameObjectAttachDic();
            FixGameObjectAttach();
            FixSceneEffect();
            FixActorController();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

        }

        private void FixGameObjectAttach()
        {
            foreach (var kv in gameobjectAttachsDic)
            {
                List<SearchItem> list = kv.Value;
                for (int i = 0; i < list.Count; i++)
                {
                    SearchItem item = list[i];

                    if (null != item.gameObjectAttach)  // preafb
                    {
                        item.gameObjectAttach.Asset = this.GetNewAsset(item.gameObjectAttach.Asset);
                        PrefabUtility.ResetToPrefabState(item.gameObject);
                        PrefabUtility.SetPropertyModifications(item.gameObject, new PropertyModification[] { });
                    }
                }
            }
        }

        private void FixSceneEffect()
        {
            foreach (var kv in gameobjectAttachsDic)
            {
                List<SearchItem> list = kv.Value;
                for (int m = 0; m < list.Count; m++)
                {
                    SearchItem item = list[m];
                    if (string.IsNullOrEmpty(item.scenePath))
                    {
                        continue;
                    }

                    Scene scene = EditorSceneManager.OpenScene(item.scenePath);
                    GameObject[] root_objs = scene.GetRootGameObjects();
                    for (int i = 0; i < root_objs.Length; i++)
                    {
                        var compontents = root_objs[i].GetComponentsInChildren<SceneEffect>(true);
                        for (int j = 0; j < compontents.Length; j++)
                        {
                            compontents[j].AssetID = GetNewAsset(compontents[j].AssetID);
                        }
                    }

                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        private void FixActorController()
        {
            foreach (var kv in gameobjectAttachsDic)
            {
                List<SearchItem> list = kv.Value;
                for (int m = 0; m < list.Count; m++)
                {
                    SearchItem item = list[m];
                    if (string.IsNullOrEmpty(item.actorPath))
                    {
                        continue;
                    }

                    GameObject gameobj = AssetDatabase.LoadAssetAtPath<GameObject>(item.actorPath);
                    ActorController[] compontents = gameobj.GetComponentsInChildren<ActorController>(true);

                    for (int i = 0; i < compontents.Length; i++)
                    {
                        ActorController actor_col = compontents[i];
                        actor_col.beHurtEffecct = this.GetNewAsset(actor_col.beHurtEffecct);

                        var projectiles = actor_col.Projectiles;
                        for (int i1 = 0; i1 < projectiles.Length; i1++)
                        {
                            projectiles[i1].Projectile = this.GetNewAsset(projectiles[i1].Projectile);
                        }

                        var hurts = actor_col.Hurts;
                        for (int i1 = 0; i1 < hurts.Length; i1++)
                        {
                            hurts[i1].HurtEffect = this.GetNewAsset(hurts[i1].HurtEffect);
                            hurts[i1].HitEffect = this.GetNewAsset(hurts[i1].HitEffect);
                        }

                        PrefabUtility.ResetToPrefabState(item.gameObject);
                        PrefabUtility.SetPropertyModifications(item.gameObject, new PropertyModification[] { });
                    }
                }
            }
        }

        private AssetID GetNewAsset(AssetID oldAsset)
        {
            AssetID new_asset = oldAsset;
            string newBundleName = new_asset.BundleName;
            for (int j = 0; j < oldBundleNames.Length; j++)
            {
                if (new_asset.BundleName == oldBundleNames[j])
                {
                    newBundleName = string.Format(newBundleNames[j], new_asset.AssetName.ToLower().Replace(".prefab", ""));
                }
            }

            new_asset.BundleName = newBundleName;

            return new_asset;
        }


        struct CheckItem : ICheckItem
        {
            public string asset;
            public string ref_path;

            public string MainKey
            {
                get { return this.asset; }
            }

            public StringBuilder Output()
            {
                StringBuilder builder = new StringBuilder();
                builder.Append(string.Format("{0}   {1}", asset, ref_path));
                return builder;
            }
        }

    }
}
