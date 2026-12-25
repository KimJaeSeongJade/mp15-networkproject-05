using UnityEngine;

public interface ICollectable
{
    public Sprite ItemIcon { get; }
    public string ItemName { get; }
    public int MaxQuantity { get; }
}
