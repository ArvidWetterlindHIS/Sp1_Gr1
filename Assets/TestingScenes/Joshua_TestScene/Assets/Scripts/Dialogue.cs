using UnityEngine;

[System.Serializable]
public class Dialogue
{
    public bool hasItemChoice;
    public string item1Name;
    public string item2Name;
    
    public string name;
    [TextArea(3,5)]public string[] sentences;
    [TextArea(3,5)]public string[] item1Sentences;
    [TextArea(3,5)]public string[] item2Sentences;
    
}
