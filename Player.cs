namespace FountainOfObjects;
public class Player
{
    public bool[,] Position { get; set; }
    public int PositionRow { get; set; }
    public int PositionCol { get; set; }
    
    public Player()
    {
        Position = new bool[4, 4];
        
        //Initialization
        for(int row = 0; row < Position.GetLength(0); row++)
        {
            for (int col = 0; col < Position.GetLength(1); col++)
            {
                Position[row, col] = false;
            }
        }
        
        //Starting positiom
        Position[0, 0] = true;
    }

    public void DisplayPosition()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"You are in the room at (Row={PositionRow}, Column={PositionCol})");
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    public void Move(string position)
    {
        switch (position)
        {
            case "north" :
                ChangePosition(-1, 0);
                break;   
            case "east" :
                ChangePosition(0, 1);
                break;
            case "south" :
                ChangePosition(1, 0);
                break;
            case "west" :
                ChangePosition(0, -1);
                break;
        }
        
    }

    private void ChangePosition(int newRow, int newCol)
    {
        if (PositionRow + newRow >= 0 && PositionCol + newCol >= 0 && PositionRow + newRow < 4 && PositionCol + newCol < 4)
        {
            PositionRow += newRow;
            PositionCol += newCol;
            return;
        }

        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Illegal move!");
        Console.ForegroundColor = ConsoleColor.Gray;
    }

}
