using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDisplayUI : MonoBehaviour
{
    [Header("Text")] 
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText, statsText;
    
    [Header("Image")]
    [SerializeField] private Image imageSprite;

    [Header("Objects")] 
    [SerializeField] private GameObject statsObject;

    public void SetText(string name, string description, string stats = "")
    {
        nameText.text = name;
        descriptionText.text = description;
        statsText.text = stats;
    }

    public void SetSprite(string sprite)
    {
        if (AssetHelper.GetAssets<Sprite>(sprite, out var sprites))
        {
            Debug.LogError($"Item: {name} has no sprite!");
            imageSprite.sprite = AssetHelper.GetAssets<Sprite>("DefaultItemImage").FirstOrDefault();
            return;
        }
        
        imageSprite.sprite = sprites.FirstOrDefault();
    }

    public void SetActive(bool state)
    {
        statsObject.SetActive(state);
    }
}
