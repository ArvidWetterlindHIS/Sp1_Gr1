using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public bool hasItemChoice;
    public int item1ID;
    public int item2ID;
    
    public string name;
    [TextArea(3,5)]public string[] sentences;
    [TextArea(3,5)]public string[] item1Sentences;
    [TextArea(3,5)]public string[] item2Sentences;
    
}
