using System;
using UnityEngine;

public class TestItemData : MonoBehaviour
{
    private RifleWeapon _rifleWeapon;
    private Helmet _helmet;
    private Vest _vest;
    private Heal _heal;
    private Bullet _bullet;

    private void Start()
    {
        ICollectable[] items =
        {
            new RifleWeapon(ItemGrade.Normal),
            new RifleWeapon(ItemGrade.Rare),
            new RifleWeapon(ItemGrade.Epic),
            new RifleWeapon(ItemGrade.Legendary),
            new Helmet(ItemGrade.Normal),
            new Helmet(ItemGrade.Rare),
            new Helmet(ItemGrade.Epic),
            new Helmet(ItemGrade.Legendary),
            new Vest(ItemGrade.Normal),
            new Vest(ItemGrade.Rare),
            new Vest(ItemGrade.Epic),
            new Vest(ItemGrade.Legendary),
            new Heal(),
            new Bullet()
        };

        foreach (ICollectable item in items)
        {
            Print(item);
        }
    }

    private void Print(ICollectable item)
    {
        string log = $"[{item.ItemType}] / 아이템 이름 : {item.ItemName} / 최대 Stack량 : {item.MaxQuantity}";
        
        if(item is IEquipable equipable) log += $" / 등급 : {equipable.ItemGrade}";
        if (item is IWeapon weapon) log += $" / 공격력 : {weapon.AttackValue}";
        if(item is IArmor armor) log += $" / 방어력 : {armor.Defense}";
        if(item is IHealable healable) log += $" / 힐량 : {healable.HealAmount}";

        Debug.Log(log);
    }
}
