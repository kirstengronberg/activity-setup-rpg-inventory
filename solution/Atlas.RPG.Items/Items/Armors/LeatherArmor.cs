using Atlas.RPG.Items;
namespace Atlas.RPG.Items.Armors;
public class LeatherArmor : ArmorBase
{
    public LeatherArmor() : base()
    {
        Type = ItemType.Armor;
        Defense = 10;
        Name = "Leather Armor";
        Description = "A simple leather armor.";
        Weight = 5;
        Value = 75;
    }
}
