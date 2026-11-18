using UnityEngine;
using UnityEditor;
using Nirvana.Editor;

namespace BatchAssets
{
    public class BatchMakeFont
    {
        private static string[] checkDirs = { "Assets/Game/UIs/Fonts2" };

        [MenuItem("自定义工具/资源批量处理/制作字体")]
        private static void Make()
        {
            string[] guids = AssetDatabase.FindAssets("t:fontmaker", checkDirs);

            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith("FontMaker.asset"))
                {
                    FontMaker maker = AssetDatabase.LoadAssetAtPath<FontMaker>(path);
                    maker.Build();
                }
            }
        }
    }
}
