
public class Bullet : ICollectable
{
    public ItemType ItemType => ItemType.Bullet;
    public string ItemName => "Bullet";
    public int MaxQuantity => 50;
}
