using System.IO;
using UnityEditor;

public class BuildBundles
{
    public static void Build()
    {
        // Force switch the Linux container's active target to Windows 64-bit
        EditorUserBuildSettings.SwitchActiveBuildTarget(
            BuildTargetGroup.Standalone,
            BuildTarget.StandaloneWindows64
        );

        string outputPath = "build/StandaloneWindows64";
        if (!Directory.Exists(outputPath))
            Directory.CreateDirectory(outputPath);

        string[] guids = AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Shaders" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetImporter importer = AssetImporter.GetAtPath(path);
            if (importer != null)
                importer.assetBundleName = "customshaders";
        }

        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.None,
            BuildTarget.StandaloneWindows64
        );
    }
}
