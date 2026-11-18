using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using Nirvana;

public static class AssetBundleNameRecord
{
    [MenuItem("Assets/Tools/BundleHelper/AssetBundleRecord", false, 135)]
    public static void Process()
    {
        List<string> strList = new List<string>();
        var bundleNames = AssetDatabase.GetAllAssetBundleNames();
        foreach (var bundleName in bundleNames)
        {
            var assetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);
            foreach (var assetPath in assetPaths)
            {
                strList.Add(string.Format("{0}/{1}", bundleName, Path.GetFileName(assetPath)));
                strList.Add(assetPath);
            }
        }

        File.WriteAllLines("Assets/AssetBundleRecord.txt", strList.ToArray());
    }

    public static bool CheckAssetID(Dictionary<string, string> bundleMap, ref AssetID assetID)
    {

        var bundlePath = string.Format("{0}/{1}", assetID.BundleName, Path.GetFileNameWithoutExtension(assetID.AssetName)).ToLower();
        string assetPath = string.Empty;
        bundleMap.TryGetValue(bundlePath, out assetPath);

        if (!string.IsNullOrEmpty(assetPath))
        {
            var newBundleName = AssetBundleMarkRule.GetAssetBundleName(assetPath);
            if (newBundleName != assetID.BundleName)
            {
                assetID = new AssetID(newBundleName, assetID.AssetName);
                return true;
            }

            return false;
        }

        return false;
    }

    [MenuItem("Assets/Tools/BundleHelper/AutoFixBundleName")]
    public static void AutoFixBundleName()
    {
        Dictionary<string, string> bundleMap = new Dictionary<string, string>();

        var allLines = File.ReadAllLines("Assets/AssetBundleRecord.txt");
        for (int i = 0; i < allLines.Length; i+=2)
        {
            var bundlePath = allLines[i].ToLower();
            var assetPath = allLines[i + 1];

            bundlePath = Path.GetDirectoryName(bundlePath) + "/" + Path.GetFileNameWithoutExtension(bundlePath);

            if (!bundleMap.ContainsKey(bundlePath))
            {
                bundleMap.Add(bundlePath, assetPath);
            }
        }

        var dir = AssetDatabase.GetAssetPath(Selection.activeObject);

        var allPrefabUUIDs = AssetDatabase.FindAssets("t:prefab", new string[] { dir });
        int count = 0;
        foreach (var prefabUUID in allPrefabUUIDs)
        {
            var prefabPath = AssetDatabase.GUIDToAssetPath(prefabUUID);
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            EditorUtility.DisplayProgressBar("AutoFixAssetID", string.Format("{0}/{1} {2}", count, allPrefabUUIDs.Length, prefabPath), count / (float)allPrefabUUIDs.Length);
            count++;

            bool flag = false;

            var uiVariableTables = asset.GetComponentsInChildren<UIVariableTable>(true);

            foreach (var uiVariableTable in uiVariableTables)
            {
                foreach (var uiVariable in uiVariableTable.Variables)
                {
                    if (uiVariable.Type == UIVariableType.Asset)
                    {
                        AssetID assetID = uiVariable.GetAsset();
                        if (CheckAssetID(bundleMap, ref assetID))
                        {
                            uiVariable.SetAsset(assetID);
                            flag = true;
                        }
                    }
                }
            }

            var gameObjAttaches = asset.GetComponentsInChildren<GameObjectAttach>(true);
            foreach (var component in gameObjAttaches)
            {
                AssetID assetID = component.Asset;
                if (CheckAssetID(bundleMap, ref assetID))
                {
                    component.Asset = assetID;
                    flag = true;
                }
            }

            var actorTriggers = asset.GetComponentsInChildren<ActorTriggers>(true);
            foreach (var actorTrigger in actorTriggers)
            {
                foreach(var actorEffect in actorTrigger.Effects)
                {
                    var assetID = actorEffect.EffectAsset;
                    if (CheckAssetID(bundleMap, ref assetID))
                    {
                        flag = true;
                        actorEffect.EffectAsset = assetID;
                    }
                }

                foreach (var sound in actorTrigger.Sounds)
                {
                    var assetID = sound.AudioAsset;
                    if (CheckAssetID(bundleMap, ref assetID))
                    {
                        flag = true;
                        sound.AudioAsset = assetID;
                    }
                }

                foreach (var footstep in actorTrigger.FootSteps)
                {
                    var assetID = footstep.AudioAsset;
                    if (CheckAssetID(bundleMap, ref assetID))
                    {
                        flag = true;
                        footstep.AudioAsset = assetID;
                    }
                }
            }

            var actorAttachEffects = asset.GetComponentsInChildren<ActorAttachEffect>(true);
            foreach (var actorAttachEffect in actorAttachEffects)
            {
                var assetID = actorAttachEffect.EffectAsset;
                if (CheckAssetID(bundleMap, ref assetID))
                {
                    flag = true;
                    actorAttachEffect.EffectAsset = assetID;
                }
            }

            var actorAttachMents = asset.GetComponentsInChildren<ActorAttachment>(true);
            foreach (var actorAttachMent in actorAttachMents)
            {
                var testWeapon = actorAttachMent.TestWeapon;
                if (CheckAssetID(bundleMap, ref testWeapon))
                {
                    flag = true;
                    actorAttachMent.TestWeapon = testWeapon;
                }

                var testWeapon2 = actorAttachMent.TestWeapon2;
                if (CheckAssetID(bundleMap, ref testWeapon2))
                {
                    flag = true;
                    actorAttachMent.TestWeapon2 = testWeapon2;
                }

                var testMount = actorAttachMent.TestMount;
                if (CheckAssetID(bundleMap, ref testMount))
                {
                    flag = true;
                    actorAttachMent.TestMount = testMount;
                }

                var testWing = actorAttachMent.TestWing;
                if (CheckAssetID(bundleMap, ref testWing))
                {
                    flag = true;
                    actorAttachMent.TestWing = testWing;
                }
            }

            var actorControllers = asset.GetComponentsInChildren<ActorController>(true);
            foreach (var actController in actorControllers)
            {
                AssetID assetID = actController.beHurtEffecct;
                if (CheckAssetID(bundleMap, ref assetID))
                {
                    actController.beHurtEffecct = assetID;
                    flag = true;
                }

                for (int i = 0; i < actController.Projectiles.Length; ++i)
                {
                    var projectile = actController.Projectiles[i];
                    AssetID projectileAssetID = projectile.Projectile;
                    if (CheckAssetID(bundleMap, ref projectileAssetID))
                    {
                        flag = true;
                        projectile.Projectile = projectileAssetID;
                    }
                }

                for (int i = 0; i < actController.Hurts.Length; ++i)
                {
                    var hurt = actController.Hurts[i];
                    AssetID hurtAssetID = hurt.HurtEffect;
                    if (CheckAssetID(bundleMap, ref hurtAssetID))
                    {
                        flag = true;
                        hurt.HurtEffect = hurtAssetID;
                    }
                }
            }

            if (flag)
            {
                GameObject go = GameObject.Instantiate(asset);
                PrefabUtility.ReplacePrefab(go, asset, ReplacePrefabOptions.ReplaceNameBased);
                GameObject.DestroyImmediate(go);
            }
        }

        EditorUtility.ClearProgressBar();
    }


}