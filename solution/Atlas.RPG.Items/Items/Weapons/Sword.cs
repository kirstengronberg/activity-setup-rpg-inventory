using Atlas.RPG.Items;
namespace Atlas.RPG.Items.Weapons;
public class Sword : WeaponBase
{
    public Sword() : base()
    {
        Type = ItemType.Weapon;
        Damage = 5;
        Name = "Iron Sword";
        Description = "A standard iron sword.";
        Weight = 4;
        Value = 100; 
        }
    }   
    

