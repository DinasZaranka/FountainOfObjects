namespace FountainOfObjects;

public class GameWorld
{
    public RoomType[,] Rooms { get; }
    public Status Fountain { get; set; }
    public WorldSize Size { get; }
    public int RowCount { get; }
    public int ColumnCount { get; }

    public GameWorld(WorldSize size)
    {
        Size = size;
        switch (size)
        {
            case WorldSize.Small:
                RowCount = 4;
                ColumnCount = 4;
                break;
            case WorldSize.Medium:
                RowCount = 6;
                ColumnCount = 6;
                break;
            case WorldSize.Large:
                RowCount = 8;
                ColumnCount = 8;
                break;
        }

        Rooms = new RoomType[RowCount, ColumnCount];
        
        //Initialization
        for(int row = 0; row < Rooms.GetLength(0); row++)
        {
            for (int col = 0; col < Rooms.GetLength(1); col++)
            {
                Rooms[row, col] = RoomType.Normal;
            }
        }
        
        SetSpecialRoomTypes();
        Fountain = Status.Disabled;
    }
    
    private void SetSpecialRoomTypes()
    {
        switch (Size)
        {
            case WorldSize.Small:
                Rooms[0, 0] = RoomType.Entrance;
                Rooms[0, 2] = RoomType.Fountain;
                break;
            case WorldSize.Medium:
                Rooms[5, 0] = RoomType.Entrance;
                Rooms[2, 4] = RoomType.Fountain;
                break;
            case WorldSize.Large:
                Rooms[3, 7] = RoomType.Entrance;
                Rooms[4, 2] = RoomType.Fountain;
                break;
        }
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