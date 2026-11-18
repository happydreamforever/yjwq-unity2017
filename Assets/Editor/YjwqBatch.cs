using UnityEditor;

/// <summary>
/// Namespace-free batch entry points for YJWQ (ug14) builds on Unity 2017.4.
/// Unity 2017.4's -executeMethod does not resolve namespace-qualified class
/// names, so these forward to the game's own Build.DeployTool pipeline.
/// </summary>
public static class YjwqBatch
{
    public static void BuildWin64Release()
    {
        DeployTool.BuildReleaseWindowsExe();
    }

    public static void BuildWin64Dev()
    {
        DeployTool.BuildDevWindowsExe();
    }

    public static void BuildAndroidRelease()
    {
        DeployTool.BuildReleaseAndroidApk();
    }

    public static void BuildAndroidDev()
    {
        DeployTool.BuildDevAndroidApk();
    }
}
