using UnityEngine;
using UnityEditor;

public class TextureAssetImporter : AssetPostprocessor
{
    private static string GameDir = "Assets/Game";
    private static string UiDir = "Assets/Game/UIs";
    private static string ViewDir = "Assets/Game/UIs/Views";
    private static string IconsDir = "Assets/Game/UIs/Icons";
    private static string EffectUITexturesDir = "Assets/Game/Effects2/Textures/UI";
    private static string FontsDir = "Assets/Game/UIs/Fonts2";
    private static string CommonImagesDir = "Assets/Game/UIs/Images4";
    private static string MainUIImageDir = "Assets/Game/UIs/Views/Main/Images";
    private static string ActorsDir = "Assets/Game/Actors";

    private void OnPreprocessTexture()
    {
        TextureImporter textureImporter = (TextureImporter)assetImporter;
        if (HideFlags.NotEditable == textureImporter.hideFlags)
        {
            return;
        }

        if (ImporterUtils.CheckLabel(assetPath))
        {
            return;
        }

        ProcessTextureType(textureImporter);
        ProcessPackingTag(textureImporter);
        ProcessMipmap(textureImporter);
        ProcessReadable(textureImporter);
        ProcessFilterMode(textureImporter);
        ProcessCompression(textureImporter);
        ProcessPlatformTextureSetting(textureImporter);
    }

    void OnPostprocessTexture(Texture2D texture)
    {
        ImporterUtils.SetLabel(assetPath);
    }

    private void ProcessTextureType(TextureImporter textureImporter)
    {
        if (textureImporter.assetPath.StartsWith(ViewDir)
            || textureImporter.assetPath.StartsWith(IconsDir))
        {
            textureImporter.textureType = TextureImporterType.Sprite;
        }
    }

    private void ProcessPackingTag(TextureImporter textureImporter)
    {
        if (TextureImporterType.Sprite != textureImporter.textureType
            || textureImporter.assetPath.Contains("/nopack/")
            || textureImporter.assetPath.StartsWith(FontsDir))
        {
            textureImporter.spritePackingTag = string.Empty;
            return;
        }

        if (textureImporter.assetPath.StartsWith(CommonImagesDir))
        {
            textureImporter.spritePackingTag = "uis/images";
            return;
        }

        if (textureImporter.assetPath.StartsWith(MainUIImageDir))
        {
            textureImporter.spritePackingTag = "uis/views/main/images";
            return;
        }

        string pack_tag = textureImporter.assetPath.Replace(GameDir + "/", "").ToLower();
        pack_tag = pack_tag.Substring(0, pack_tag.LastIndexOf("/"));
        textureImporter.spritePackingTag = pack_tag;
    }

    private void ProcessMipmap(TextureImporter textureImporter)
    {
        if (textureImporter.assetPath.StartsWith(UiDir)
            || textureImporter.assetPath.StartsWith(EffectUITexturesDir))
        {
            textureImporter.mipmapEnabled = false;
        }
    }

    private void ProcessReadable(TextureImporter textureImporter)
    {
        textureImporter.isReadable = false;
    }

    private void ProcessFilterMode(TextureImporter textureImporter)
    {
        if (TextureImporterType.Sprite == textureImporter.textureType)
        {
            textureImporter.filterMode = FilterMode.Bilinear;
        }
    }

    private void ProcessCompression(TextureImporter textureImporter)
    {
        if (textureImporter.assetPath.StartsWith(FontsDir))
        {
            textureImporter.textureCompression = TextureImporterCompression.Uncompressed;
            return;
        }

        if (textureImporter.textureCompression < TextureImporterCompression.Compressed)
        {
            textureImporter.textureCompression = TextureImporterCompression.Compressed;
        }
    }

    private void ProcessPlatformTextureSetting(TextureImporter textureImporter)
    {
        if (textureImporter.assetPath.StartsWith(ViewDir)
            || textureImporter.assetPath.StartsWith(CommonImagesDir)
            || textureImporter.assetPath.StartsWith(FontsDir))
        {
            TextureImporterPlatformSettings settings = textureImporter.GetPlatformTextureSettings("iPhone");
            settings.overridden = true;
            settings.format = TextureImporterFormat.RGBA32;
            textureImporter.SetPlatformTextureSettings(settings);
        }

        if (textureImporter.assetPath.StartsWith(ActorsDir))
        {
            TextureImporterPlatformSettings settings = textureImporter.GetDefaultPlatformTextureSettings();
            settings.overridden = true;
            settings.maxTextureSize = 512;
            textureImporter.SetPlatformTextureSettings(settings);
        }
    }

}