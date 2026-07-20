namespace FountainOfObjects;
public class Player
{
    public int PositionRow { get; set; }
    public int PositionCol { get; set; }
    public bool IsAlive { get; set; } = true;
    public string DeathReason { get; set; } = "";
    
    public Player()
    {
    }

    public void DisplayPosition()
    {
        ConsoleWriteHelper.WriteLineColor($"You are in the room at (Row={PositionRow}, Column={PositionCol})",ConsoleColor.Blue);
    }

    public void Move(string position, int maxRow, int maxColumn)
    {
        switch (position)
        {
            case "north" :
                ChangePosition(-1, 0, maxRow, maxColumn);
                break;   
            case "east" :
                ChangePosition(0, 1, maxRow, maxColumn);
                break;
            case "south" :
                ChangePosition(1, 0, maxRow, maxColumn);
                break;
            case "west" :
                ChangePosition(0, -1, maxRow, maxColumn);
                break;
        }
        
    }

    private void ChangePosition(int newRow, int newCol, int maxRow, int maxColumn)
    {
        if (PositionRow + newRow >= 0 && PositionCol + newCol >= 0 && PositionRow + newRow < maxRow && PositionCol + newCol < maxColumn)
        {
            PositionRow += newRow;
            PositionCol += newCol;
            return;
        }


        ConsoleWriteHelper.WriteLineColor("Illegal move!", ConsoleColor.Red);
    }

}
