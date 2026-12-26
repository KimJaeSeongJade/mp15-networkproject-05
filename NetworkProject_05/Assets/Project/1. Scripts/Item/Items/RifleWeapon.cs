
public class RifleWeapon : ICollectable, IEquipable, IWeapon
{
    public static readonly int[] _attackByGrade = { 10, 15, 20, 25 };
    
    public ItemType ItemType => ItemType.Weapon;
    public ItemGrade ItemGrade { get; }
    public string ItemName => "Rifle";
    public float AttackValue => _attackByGrade[(int)ItemGrade];
    public int MaxQuantity => 1;
    
    public RifleWeapon (ItemGrade itemGrade)
    {
        ItemGrade = itemGrade;
    }
}
