using System.Collections.Generic;

using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text nameField;
    public TMP_Text dialogueField;
    
    public TMP_Text item1NameField;
    public TMP_Text item1DescriptionField;
    
    public TMP_Text item2NameField;
    public TMP_Text item2DescriptionField;
    
    public bool hasItemChoice;
    private Queue<string> sentences;
    private Queue<string> item1Sentences;
    private Queue<string> item2Sentences;

    private void Start()
    {
        sentences = new Queue<string>();
        item1Sentences = new Queue<string>();
        item2Sentences = new Queue<string>();
        
    }

    
    
    public void StartDialogue(Dialogue dialogue)
    {
        nameField.text = dialogue.name;
        
        sentences.Clear();
        
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
        DisplayNextSentence();
    }

    
    
    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string sentence = sentences.Dequeue();
        dialogueField.text = sentence;
    }

    private void EndDialogue()
    {
        
    }
}
