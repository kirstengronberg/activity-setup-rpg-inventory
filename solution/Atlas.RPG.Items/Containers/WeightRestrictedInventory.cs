namespace Atlas.RPG.Items;
public abstract class WeightRestrictedInventory : InventoryBase
{
    
    protected double _currentWeight;
    protected double _maxWeight;
    
    public WeightRestrictedInventory(int capacity, double maxWeight) : base(capacity)
    {
        _maxWeight = maxWeight;
        _currentWeight = 0;     
    }           
    public override AddResult AddItem(ItemBase item)
    {
        if (_currentWeight + item.Weight > _maxWeight)
        {
            return AddResult.Overweight;
        }
        var result = base.AddItem(item);
        if (result == AddResult.Success)
        {
            _currentWeight += item.Weight;
        }
        return result;
    }   

    public override ItemBase? RemoveItem(int index)
    {
        var item = base.RemoveItem(index);
        if (item != null)
        {
            _currentWeight -= item.Weight;
        }
        return item;
    }
}   
