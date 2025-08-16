using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MyInventoryDynamic : MonoBehaviour
{
    public MyInventoryItemList MyInventoryItemList;
    public GameObject ItemUI;
    public Transform ContentParent;

    private List<MyInventoryItem> _inventoryIist;

    void Start()
    {
        _inventoryIist = new List<MyInventoryItem>();

        foreach (var item in MyInventoryItemList.MyItemList)
        {
            MyInventoryItem copy = new MyInventoryItem
            {
                ItemName = item.ItemName,
                ItemIcon = item.ItemIcon,
                ItemObject = item.ItemObject,
                IsUnique = item.IsUnique,
                IsStackable = item.IsStackable,
                EncumbranceValue = item.EncumbranceValue,
                Amount = item.Amount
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
        if (_inventoryIist[index].Amount > 0)
        {
            _inventoryIist[index].Amount--;
            RefreshComponent(_inventoryIist[index].ItemName, _inventoryIist[index].Amount);
        }
    }
    private void RefreshComponent(string nameText, int newAmount)
    {
        foreach (Transform child in ContentParent.transform)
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
