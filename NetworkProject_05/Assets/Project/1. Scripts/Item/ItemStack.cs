
public class ItemStack
{
    public ItemType ItemType;
    public ItemGrade ItemGrade;
    public int Amount;

    public ItemStack(ItemType itemType, ItemGrade itemGrade, int amount)
    {
        ItemType = itemType;
        ItemGrade = itemGrade;
        Amount = amount;
    }

    public bool IsEmpty()
    {
        if (ItemType == ItemType.None) return true;
        if (Amount <= 0) return true;

        return false;
    }

    public bool CanStackMore(ItemStack other)
    {
        return !IsEmpty() && !other.IsEmpty() && ItemType == other.ItemType && ItemGrade == other.ItemGrade;
    }
}
