using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stats
{
    private int _maxHp;
    private int _hp;
    private int _attack;
    private int _accuracy;

    public int MaxHp => _maxHp;
    public int Hp => _hp;
    public int Attack => _attack;
    public int Accuracy => _accuracy;
    
    public Stats(int maxHp = 0, int hp = 0, int attack = 0, int accuracy = 100)
    {
        _maxHp = maxHp;
        _hp = hp;
        _attack = attack;
        _accuracy = accuracy;
    }
    
    public Stats(Stats stats)
    {
        _maxHp = stats.MaxHp;
        _hp = stats.Hp;
        _attack = stats.Attack;
        _accuracy = stats.Accuracy;
    }

    public void SetMaxHp(int newMaxHp) { _maxHp = newMaxHp; }
    public void SetHp(int newHp) { _hp = newHp;}
    public void SetAttack(int newAttack) { _attack = newAttack;}
    
    public void SetAccuracy(int newAccuracy) { _accuracy = newAccuracy;}
    public void AddAccuracy(int newAccuracy) { _accuracy += newAccuracy; }
    
    
    public void AddStats(Stats incomingStats)
    {
        _maxHp += incomingStats._maxHp;
        _hp += incomingStats._hp;
        _attack += incomingStats._attack;
        //_accuracy += incomingStats._accuracy;
    }

    public void SetStats(Stats incomingStats)
    {
        _maxHp = incomingStats._maxHp;
        _hp = incomingStats._hp;
        _attack = incomingStats._attack;
        //_accuracy = incomingStats._accuracy;
    }
}
