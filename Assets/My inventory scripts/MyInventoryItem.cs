using UnityEngine;

[System.Serializable]
public class MyInventoryItem
{
    public string ItemName = "New Item";
    public Sprite ItemIcon = null;
    public Rigidbody ItemObject = null;
    public bool IsUnique = false;
    public bool IsStackable = false;
    public int EncumbranceValue = 0;
    public int Amount = 0;
}
