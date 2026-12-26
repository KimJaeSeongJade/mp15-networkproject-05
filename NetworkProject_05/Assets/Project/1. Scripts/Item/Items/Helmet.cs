
public class Helmet : ICollectable, IEquipable, IArmor
{
    private static readonly int[] _defenseByGrade = { 5, 10, 15, 20 };

    public ItemType ItemType => ItemType.Helmet;
    public ItemGrade ItemGrade { get; }
    public string ItemName => "Helmet";
    public float Defense => _defenseByGrade[(int)ItemGrade];
    public int MaxQuantity => 1;

    public Helmet(ItemGrade itemGrade)
    {
        ItemGrade = itemGrade;
    }
}
