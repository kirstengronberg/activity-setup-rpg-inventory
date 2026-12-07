using System;
using Atlas.RPG.Items;
using Atlas.RPG.Items.Armors;
using Atlas.RPG.Items.Potions;
using Atlas.RPG.Items.Weapons;

namespace Atlas.RPG.UI;
public class Tests
{
      public static void RunBaseTests()
    {
        // create container with 2 slots
        var container = new InventoryBase(2);

        var item1 = new LeatherArmor();
        var item2 = new HealthPotion(); 
        var item3 = new Sword();
        

        Console.WriteLine("Add Items Tests");
        Console.WriteLine($"Can add first item: {container.AddItem(item1) == AddResult.Success}");
        Console.WriteLine($"Can add second item: {container.AddItem(item2) == AddResult.Success}");
        Console.WriteLine($"Cannot add third item: {container.AddItem(item3) == AddResult.ContainerFull}");
        
        Console.WriteLine("\nList Contents After Test");
        container.ListContents();



        Console.WriteLine("\nRemove Items Tests");
        var removed = container.RemoveItem(1);
        Console.WriteLine($"Can remove item: {removed != null}");
        Console.WriteLine($"Removed expected item: {removed == item2}");
        Console.WriteLine($"Removed slot is now null: {container.RemoveItem(1) == null}");
        
        Console.WriteLine("\nList Contents After Remove");
        container.ListContents();
    }

}