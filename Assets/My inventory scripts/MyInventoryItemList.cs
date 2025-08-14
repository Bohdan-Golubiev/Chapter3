using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "MyInventory", menuName = "MyItem/List", order = 1)]
public class MyInventoryItemList : ScriptableObject
{
    public List<MyInventoryItem> MyItemList;
}
