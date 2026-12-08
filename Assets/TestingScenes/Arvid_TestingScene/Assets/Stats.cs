using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stats
{
    private int hp;
    private int attack;
    private float accuracy;

    public int Hp => hp;
    public int Attack => attack;
    public float Accuracy => accuracy;
    
    public Stats(int hp = 0, int attack = 0, float accuracy = 0)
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
