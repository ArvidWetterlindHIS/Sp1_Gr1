using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text nameField;
    public TMP_Text dialogueField;
    
    public TMP_Text item1NameField;
    public TMP_Text item1DescriptionField;
    
    public TMP_Text item2NameField;
    public TMP_Text item2DescriptionField;
    
    private Queue<string> sentences;
    private Queue<string> item1Sentences;
    private Queue<string> item2Sentences;

    public Button item1Button;
    public Button item2Button;

    public AudioSource audioSource;
    
    private int  itemChoice;
    private Dialogue currentDialogue;
    private bool itemTaken;

    private void Start()
    {
        sentences = new Queue<string>();
        item1Sentences = new Queue<string>();
        item2Sentences = new Queue<string>();
        
    }

    private IEnumerator TypeSentence(string sentence)
    {
        dialogueField.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueField.text += letter;
            audioSource.Play();
            yield return new WaitForSeconds(0.05f);
        }
    }
    
    public void StartDialogue(Dialogue dialogue)
    {
        currentDialogue = dialogue;
        nameField.text = dialogue.name;
        
        sentences.Clear();
        
        foreach (string sentence in dialogue.sentences)
        {
            sentences.Enqueue(sentence);
        }
        foreach (string sentence in dialogue.item1Sentences)
        {
            item1Sentences.Enqueue(sentence);
        }
        foreach (string sentence in dialogue.item2Sentences)
        {
            item2Sentences.Enqueue(sentence);
        }
        
        DisplayNextSentence();
    }
    
    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            if (currentDialogue.hasItemChoice && !itemTaken)
            {
                item1Button.gameObject.SetActive(true);
                item2Button.gameObject.SetActive(true);
                item1NameField.gameObject.SetActive(true);
                item1NameField.text = ItemHandler.Items[currentDialogue.item1Name].Name;
                item1DescriptionField.gameObject.SetActive(true);
                item1DescriptionField.text = ItemHandler.Items[currentDialogue.item1Name].Description;
                item2NameField.gameObject.SetActive(true);
                item2NameField.text = ItemHandler.Items[currentDialogue.item2Name].Name;
                item2DescriptionField.gameObject.SetActive(true);
                item2DescriptionField.text = ItemHandler.Items[currentDialogue.item2Name].Description;
                nameField.gameObject.SetActive(false);
                dialogueField.gameObject.SetActive(false);
                itemTaken = true;
                //sorry arvid 🙏
            }
            SetItemChoice(itemChoice);
            if (item1Sentences.Count == 0 || item2Sentences.Count == 0 || itemChoice == 0)
            {
                dialogueField.text = "";
                EndDialogue(currentDialogue);
                return;
            }
            if (itemChoice == 1)
            {
                string chosenItemSentence =  item1Sentences.Dequeue();
                StopAllCoroutines();
                StartCoroutine(TypeSentence(chosenItemSentence));
                return;
            }
            if (itemChoice == 2)
            {
                string chosenItemSentence =  item2Sentences.Dequeue();
                StopAllCoroutines();
                StartCoroutine(TypeSentence(chosenItemSentence));
                return;
            }
        }
        string sentence = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
    }

    public void SetItemChoice(int itemChosen)
    {
        itemChoice =  itemChosen;
    }
    
    
    private void EndDialogue(Dialogue dialogue)
    {
        currentDialogue = dialogue;
        StopAllCoroutines();
        if (itemChoice == 1)
        {
            PlayerHandler.GivePlayerItem(currentDialogue.item1Name);
            
            GameObject mapHandler = GameObject.Find("MapHandler");
            mapHandler.GetComponent<MapHandler>().LoadbackMap();
        }
        if (itemChoice == 2)
        {
            PlayerHandler.GivePlayerItem(currentDialogue.item2Name);
            
            GameObject mapHandler = GameObject.Find("MapHandler");
            mapHandler.GetComponent<MapHandler>().LoadbackMap();
        }
        itemChoice = 0;
    }
}
