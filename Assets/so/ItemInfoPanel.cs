using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemInfoPanel : MonoBehaviour
{
    [Header("UI Елементи")]
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemTypeText;
    public TextMeshProUGUI itemDescriptionText;
    public TextMeshProUGUI itemValueText;
    public Image itemIcon;

    void Start()
    {
        // На старті панель прихована
        gameObject.SetActive(false);
    }

    public void ShowItem(ItemData data)
    {
        if (data == null)
        {
            HidePanel();
            return;
        }

        gameObject.SetActive(true);

        itemNameText.text = data.itemName;
        itemTypeText.text = "Тип: " + data.itemType.ToString();
        itemDescriptionText.text = data.description;
        itemValueText.text = "Цінність: " + data.value;

        if (data.icon != null)
            itemIcon.sprite = data.icon;
    }

    public void HidePanel()
    {
        gameObject.SetActive(false);
    }
}
