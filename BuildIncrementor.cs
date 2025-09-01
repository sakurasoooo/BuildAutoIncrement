using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class BuildIncrementor : IPreprocessBuildWithReport
{
    public int callbackOrder => 1;
    private const string BuildAssetPath = "Assets/Resources/Build.asset";
    public void OnPreprocessBuild(BuildReport report)
    {
        BuildScriptableObject buildScriptableObject = AssetDatabase.LoadAssetAtPath<BuildScriptableObject>(BuildAssetPath);

        // 如果 asset 文件不存在 (例如第一次构建)，则创建一个新的实例
        if (buildScriptableObject == null)
        {
            buildScriptableObject = ScriptableObject.CreateInstance<BuildScriptableObject>();
            // 确保 Resources 文件夹存在
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }
            // 创建 asset 文件以便后续使用
            AssetDatabase.CreateAsset(buildScriptableObject, BuildAssetPath);
        }

        switch(report.summary.platform)
        {
            case BuildTarget.StandaloneWindows64:
            case BuildTarget.StandaloneLinux64:
            case BuildTarget.StandaloneWindows:
            case BuildTarget.StandaloneOSX:
                PlayerSettings.macOS.buildNumber = IncrementBuildNumber(PlayerSettings.macOS.buildNumber);
                buildScriptableObject.BuildNumber = PlayerSettings.macOS.buildNumber;
                break;
            case BuildTarget.iOS:
                PlayerSettings.iOS.buildNumber = IncrementBuildNumber(PlayerSettings.iOS.buildNumber);
                buildScriptableObject.BuildNumber = PlayerSettings.iOS.buildNumber;
                break;
            case BuildTarget.Android:
                PlayerSettings.Android.bundleVersionCode++;
                buildScriptableObject.BuildNumber = PlayerSettings.Android.bundleVersionCode.ToString();
                break;
            // case BuildTarget.PS4:
            //     PlayerSettings.PS4.appVersion = IncrementBuildNumber(PlayerSettings.PS4.appVersion);
            //     buildScriptableObject.BuildNumber = PlayerSettings.PS4.appVersion;
                // break;
            // case BuildTarget.XboxOne:
            //     PlayerSettings.XboxOne.Version = IncrementBuildNumber(PlayerSettings.XboxOne.Version);
            //     buildScriptableObject.BuildNumber = PlayerSettings.XboxOne.Version;
                // break;
            case BuildTarget.WSAPlayer:
                PlayerSettings.WSA.packageVersion = new System.Version(PlayerSettings.WSA.packageVersion.Major, PlayerSettings.WSA.packageVersion.Minor, PlayerSettings.WSA.packageVersion.Build + 1);
                buildScriptableObject.BuildNumber = PlayerSettings.WSA.packageVersion.Build.ToString();
                break;
            // case BuildTarget.Switch:
            //     PlayerSettings.Switch.displayVersion = IncrementBuildNumber(PlayerSettings.Switch.displayVersion);
            //     PlayerSettings.Switch.releaseVersion = IncrementBuildNumber(PlayerSettings.Switch.releaseVersion);
            //     // which one to use?
            //     buildScriptableObject.BuildNumber = PlayerSettings.Switch.displayVersion;
            //     break;
            case BuildTarget.tvOS:
                PlayerSettings.tvOS.buildNumber = IncrementBuildNumber(PlayerSettings.tvOS.buildNumber);
                buildScriptableObject.BuildNumber = PlayerSettings.tvOS.buildNumber;
                break;
            case BuildTarget.WebGL:
                buildScriptableObject.BuildNumber = IncrementBuildNumber(buildScriptableObject.BuildNumber);
                break;
        }

        EditorUtility.SetDirty(buildScriptableObject);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private string IncrementBuildNumber(string buildNumber)
    {
        int.TryParse(buildNumber, out int outputBuildNumber);

        return (outputBuildNumber + 1).ToString();
    }
}
