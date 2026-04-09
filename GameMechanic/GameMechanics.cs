//Commit: "Add pass by value, ref, and out method"
public class GameMechanics
{
    // Pass by VALUE
    public void TryModifyScore(int score)
    {
        score += 100;
        Console.WriteLine($"Inside method (value): {score}");
    }

    // Pass by REF
    public void ModifyScoreRef(ref int score)
    {
        score += 100;
        Console.WriteLine($"Inside method (ref): {score}");
    }

    //Pass by OUT
    public bool OpenTreasureChest(out string treasure, out int goldAmount)
    {
        Random rand = new Random();
        if (rand.Next(2) == 1)
        {
            treasure = "Golden Sword";
            goldAmount = 200;
            return true;
        }
        else
        {
            treasure = "Nothing";
            goldAmount = 0;
            return false;
        }
    }
}
