using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneChanger : MonoBehaviour
{
    public bool mapExists;
    
    public void SceneChange(string sceneName)
    { //this will load other scenes
        mapExists = GameObject.Find("MapHandler");
        
        if (mapExists && sceneName == "Map") {
            foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (obj.scene.name == "DontDestroyOnLoad" && obj.name == "MapHandler")
                {
                    // Loads back to existing map.
                    GameObject Object = GameObject.Find("MapHandler");
                    Object.GetComponent<MapHandler>().LoadbackMap();
                }
            }
        }
        else if (!mapExists && sceneName == "Map")
        {
            mapExists = true;
            SceneManager.LoadSceneAsync($"{sceneName}", LoadSceneMode.Single);
        }
        else //SCENE OTHER THAN MAP
        {
            SceneManager.LoadSceneAsync($"{sceneName}", LoadSceneMode.Single);
            
        }
    }
    
    public static void QuitGame()
    {
        Application.Quit();
    }

    public void ResetGame()
    {
        Destroy(GameObject.Find("MapHandler"));
        Destroy(GameObject.Find("PlayerHandler"));
        SceneChange("Main Menu");
    }



}
