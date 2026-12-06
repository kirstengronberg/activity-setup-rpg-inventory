namespace Atlas.RPG.Items.Potions;
public abstract class PotionBase : ItemBase
{
    public int HealingAmount { get; set; }

    public abstract void Drink();
}
