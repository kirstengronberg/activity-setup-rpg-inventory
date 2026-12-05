# Activity: Setup: RPG Inventory

## Introduction

We will create some base classes for a video game inventory system to demonstrate the practical usage of inheritance. If you are not a gamer, don't worry; we will explain the requirements and how such systems work at a high level. You do not need to know a lot about gaming to follow along!

After this activity, you will extend and enhance the starter code.

## Learning Outcomes

By the end of this activity, you should be able to:

1. Describe how basic class modeling works.

2. Prepare for the RPG Inventory exercise by creating the starting code.

## Background & Requirements

In video games, inventory systems are often applied to containers that hold items. These can include treasure chests, bags, backpacks, furniture, and even vehicles. Video game engines treat everything in the world as objects, including containers.

The rules for these containers vary by game. Some games play loose and fast with the rules and let you store just about anything in any container. Other games restrict containers, such as satchels that only hold potions or cabinets specifically for weapons and armor.

Because of this, we want the flexibility to add and extend more specific types of items and containers with minimal impact on the existing code. Because all containers have something in common (storing and retrieving items), it is reasonable to assume that they can all share that implementation and then override it if we need to get more specific or restrictive.

Because we want to store any type of item in our world easily, we will create an `ItemBase` class from which all items derive. Then, our containers can polymorphically refer to `ItemBase` instead of specific types like `Sword` or `Potion`.

## A Gentle Introduction to UML

One method developers use to visualize their code classes and the relationships between them is **Unified Modeling Language** (or UML). This diagramming framework, which is very formal and still used in some modern projects, will be simplified for this activity.

In UML, each class gets its own container, which is separated into three rows:

1. The class name.

2. The properties and fields.

3. The methods/behaviors.

Consider our player, warrior, and mage classes from the lesson. They could be diagrammed like this:

![](images/RPG-Players.png)

Let's go over the diagrams. First, we have the symbols:

- `+` means public.
- `#` means protected.
- `-` means private.
- `^` means override
- `:` specifies the type or return value in the case of methods.

Note that the type is often optional. When you're using a diagram to draft a plan, sometimes you do not know or want to think about the types yet. This is OK to do.

The arrows represent relationships. When an arrow points from `Warrior` and `Mage` to `Player`, this signals inheritance. We only duplicate members from the base class if they are overridden.

## Getting Started

Let's get started with creating our projects. These will be used for the exercise to follow.

### Diagramming the Item and Container Classes

Now that we understand the basics of UML, let's apply that to creating base classes for our Items and Containers for our inventory system. First, the items:

![](images/RPG-Items.png)

Every item in our game world will have similar basic properties. This is the same concept as the `Player` type from the lesson. Because of inheritance, we can add additional properties to other items, but for now, this single inheritance level keeps things simple. Our container classes can be modeled like this:

![](images/RPG-Containers.png)

The `InventoryBase` class is a bit more complicated. We can see that it uses protected fields for its capacity and contents. If they were public, other objects could potentially manipulate the capacity and contents directly, so we will encapsulate them. We've also added a constructor to set the capacity of the internal array `_contents` and exposed add and remove item methods, which will be virtual to allow specific implementations such as `Chest`, `Bag`, and `PotionBelt` to override the basic behavior.

> **Note**: In general, virtual members can be italicized, as we've shown here, but that is not always done by professionals. Note that we did not italicize the `Player` virtual members.

### Create the Solution and Projects

First, we will set up the solution and projects. We will separate the UI from the items for this activity and the future exercise. 

1. First, create a blank solution named `Atlas.RPG`. 

2. Next, create a console application project named `Atlas.RPG.UI`.

3. Finally, create a class library project named `Atlas.RPG.Items`. Delete the `Class1.cs` file this automatically creates.

4. Add a reference to the `Items` project to the UI project.

When completed, your project structure should look like this:

```markdown
/
	Atlas.RPG.sln
	Atlas.RPG.Items/
		Atlas.RPG.Items.csproj
	Atlas.RPG.UI/
		Atlas.RPG.UI.csproj
		Program.cs
```

### Create the Base Classes

In the `Atlas.RPG.Items` project, create two subfolders: `Containers` and `Items`. Then, add the two base classes with the code below:

```csharp
namespace Atlas.RPG.Items;

public class ItemBase
{
    public string Name { get; set; }
    public string Description { get; set; }
    public double Weight { get; set; }
    public decimal Value { get; set; }
}
```

```csharp
namespace Atlas.RPG.Items;

    public class InventoryBase
    {
        protected int _capacity;
        protected ItemBase[] _contents;

        public InventoryBase(int capacity)
        {
            _capacity = capacity;
            _contents = new ItemBase[_capacity];
        }

        public virtual bool AddItem(ItemBase item)
        {
            for (int i = 0; i < _capacity; i++)
            {
                if (_contents[i] == null)
                {
                    _contents[i] = item;
                    return true;
                }
            }
            return false;
        }

        public virtual ItemBase RemoveItem(int index)
        {
            if (index >= 0 && index < _capacity)
            {
                ItemBase item = _contents[index];
                if (item != null)
                {
                    _contents[index] = null;
                    return item;
                }
            }
            return null;
        }
    }
```

The `ItemBase` class is uncomplicated. We added some properties for common item attributes: name, description, weight, and value. The `InventoryBase` class has a constructor that requires a capacity value, which is used to initialize the array of items, effectively limiting the number of items in the container.

The `AddItem()` method adds an item to the array's first empty (`null`) index. Because items can be removed from any position, we must iterate over the array elements instead of just placing the added item in the last element blindly.

> **Note**: We could shift the items down an index when they are removed and always add new items to the end. There are often multiple correct ways to approach a problem! In our approach, removing items is fast, but adding items takes more time. The opposite would be true with shifting. There are always tradeoffs.

The method returns `true` if the item was added and `false` if not. The only reason an item would not be added is because the capacity has been reached.

The `RemoveItem` method takes an index, checks the bounds, and then gets the object at that index if it exists. The `null` check determines whether there is an item at that index. If so, we set the index element to `null` and return the item to the invoker. However, if the index is outside the bounds or there is no item at that index, we return a `null` value to indicate to the invoker that there is no item at that index.

### Write and Execute Test Code

In the UI project, let's add a test class to exercise our `ItemBase` and `InventoryBase`:

```csharp
using Atlas.RPG.Items;

namespace Atlas.RPG.UI;

public class Tests
{
    public static void RunBaseTests()
    {
        // create container with 2 slots
        var container = new InventoryBase(2);

        var item1 = new ItemBase {
            Name = "Item 1"
        };

        var item2 = new ItemBase {
            Name = "Item 2"
        };

        var item3 = new ItemBase {
            Name = "Item 3"
        };

        Console.WriteLine("Add Items Tests");
        Console.WriteLine($"Can add first item: {container.AddItem(item1)}");
        Console.WriteLine($"Can add second item: {container.AddItem(item2)}");
        Console.WriteLine($"Cannot add third item: {!container.AddItem(item3)}");
        
        Console.WriteLine("\nRemove Items Tests");
        var removed = container.RemoveItem(1);
        Console.WriteLine($"Can remove item: {removed != null}");
        Console.WriteLine($"Removed expected item: {removed == item2}");
        Console.WriteLine($"Removed slot is now null: {container.RemoveItem(1) == null}");
    }
}
```

We set up a simple container scenario with 2 slots in the method. Then, we tested adding and removing items with both the "happy path" of valid usage and the error cases, such as exceeding the capacity. We did not want to crash the program, so we used defensive code.

Finally, in our `Program.cs` file, we can run the test code:

```csharp
using Atlas.RPG.UI;

Tests.RunBaseTests();
```

The output should look like this:

```markdown
Add Items Tests
Can add first item: True
Can add second item: True
Cannot add third item: True

Remove Items Tests
Can remove item: True
Removed expected item: True
Removed slot is now null: True
```

## Conclusion

With our two projects, base classes and test code, we are confident that the basic functionality is working. We are now ready to extend these classes using inheritance to achieve additional functionality and effects.