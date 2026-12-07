using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stats
{
    private float hp;
    private float attack;
    private float accuracy;
    private float dodge;
    
    public void ApplyStats(Stats incomingStats)
    {
        hp += incomingStats.hp;
        attack += incomingStats.attack;
        accuracy += incomingStats.accuracy;
        dodge += incomingStats.dodge;
    }
}
