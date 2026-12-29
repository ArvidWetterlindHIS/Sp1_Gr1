using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Stats : IEnumerable<Stat>
{
    private int _maxHp;
    private int _hp;
    
    private int _neutralAttack;
    private int _slashAttack;
    private int _shootAttack;
    
    private int _neutralAccuracy;
    private int _slashAccuracy;
    private int _shootAccuracy;

    public int MaxHp => _maxHp;
    public int Hp => _hp;
    
    public int NeutralAttack => _neutralAttack;
    public int SlashAttack => _slashAttack;
    public int ShootAttack => _shootAttack; 
    
    public int NeutralAccuracy => _neutralAccuracy;
    public int SlashAccuracy => _slashAccuracy;
    public int ShootAccuracy => _shootAccuracy;

    public Stats(int maxHp = 0, int hp = 0, int neutralAttack = 0, int slashAttack = 0, int shootAttack = 0, int neutralAccuracy = 100, int slashAccuracy = 100, int shootAccuracy = 100)
    {
        _maxHp = maxHp;
        _hp = hp;
        
        _neutralAttack = neutralAttack;
        _slashAttack = slashAttack;
        _shootAttack = shootAttack;
        
        _neutralAccuracy = neutralAccuracy;
        _slashAccuracy = slashAccuracy;
        _shootAccuracy = shootAccuracy;
    }
    
    public Stats(Stats stats)
    {
        _maxHp = stats.MaxHp;
        _hp = stats.Hp;
        
        _neutralAttack = stats.NeutralAttack;
        _slashAttack = stats.SlashAttack;
        _shootAttack = stats.ShootAttack;
        
        _neutralAccuracy = stats.NeutralAccuracy;
        _slashAccuracy = stats.SlashAccuracy;
        _shootAccuracy = stats.ShootAccuracy;
    }

    public IEnumerator<Stat> GetEnumerator()
    {
        yield return new Stat("Max Hp", _maxHp);
        yield return new Stat("Hp", _hp);
        yield return new Stat("Neutral Attack", _neutralAttack);
        yield return new Stat("Slash Attack", _slashAttack);
        yield return new Stat("Shoot Attack", _shootAttack);
        yield return new Stat("Neutral Accuracy", _neutralAccuracy);
        yield return new Stat("Slash Accuracy", _slashAccuracy);
        yield return new Stat("Shoot Accuracy", _shootAccuracy);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void SetMaxHp(int newMaxHp) { _maxHp = newMaxHp; }
    public void SetHp(int newHp) { _hp = newHp;}
    
    public void SetNeutralAttack(int newAttack) { _neutralAttack = newAttack;}
    public void SetSlashAttack(int newAttack) { _slashAttack = newAttack;}
    public void SetShootAttack(int newAttack) { _shootAttack = newAttack;}
    
    public void SetNeutralAccuracy(int newAccuracy) { _neutralAccuracy = newAccuracy;}
    public void SetSlashAccuracy(int newAccuracy) { _slashAccuracy = newAccuracy; }
    public void SetShootAccuracy(int newAccuracy) { _shootAccuracy = newAccuracy; }
    
    
    public void AddStats(Stats incomingStats)
    {
        _maxHp = Math.Max(_maxHp + incomingStats._maxHp, 1);
        _hp = Mathf.Max(incomingStats._hp + _hp, _maxHp);
        
        _neutralAttack += incomingStats._neutralAttack;
        _slashAttack += incomingStats._slashAttack;
        _shootAttack += incomingStats._shootAttack;

        if (incomingStats._neutralAccuracy < 100)
            _neutralAccuracy += incomingStats._neutralAccuracy;
        
        if (incomingStats._slashAccuracy < 100)
            _slashAccuracy += incomingStats._slashAccuracy;
        
        if (incomingStats._shootAccuracy < 100)
            _shootAccuracy += incomingStats._shootAccuracy;
    }

    public void SetStats(Stats incomingStats)
    {
        _maxHp = incomingStats._maxHp;
        _hp = incomingStats._hp;
        
        _neutralAttack = incomingStats._neutralAttack;
        _slashAttack = incomingStats._slashAttack;
        _shootAttack = incomingStats._shootAttack;
        
        if (incomingStats._neutralAccuracy < 100)
            _neutralAccuracy = incomingStats._neutralAccuracy;
        
        if (incomingStats._slashAccuracy < 100)
            _slashAccuracy = incomingStats._slashAccuracy;
        
        if (incomingStats._shootAccuracy < 100)
            _shootAccuracy = incomingStats._shootAccuracy;
    }
}
