public class Player
{
    public string Name;
    public int Number;
    public string position;
    public string team;
    public string Goal;
    public string Assist;

    public void GetInfo(string Name, int Number , string position ,string team)
    {
        Console.WriteLine($"Name : {Name}");
        Console.WriteLine($"Number: {Number}");
        Console.WriteLine($"Position: {position}");
        Console.WriteLine($"Team: {team}");
    }
    public void ScoreGoal(string Goal)
    {
        Console.WriteLine($"{Goal}!");
    }
    public void AssistGoal(string Assist)
    {
        Console.WriteLine($"{Assist}.");
    }
}