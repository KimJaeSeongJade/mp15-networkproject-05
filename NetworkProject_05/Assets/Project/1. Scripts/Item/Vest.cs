
public class Vest : ICollectable, IEquipable, IArmor
{
    private static readonly int[] _defenseByGrade = { 5, 10, 15, 20 }; 
    
    public ItemType ItemType => ItemType.Vest;
    public ItemGrade ItemGrade { get; }
    public string ItemName => "Vest";
    public float Defense => _defenseByGrade[(int)ItemGrade];
    public int MaxQuantity => 1;

    public Vest(ItemGrade itemGrade)
    {
        ItemGrade = itemGrade;
    }
}
