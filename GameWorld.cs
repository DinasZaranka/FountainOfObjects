namespace FountainOfObjects;

public class GameWorld
{
    public RoomType[,] Rooms { get; }
    public Status Fountain { get; set; }

    public GameWorld()
    {
        Rooms = new RoomType[4, 4];
        
        //Initialization
        for(int row = 0; row < Rooms.GetLength(0); row++)
        {
            for (int col = 0; col < Rooms.GetLength(1); col++)
            {
                Rooms[row, col] = RoomType.Normal;
            }
        }
        
        //Special rooms
        Rooms[0, 0] = RoomType.Entrance;
        Rooms[0, 2] = RoomType.Fountain;
        Fountain = Status.Disabled;
    }

    public void DisplaySpecialRoom(Player player)
    {
        if (Rooms[player.PositionRow, player.PositionCol] == RoomType.Entrance)
        {
            ConsoleWriteHelper.WriteLineColor("You see light coming from the cavern entrance",ConsoleColor.Yellow);
        }
        
        if (Rooms[player.PositionRow, player.PositionCol] == RoomType.Fountain)
        {
            if (Fountain == Status.Disabled)
            {
                ConsoleWriteHelper.WriteLineColor("You hear water dripping in this room. The Fountain of Objects is here!",ConsoleColor.Cyan);
            }
            else
            {
                ConsoleWriteHelper.WriteLineColor("You hear the rushing waters from the Fountain of Objects. It has been reactivated!",ConsoleColor.Cyan);
            }
            
        }
    }

    public bool OnFountainSquare(Player player)
    {
        if (Rooms[player.PositionRow, player.PositionCol] == RoomType.Fountain) return true;

        return false;
    }

    public bool OnEntranceSquare(Player player)
    {
        if (Rooms[player.PositionRow, player.PositionCol] == RoomType.Entrance) return true;

        return false;
    }
    
}

public enum RoomType {Normal, Entrance, Fountain}
public enum Status {Enabled, Disabled}