using System.IO;
using UnityEditor;

public class BuildBundles
{
    public static void Build()
    {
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
