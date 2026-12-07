using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stats
{
    private float hp;
    private float attack;
    private float accuracy;

    public Stats(float hp = 0, float attack = 0, float accuracy = 0)
    {
        this.hp = hp;
        this.attack = attack;
        this.accuracy = accuracy;
    }
    
    public void ApplyStats(Stats incomingStats)
    {
        hp += incomingStats.hp;
        attack += incomingStats.attack;
        accuracy += incomingStats.accuracy;
    }
}
