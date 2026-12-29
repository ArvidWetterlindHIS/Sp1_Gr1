using UnityEngine;

public struct Stat
{
    private string _name;
    private float _value;

    public string Name => _name;
    public float Value => _value;

    public Stat(string name, float value)
    {
        _name = name;
        _value = value;
    }
}
