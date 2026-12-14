using UnityEngine;

public class StartAsDisabled : MonoBehaviour
{
    void Start()
    { 
        gameObject.SetActive(false);
    }
}
