
Console.WriteLine("Create a User\n");

User user = new();

// Name

Console.Write("Enter a name: ");
string? chosenName = Console.ReadLine();

if (chosenName?.Length == 0)
{
    Console.WriteLine("\nPlease enter a name!");
    return;
}

Console.WriteLine($"Setting name to \"{chosenName}\"...");
user.SetName($"{chosenName}");

// Age

Console.Write("\nEnter an age: ");

if (int.TryParse(Console.ReadLine(), out int age))
{
    Console.WriteLine($"Setting age to \"{age}\"...");
    user.SetAge(age);
}
else
{
    Console.WriteLine("\nInvalid age!");
    return;
}

// Email

Console.Write("\nEnter an email: ");
string? chosenEmail = Console.ReadLine();

if (chosenEmail?.Length == 0)
{
    Console.WriteLine("\nPlease enter an email!");
    return;
}

Console.WriteLine($"Setting email to \"{chosenEmail}\"...");
user.SetEmail($"{chosenEmail}");

// Display Information

Console.WriteLine("\nHere is your created user:");

Console.WriteLine($"\tName: {user.GetName()}");
Console.WriteLine($"\tAge: {user.GetAge()}");
Console.WriteLine($"\tEmail: {user.GetEmail()}");

public struct User(string name, int age, string email)
{
    string Name = name;
    public void SetName(string newName)
    {
        Name = newName;
    }
    public readonly string GetName() => Name;


    int Age = age;
    public void SetAge(int newAge)
    {
        Age = newAge;
    }
    public readonly int GetAge() => Age;

    string Email = email;
    public void SetEmail(string newEmail)
    {
        Email = newEmail;
    }
    public readonly string GetEmail() => Email;

    public readonly void Display()
    {
        Console.WriteLine($"User {{ Name: {Name}, Age: {Age}, Email: {Email} }}");
    }
}
