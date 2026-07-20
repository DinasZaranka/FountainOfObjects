using FountainOfObjects;

Console.WriteLine("Please select the game world size:");
Console.WriteLine("1. Small (4x4)");
Console.WriteLine("2. Medium (6x6)");
Console.WriteLine("3. Large (8x8)");

int userChoice = GetInput(1,3);

WorldSize size = userChoice switch
{
    1 => WorldSize.Small,
    2 => WorldSize.Medium,
    3 => WorldSize.Large
};

Game game = new Game(size);
game.Run();


int GetInput(int minInterval, int maxInterval)
{
    while (true)
    {
        Console.Write("Please enter your choice: ");
        int.TryParse(Console.ReadLine(), out int input);
        if (input <= maxInterval && input >= minInterval) return input;
    }
}

public enum WorldSize {Small, Medium, Large}
