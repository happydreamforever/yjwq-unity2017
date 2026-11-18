using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System;

public class AnimationAssetImporter : AssetPostprocessor
{
    public void OnPreprocessAnimation()
    {
        ModelImporter model_importer = (ModelImporter)assetImporter;
        if (HideFlags.NotEditable == model_importer.hideFlags)
        {
            return;
        }

        ProcessAutoAnimationClip(model_importer);
    }

    private void ProcessAutoAnimationClip(ModelImporter importer)
    {
        var fileDir = Path.GetDirectoryName(importer.assetPath);
        var fileName = Path.GetFileNameWithoutExtension(importer.assetPath);
        var filePath = Path.Combine(fileDir, fileName + ".split");
        if (!File.Exists(filePath))
        {
            return;
        }

        if (importer.importedTakeInfos.Length == 0)
        {
            return;
        }

        var takeName = importer.importedTakeInfos[0].name;
        using (var reader = File.OpenText(filePath))
        {
            var clipAnimations = new List<ModelImporterClipAnimation>();
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }

                var tokens = line.Split(
                    new char[] { ' ', '\t' },
                    StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length != 4)
                {
                    Debug.LogWarningFormat(
                        "The animation split file {0} format error: {1}",
                        fileName,
                        line);
                    continue;
                }

                var name = tokens[0];
                if (string.IsNullOrEmpty(name))
                {
                    Debug.LogWarningFormat(
                        "The animation split file {0} format error: {1}",
                        fileName,
                        line);
                    continue;
                }

                float start;
                if (!float.TryParse(tokens[1], out start))
                {
                    Debug.LogWarningFormat(
                        "The animation split file {0} format error: {1}",
                        fileName,
                        line);
                    continue;
                }

                float end;
                if (!float.TryParse(tokens[2], out end))
                {
                    Debug.LogWarningFormat(
                        "The animation split file {0} format error: {1}",
                        fileName,
                        line);
                    continue;
                }

                bool loop;
                if (!bool.TryParse(tokens[3], out loop))
                {
                    Debug.LogWarningFormat(
                        "The animation split file {0} format error: {1}",
                        fileName,
                        line);
                    continue;
                }

                var clip = new ModelImporterClipAnimation();
                clip.name = name;
                clip.firstFrame = start;
                clip.lastFrame = end;
                clip.loopTime = loop;
                clip.takeName = takeName;
                clipAnimations.Add(clip);
            }

            importer.clipAnimations = clipAnimations.ToArray();
        }
    }
}