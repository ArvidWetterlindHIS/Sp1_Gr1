using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Contains Asset relevant methods.
/// </summary>
public static class AssetHelper
{
    
    private static AssetRegistry _registry;

    private static AssetRegistry Registry
    {
        get
        {
            if (_registry == null)
                _registry = Resources.Load<AssetRegistry>("AssetRegistry");

            return _registry;
        }
    }

    public static List<T> GetAssets<T>(string filter) where T : Object
    {
        return Registry.assets.OfType<T>().Where(asset => asset.name.Contains(filter)).ToList();
    }
    
    public static bool GetAssets<T>(string filter, out List<T> assets) where T : Object
    {
        assets = Registry.assets.OfType<T>().Where(asset => asset.name.Contains(filter)).ToList();

        return assets.Count == 0;
    }

    public static List<string> GetScenes(string filter)
    {
        List<string> scenes = new List<string>();

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(path);

            if (sceneName.Contains(filter))
            {
                scenes.Add(sceneName);
            }
        }

        return scenes;
    }
    
    public static List<string> GetAssetsNames<T>(string filter) where T : Object
    {
        return GetAssets<T>(filter).Select(asset => asset.name).ToList();
    }
    
    /*
    
    /// <summary>
    /// Gets a list of assets with the given filters.
    /// </summary>
    /// <typeparam name="T">The type of assets to return.</typeparam>
    /// <param name="filters">
    ///Filters for getting assets.
    ///Information about filters are explained <see href="https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetdatabase/findassets">HERE</see>.
    /// </param>
    /// <returns>A list of the found assets.</returns>
    public static List<T> GetAssets<T>(string filters) where T : UnityEngine.Object
    {
        List<T> objects = new List<T>();
        
        string[] guids = AssetDatabase.FindAssets(filters);

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            
            if (asset != null)  
                objects.Add(asset);
        }
        
        return objects;
    }

    /// <summary>
    /// Gets a list of assets names with the given filters.
    /// </summary>
    /// <param name="filters">
    ///Filters for getting assets.
    ///Information about filters are explained <see href="https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetdatabase/findassets">HERE</see>.
    /// </param>
    /// <returns>A list of the found assets names.</returns>
    public static List<string> GetAssetsNames(string filters)
    {
        List<string> objects = new List<string>();
        
        string[] guids = AssetDatabase.FindAssets(filters);

        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var asset = Path.GetFileNameWithoutExtension(assetPath);
            
            if (asset != null)  
                objects.Add(asset);
        }
        
        return objects;
    }
    
    */
}
