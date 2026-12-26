using UnityEngine;

public interface ICollectable
{
    public ItemType ItemType { get; }
    public string ItemName { get; }
    public int MaxQuantity { get; }
}
