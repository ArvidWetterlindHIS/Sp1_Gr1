using UnityEngine;
using UnityEngine.Serialization;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;

public class Combat : MonoBehaviour
{
    public static event Action onCombatEnd;
    
    public static void EndCombat()
    {
        onCombatEnd?.Invoke();
        //GIVE DROPS BASED ON THE KILLED ENEMIES
        //SEND THE PLAYER BACK TO THE MAP SCENE
        //SEND TO END SCENE IF PLAYER HEALTH IS LESS THAN OR EQUAL TO 0


    }
    
}
