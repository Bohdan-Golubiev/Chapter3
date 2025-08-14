using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MyInventoryDynamic : MonoBehaviour
{
    public MyInventoryItemList myInventoryItemList;
    public GameObject itemUI;
    public Transform contentParent;

    private List<MyInventoryItem> _inventoryIist;

    void Start()
    {
        _inventoryIist = new List<MyInventoryItem>();

        foreach (var item in myInventoryItemList.MyItemList)
        {
            MyInventoryItem copy = new MyInventoryItem
            {
                itemName = item.itemName,
                itemIcon = item.itemIcon,
                itemObject = item.itemObject,
                isUnique = item.isUnique,
                isStackable = item.isStackable,
                encumbranceValue = item.encumbranceValue,
                amount = item.amount
            };
            _inventoryIist.Add(copy);
        }
    }

    void Update()
    {
        for (int i = 0; i < _inventoryIist.Count && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                RemoveItemAt(i);
            }
        }
    }

    private void RemoveItemAt(int index)
    {
        if (index < 0 || index >= _inventoryIist.Count)
        { 
            return; 
        }
        if (_inventoryIist[index].amount > 0)
        {
            _inventoryIist[index].amount--;
            RefreshComponent(_inventoryIist[index].itemName, _inventoryIist[index].amount);
        }
    }
    private void RefreshComponent(string nameText, int newAmount)
    {
        foreach (Transform child in contentParent.transform)
        {
            string editItem = child.transform.Find("NameItem").GetComponent<TextMeshProUGUI>().text;
            if(nameText==editItem)
            {
                child.transform.Find("Amount").GetComponent<TextMeshProUGUI>().text = "x" + newAmount.ToString();
                Debug.Log(nameText);
            }
        }
    }
}
