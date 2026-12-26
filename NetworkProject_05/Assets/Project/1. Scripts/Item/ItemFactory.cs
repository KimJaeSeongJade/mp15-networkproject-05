
public class ItemFactory
{
    public static ICollectable Create(ItemType type, ItemGrade grade)
    {
        switch (type)
        {
            case ItemType.Weapon:
                return new RifleWeapon(grade);
            case ItemType.Helmet: 
                return new Helmet(grade);
            case ItemType.Vest:
                return new Vest(grade);
            case ItemType.Heal:
                return new Heal();
            case ItemType.Bullet:
                return new Bullet();
            default:
                return null;
        }
    }

    public static ICollectable Create(ItemStack itemStack)
    {
        if (itemStack.IsEmpty()) return null;
        return Create(itemStack.ItemType, itemStack.ItemGrade);
    }

    public static int GetMaxQuantity(ItemType itemType)
    {
        return Create(itemType, ItemGrade.Normal).MaxQuantity;
    }

    public static bool HasGrade(ItemType itemType)
    {
        return Create(itemType, ItemGrade.Normal) is IEquipable;
    }
}
