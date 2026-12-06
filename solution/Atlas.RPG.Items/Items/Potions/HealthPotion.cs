using Atlas.RPG.Items;
namespace Atlas.RPG.Items.Potions;
public class HealthPotion : PotionBase
{
    public HealthPotion() : base()
    {
        Type = ItemType.Potion;
        HealingAmount = 20;
        Name = "Health Potion";
        Description = "Restores 20 health points.";
        Weight = 1;
        Value = 50; 
        }
    }   
    

