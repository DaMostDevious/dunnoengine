using System.IO;
using UnityEditor;
using UnityEngine;

public class BuildBundles
{
    public static void Build()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(
            BuildTargetGroup.Standalone,
            BuildTarget.StandaloneWindows64
        );

        // Always resolves to <RepoRoot>/AssetBundlesOutput regardless of working directory
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string outputPath = Path.Combine(projectRoot, "AssetBundlesOutput");

        if (!Directory.Exists(outputPath))
            Directory.CreateDirectory(outputPath);

        string[] guids = AssetDatabase.FindAssets("t:Shader", new[] { "Assets/Shaders" });
        Debug.Log($"[BuildBundles] Found {guids.Length} shaders to bundle.");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            AssetImporter importer = AssetImporter.GetAtPath(path);
            if (importer != null)
            {
                importer.assetBundleName = "jarona";
                Debug.Log($"[BuildBundles] Assigned '{path}' to bundle 'jarona'");
            }
        }

        BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
            BuildTarget.StandaloneWindows64
        );

        Debug.Log("[BuildBundles] Output files: " + string.Join(", ", Directory.GetFiles(outputPath)));
    }
}
