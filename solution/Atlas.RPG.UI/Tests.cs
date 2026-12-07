using System;
using Atlas.RPG.Items;
using Atlas.RPG.Items.Armors;
using Atlas.RPG.Items.Potions;
using Atlas.RPG.Items.Weapons;
using Atlas.RPG.Items.Containers;

namespace Atlas.RPG.UI;
public class Tests
{
      public static void RunBaseTests()
    {   
        // create container with 2 slots
        var container = new Chest(2);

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
    public static void RunWeightTests()
    {
        Console.WriteLine("\n=== Weight Restricted Tests (ClothBag) ===");
        var bag = new ClothBag(3);

        var potion = new HealthPotion(); // weight 1
        var armor = new LeatherArmor(); // weight 5

        Console.WriteLine($"Can add potion: {bag.AddItem(potion) == AddResult.Success}");
        Console.WriteLine($"Cannot add armor (6/5kg): {bag.AddItem(armor) == AddResult.Overweight}");

        var removed = bag.RemoveItem(0);
        Console.WriteLine($"Remove potion: {removed == potion}");
        Console.WriteLine($"Can add armor after removing potion (5/5kg): {bag.AddItem(armor) == AddResult.Success}");
    }
    
    public static void RunTypeTests()
    {
        Console.WriteLine("\n=== Type Restricted Tests (PotionCase) ===");
        var potionCase = new PotionCase(2);

        var potion1 = new HealthPotion();
        var potion2 = new HealthPotion();
        var potion3 = new HealthPotion();
        var sword = new Sword();

        Console.WriteLine($"Can add first potion: {potionCase.AddItem(potion1) == AddResult.Success}");
        Console.WriteLine($"Cannot add sword (wrong type): {potionCase.AddItem(sword) == AddResult.WrongType}");
        Console.WriteLine($"Can add second potion: {potionCase.AddItem(potion2) == AddResult.Success}");
        Console.WriteLine($"Cannot add third potion (full): {potionCase.AddItem(new HealthPotion()) == AddResult.ContainerFull}");
    }
    

}