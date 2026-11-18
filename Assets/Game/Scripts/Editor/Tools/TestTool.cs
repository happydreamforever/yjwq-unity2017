using UnityEngine;
using System.Collections;
using UnityEditor;

public class TestTool : Editor
{
	public static bool TestMode = false;
	[MenuItem("自定义工具/测试模式")]
	public static void SetTest()
	{
		TestMode = !TestMode;
		if (TestMode)
		{
			Debug.Log("测试模式开启");
		}
		else
		{
			Debug.Log("测试模式关闭");
		}
		string GMContent = string.Format("/cmd SetOpenTest {0}", TestMode);
		GameRoot.Instance.ExecuteGm(GMContent);
	}
}