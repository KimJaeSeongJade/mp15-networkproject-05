using UnityEngine;

public class LocalInventory : MonoBehaviour
{
    private ItemStack[] _itemStacks = new ItemStack[SlotLayout.TOTAL_SLOT];

    private int _remainItem;
    
    public ItemStack GetSlot(int index) => _itemStacks[index];
    
    public void AddItem(ItemType itemType, ItemGrade itemGrade, int amount)
    {
        int maxQuantity = ItemFactory.GetMaxQuantity(itemType);
        
        if (!ItemFactory.HasGrade(itemType)) itemGrade = ItemGrade.Normal;
        
        ItemStack tempStack = new ItemStack(itemType, itemGrade, amount);

        for (int i = SlotLayout.QUICK_SLOT_START_INDEX; i < SlotLayout.TOTAL_SLOT; i++)
        {
            if (!_itemStacks[i].CanStackMore(tempStack) || _itemStacks[i].Amount >= maxQuantity) continue;

            // _itemStacks[i].Amount += 
        }
    }
}
