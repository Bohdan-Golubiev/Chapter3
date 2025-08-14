using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadInventory : MonoBehaviour
{
    public MyInventoryItemList MyInventoryItemList;
    public GameObject itemUI;
    public Transform contentParent;
    void Start()
    {
        LoadInventoryUI();
    }
    void LoadInventoryUI()
    {
        int count = MyInventoryItemList.MyItemList.Count;
        if (count == 0) return;

        float itemWidth = ((RectTransform)itemUI.transform).rect.width;
        float spacing = 30f;
        float totalWidth = count * itemWidth + (count - 1) * spacing;

        float parentWidth = ((RectTransform)contentParent).rect.width;

        float startX = -totalWidth / 2 + itemWidth / 2;

        for (int i = 0; i < count; i++)
        {
            var item = MyInventoryItemList.MyItemList[i];

            GameObject obj = Instantiate(itemUI, contentParent);
            RectTransform rt = obj.GetComponent<RectTransform>();

            float x = startX + i * (itemWidth + spacing);
            rt.anchoredPosition = new Vector2(x, 0);

            Image icon = obj.transform.Find("ItemImage").GetComponent<Image>();
            TextMeshProUGUI nameText = obj.transform.Find("NameItem").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI amountText = obj.transform.Find("Amount").GetComponent<TextMeshProUGUI>();

            icon.sprite = item.itemIcon;
            nameText.text = item.itemName;
            amountText.text = "x" + item.amount;
        }
    }
}
