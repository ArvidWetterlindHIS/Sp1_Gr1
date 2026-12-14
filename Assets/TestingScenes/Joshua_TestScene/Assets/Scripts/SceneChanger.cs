using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneChanger : MonoBehaviour
{
    public bool mapExists;
    
    public void SceneChange(string sceneName)
    { //this will load other scenes
        if (mapExists && sceneName == "Map") {
            foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (obj.scene.name == "DontDestroyOnLoad" && obj.name == "MapHandler")
                {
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
        else
        {
            SceneManager.LoadSceneAsync($"{sceneName}", LoadSceneMode.Single);
        }
    }
    
    public static void QuitGame()
    {
        Application.Quit();
    }
}
