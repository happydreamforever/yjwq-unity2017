using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Sky))]
public class SkyEditor : YYEditor
{

    void OnEnable()
    {
        layoutBegin();
        layoutProperty("SkyboxShader", "Shader");
        layoutBlank();
        layoutProperty("TextureSize", "纹理尺寸");
        layoutProperty("SkyGradient", "天空渐变");
        layoutProperty("Stretch", "天空拉伸");
        layoutBlank();
        layoutProperty("SunColor", "太阳颜色");
        layoutProperty("SunOffset", "太阳高度");
        layoutBlank();
        layoutProperty("MoonTex", "月亮纹理");
        layoutProperty("MoonRotX", "月亮旋转X");
        layoutProperty("MoonRotY", "月亮旋转Y");
        layoutProperty("MoonSize", "月亮尺寸");
        layoutProperty("MoonAlpha", "月亮亮度");
        layoutBlank();
        layoutProperty("SpaceTex", "夜空纹理");
        layoutProperty("SpaceRotX", "夜空旋转X");
        layoutProperty("SpaceRotY", "夜空旋转Y");
        layoutProperty("SpaceRotZ", "夜空旋转Z");
        layoutProperty("SpaceAlpha", "夜空亮度");
        layoutBlank();
        layoutProperty("Exposure", "曝光度");
        layoutEnd();
    }

}
