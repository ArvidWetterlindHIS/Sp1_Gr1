using TMPro;
using UnityEngine;

public class ItemDisplayUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText, descriptionText;

    public void SetText(string name, string description)
    {
        nameText.text = name;
        descriptionText.text = description;
    }
}
