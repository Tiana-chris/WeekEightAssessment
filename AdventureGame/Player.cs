// Commit: "Add player class with basic methods"
using System;
using System.Collections.Generic;

public class Player
{
    public string? Name;
    public int Health = 100;
    public int Score = 0;
    public List<string> Inventory = new List<string>();

    //Add items to inventory (max 5 items)
    public bool AddItem(string item)
    {
        if (Inventory.Count >= 5)
        {
            Console.WriteLine("Inventory full!");
            return false;
        } 
        Inventory.Add(item);
        Console.WriteLine($"{item} added to inventory.");
        return true; 
            
    }

    //Display player stats
    public void DisplayStats()
    {
        Console.WriteLine($"\nName: {Name}");
        Console.WriteLine($"Health: {Health}");
        Console.WriteLine($"SCore: {Score}");
        Console.WriteLine("Inventory: " + (Inventory.Count > 0 ? string.Join(",", Inventory) : "Empty"));
    }

    // Reduce health, min 0
    public void TakeDamage(int damage)
    {
    Health -= damage;
    if (Health < 0) Health = 0;
    Console.WriteLine($"You took {damage} damage. Health is now {Health}");
    }

    // Heal, max 100
    public void Heal(int amount)
    {
        Health += amount;
        if (Health > 100) Health = 100;
        Console.WriteLine($"You healed {amount}. Health is now {Health}");
    }
}