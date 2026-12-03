using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class AssetRegistryGenerator
{
    private const string RegistryPath = "Assets/Resources/AssetRegistry.asset";

    [MenuItem("Tools/Assets/Generate Asset Registry")]
    public static void Generate()
    {
        AssetRegistry registry = AssetDatabase.LoadAssetAtPath<AssetRegistry>(RegistryPath);

        if (registry == null)
        {
            if (!Directory.Exists("Assets/Resources"))
                Directory.CreateDirectory("Assets/Resources");

            registry = ScriptableObject.CreateInstance<AssetRegistry>();

            AssetDatabase.CreateAsset(registry, RegistryPath);
        }

        registry.assets.Clear();

        // Only search inside the project's Assets folder.
        string[] guids = AssetDatabase.FindAssets("", new[] { "Assets" });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            // Skip folders.
            if (AssetDatabase.IsValidFolder(path))
                continue;

            // Skip anything inside an Editor folder.
            if (path.Split('/').Contains("Editor"))
                continue;

            // Skip scenes.
            if (AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(SceneAsset))
                continue;

            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);

            foreach (Object asset in assets)
            {
                if (asset == null)
                    continue;

                // Skip assets that should not be saved or included in builds.
                if ((asset.hideFlags & HideFlags.DontSave) != 0)
                    continue;

                if (!registry.assets.Contains(asset))
                    registry.assets.Add(asset);
            }
        }

        EditorUtility.SetDirty(registry);
        AssetDatabase.SaveAssets();

        Debug.Log($"Asset Registry generated! Found {registry.assets.Count} assets.");
    }
}
