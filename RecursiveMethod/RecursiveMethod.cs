//Commit: "Add recursive puzzle methods"
public class RecursiveMethod
{
    //Fibonacci (recursive)
    public static int CalculateFibonacci(int n)
    {
        if (n == 0) return 0;
        if (n == 1) return 1;
        return CalculateFibonacci(n - 1) + CalculateFibonacci(n - 2);
    }

    //Countdown timer (recursive)
    public static void BattleCountdown(int seconds)
    {
        if(seconds < 0) return;
        Console.WriteLine(seconds);
        BattleCountdown(seconds - 1);
    }

    //Power level calculation (recursive)
    public static int CalculatePowerLevel(int baseStrength, int level)
    {
        if (level == 0) return 1;
        return baseStrength * CalculatePowerLevel(baseStrength, level - 1);
    }
}
