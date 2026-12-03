using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

/// <summary>
/// Contains Scene relevant methods.
/// </summary>
public static class SceneHelper
{
    /// <summary>
    /// Checks if a scene exists in the Scene List.
    /// </summary>
    public static bool CheckSceneExists(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = Path.GetFileNameWithoutExtension(path);

            if (name == sceneName)
                return true;
        }

        Debug.LogError($"No scene with the name {sceneName} exists in the Scene List!");
        return false;
    }
    
    /*
    
    /// <summary>
    /// Checks if a scene exists in the Asset folder or in the Scene List.
    /// </summary>
    /// <param name="sceneName">The name of the scene to check.</param>
    /// <returns><see langword="true"/> if the scene exists in the Asset folder or in the Scene List; otherwise <see langword="false"/>.</returns>
    public static bool CheckSceneExists(string sceneName)
    {
        bool sceneExistsInBuildSettings = false;

        string filterString = sceneName + " t:Scene"; 
        
        if (AssetHelper.GetAssetsNames(filterString).Count == 0)
        {
            Debug.LogError($"No scene with the name {sceneName} exists in the Assets folder!");
            return false;
        }
        
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = Path.GetFileNameWithoutExtension(path);
            
            if (sceneName == name)
            {
                sceneExistsInBuildSettings = true;
                break;
            }
        }

        if (!sceneExistsInBuildSettings)
        {
            Debug.LogError($"No scene with the name {sceneName} is loaded in the Scene List!"); 
            return false;
        }

        return true;
    }
    
    */
    
}
