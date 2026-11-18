using UnityEngine;
using UnityEditor;

public class FpsProfiler : EditorWindow
{
    private FPSSampler fpsSamplder;
    private int sampleFps;

    [MenuItem("自定义工具/性能测试/FPS帧频", false, 110)]
    public static void ShowWindow()
    {
        EditorWindow window = EditorWindow.GetWindow(typeof(FpsProfiler));
        window.titleContent = new GUIContent("FpsProfiler");
    }

    private void OnGUI()
    {
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("在游戏启动后才能使用", MessageType.Info);
            return;
        }

        if (null == this.fpsSamplder)
        {
            GameObject obj = GameObject.Find("GameRoot/FpsSampler");
            if (null != obj)
            {
                this.fpsSamplder = obj.GetComponent<FPSSampler>();
                this.fpsSamplder.FPSEvent += (int fps) =>
                {
                    if (this.sampleFps != fps)
                    {
                        this.sampleFps = fps;
                        this.Repaint();
                    }
                };
            }
        }

        GUILayout.Label("帧频采样值：" + sampleFps);

        Application.targetFrameRate = EditorGUILayout.IntSlider("FrameRate: ", Application.targetFrameRate, 0, 60);

        if (GUILayout.Button("打开机器人窗口"))
        {
            GameRoot.Instance.ExecuteGm("/cmd count");
        }
    }
}