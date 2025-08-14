using UnityEngine;

[System.Serializable]
public class MyInventoryItem
{
    public string itemName = "New Item";
    public Sprite itemIcon = null;
    public Rigidbody itemObject = null;
    public bool isUnique = false;
    public bool isStackable = false;
    public int encumbranceValue = 0;
    public int amount = 0;
}
