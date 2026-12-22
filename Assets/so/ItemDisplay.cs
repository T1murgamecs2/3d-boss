using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDisplay : MonoBehaviour
{
    public TextMeshProUGUI itemNameText;
    public TextMeshProUGUI itemDescriptionText;
    public Image itemIconImage;


    public ItemData data;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShowItem(data);
        }
    }



    public void ShowItem(ItemData item)
    {
        if (item == null) return;

        itemNameText.text = item.itemName;
        itemDescriptionText.text = item.description;
        itemIconImage.sprite = item.icon;
    }

    public void ClearDisplay()
    {
        itemNameText.text = "";
        itemDescriptionText.text = "";
        itemIconImage.sprite = null;
    }
}
