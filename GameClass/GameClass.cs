//Commit: "Implement method overloading and optional parameters"
// Note: this project intentionally does not declare assembly attributes in source.
public class GameClass
{
    // Attack overloading
    public void Attack(string enemyName)
    {
        Console.WriteLine($"You attacked {enemyName} for 10 damage!");
    }

    public void Attack(string enemyName, int damage)
    {
        Console.WriteLine($"You attacked {enemyName} for {damage} damage!");
    }

    public void Attack(string enemyName, string weaponName, int damage)
    {
        Console.WriteLine($"You attacked {enemyName} with {weaponName} for {damage} damage!");
    }

    //Move overloading
    public void Move(string direction)
    {
        Console.WriteLine($"You moved {direction}");
    }

    public void Move(string direction, int steps)
    {
        Console.WriteLine($"You moved {direction} {steps} steps");
    }

    // Optional & Named Parameters (part 5)
    public void StartQuest(string questName, int difficulty = 1, int rewardGold = 50, string questGiver = "Unknown")
    {
        Console.WriteLine($"\nQuest: {questName}");
        Console.WriteLine($"Difficulty: {difficulty}");
        Console.WriteLine($"Reward: {rewardGold} gold");
        Console.WriteLine($"Given by: {questGiver}");
    }
}
