using UnityEngine;

public class ItemFactory : MonoBehaviour
{
    public ICollectable Create(ItemType type, ItemGrade grade)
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
}
