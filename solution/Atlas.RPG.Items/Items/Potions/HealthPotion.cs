using Atlas.RPG.Items;
namespace Atlas.RPG.Items.Potions;
public class HealthPotion : PotionBase
{
    public HealthPotion() : base()
    {
        Type = ItemType.Potion;
        HealingAmount = 20;
        Name = "Health Potion";
        Description = "Restores some health points.";
        Weight = 1;
        Value = 50; 
        } 
        public override void Drink()
        {
        Console.WriteLine("Glug, glug, glug! You feel better!");
        }
    
    }   
    

