
public class Heal : ICollectable, IHealable
{
    public ItemType ItemType => ItemType.Heal;
    public string ItemName => "Heal";
    public int MaxQuantity => 5;
    public int HealAmount => 20;
}
