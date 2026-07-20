namespace FountainOfObjects;
public class Player
{
    public int PositionRow { get; set; }
    public int PositionCol { get; set; }
    
    public Player()
    {
    }

    public void DisplayPosition()
    {
        ConsoleWriteHelper.WriteLineColor($"You are in the room at (Row={PositionRow}, Column={PositionCol})",ConsoleColor.Blue);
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


        ConsoleWriteHelper.WriteLineColor("Illegal move!", ConsoleColor.Red);
    }

}
