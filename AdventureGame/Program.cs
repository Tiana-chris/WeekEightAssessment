// Commit: "Build main menu integrating all features"

public class Game
{
    private GameClass gameClass = new GameClass();

    public void Attack(string enemyName)
    {
        gameClass.Attack(enemyName);
    }

    public void Attack(string enemyName, int damage)
    {
        gameClass.Attack(enemyName, damage);
    }

    public void Attack(string enemyName, string weaponName, int damage)
    {
        gameClass.Attack(enemyName, weaponName, damage);
    }

    public void Move(string direction)
    {
        gameClass.Move(direction);
    }

    public void Move(string direction, int steps)
    {
        gameClass.Move(direction, steps);
    }

    public void StartQuest(string questName, int difficulty = 1, int rewardGold = 50, string questGiver = "Unknown")
    {
        gameClass.StartQuest(questName, difficulty, rewardGold, questGiver);
    }
}

public static class Puzzle
{
    public static int CalculateFibonacci(int n)
    {
        return RecursiveMethod.CalculateFibonacci(n);
    }

    public static void BattleCountdown(int seconds)
    {
        RecursiveMethod.BattleCountdown(seconds);
    }

    public static int CalculatePowerLevel(int baseStrength, int level)
    {
        return RecursiveMethod.CalculatePowerLevel(baseStrength, level);
    }
}

public class MainProgram
{
    static void Main()
    {
        Console.WriteLine("=== TEXT ADVENTURE GAME ===");
        Console.Write("Enter your name: ");
        string? name = Console.ReadLine();

        Player player = new Player { Name = name };
        Game game = new Game();
        GameMechanics mechanics = new GameMechanics();

        while (true)
        {
            Console.WriteLine("\n=== Main Menu ===");
            Console.WriteLine("1. View Stats");
            Console.WriteLine("2. Attack Enemy");
            Console.WriteLine("3. Move");
            Console.WriteLine("4. Open Treasure Chest");
            Console.Write("5. Start Quest (Optional Parameters)");
            Console.WriteLine("6. Solve Fibonacci Puzzle");
            Console.WriteLine("7. Battle Countdown");
            Console.WriteLine("8. Check Power Level");
            Console.WriteLine("9. Test Pass by Value/Ref");
            Console.WriteLine("10. Exit");

            Console.WriteLine("Choice: ");
            int choice;
            if (! int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input. Try again");
                continue;
            }

            switch (choice)
            {
                case 1:
                player.DisplayStats();
                break;

                case 2: 
                Console.Write("Enemy name: ");
                string? enemy = Console.ReadLine();

                Console.WriteLine("1. Basic Attack 2. Attack with Damage  3. Attack with Weapon");
                int attackChoice = int.Parse(Console.ReadLine());
                if (attackChoice == 1)
                game.Attack(enemy);
                else if 
                (attackChoice == 2)
                    {
                        Console.Write("Damage: ");
                        int dmg = int.Parse(Console.ReadLine());
                        game.Attack(enemy, dmg);
                    }
                    else
                    {
                        Console.Write("Weapon: ");
                        string? weapon = Console.ReadLine();
                        Console.Write("Damage: ");
                        int dmg = int.Parse(Console.ReadLine());
                        game.Attack(enemy, weapon, dmg);
                    }
                    break;

                    case 3: 
                    Console.Write("Direction: ");
                    string dir = Console.ReadLine()!;
                    Console.Write("Steps (Optional, leave empty for 1): ");
                    string? stepsInput = Console.ReadLine();
                   
                    if (int.TryParse(stepsInput, out int steps))
                    game.Move(dir,steps);
                    else
                    game.Move(dir);
                    break;

                    case 4:
                    if (mechanics.OpenTreasureChest(out string treasure, out int gold))
                    {
                        Console.WriteLine($"You found {treasure} and {gold} gold!");
                        player.Score += gold;
                    }
                    else
                    Console.WriteLine("Chest failed to open!");
                    break;

                    case 5:
                    //Demonstrate all 4 styles of optional/names parameters

                    Console.WriteLine("\nStarting Quests:");
                    game.StartQuest("Rescue Princess", 5, 500, "King"); //all parameters

                    game.StartQuest("Find Lost Cat"); // Only required

                    game.StartQuest(rewardGold: 300, questName: "Steal Jewel", questGiver: "Thief Guild"); // named

                    game.StartQuest("Slay Dragon", rewardGold: 1000);  // mix positional + named
                    break;

                    case 6:
                    Console.WriteLine($"Fibonacci(10) = {Puzzle.CalculateFibonacci(10)}");
                    break;

                    case 7:
                    Console.WriteLine("Countdown before boss battle:");
                    Puzzle.BattleCountdown(5);
                    break;

                    case 8:
                    Console.WriteLine($"Power Level (base 2, level 5) = {Puzzle.CalculatePowerLevel(2, 5)}");
                    break;

                    case 9:
                    Console.WriteLine($"\nOriginal Score: {player.Score}");
                    mechanics.TryModifyScore(player.Score);
                    Console.WriteLine($"After ref method: {player.Score}");
                    break;

                    case 10:
                    Console.WriteLine("Exiting game...");
                    return;
                    default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}
