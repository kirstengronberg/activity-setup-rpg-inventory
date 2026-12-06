namespace Atlas.RPG.Items;

public abstract class ItemBase
{
    public ItemType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Weight { get; set; } 
    public decimal Value { get; set; }
}
    


public abstract class PotionBase : ItemBase
{
    public int HealingAmount { get; set; }
}