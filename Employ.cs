
public class Employ
{
    public string Name;
    public string LastName;
    public int Age;
    public string Position;
    public decimal Salary;

    public decimal NewSalary;
    public void GetInfor(string Name , string LastName , int Age ,
    string Position , decimal Salary)
    {
        Console.WriteLine($"FirstName: {Name}");
        Console.WriteLine($"LastName: {LastName}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Position: {Position}");
        Console.WriteLine($"Salary: {Salary}");
    }
    public void AboutSalary(decimal NewSalary)
    {
        Console.WriteLine($"Set a new Salary: {NewSalary}");
    }
    public void NewInfo(string Name , string LastName , int Age ,string Position , decimal NewSalary)
    {
        Console.WriteLine($"FirstName: {Name}");
        Console.WriteLine($"LastName: {LastName}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Position: {Position}");
        Console.WriteLine($"Salary: {NewSalary}");
    }
}