using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneChanger : MonoBehaviour
{
    private bool mapExists;
    
    public void SceneChange(string sceneName)
    { //this will load other scenes
        if (mapExists) {
            foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (obj.scene.name == "DontDestroyOnLoad" && obj.name == "MapHandler")
                {
                    GameObject Object = GameObject.Find("MapHandler");
                    Object.GetComponent<MapHandler>().LoadbackMap();
                }
            }
        }
        else
        {
            mapExists = true;
            SceneManager.LoadSceneAsync($"{sceneName}", LoadSceneMode.Single);
        }
    }
    
    public static void QuitGame()
    {
        Application.Quit();
    }
}
