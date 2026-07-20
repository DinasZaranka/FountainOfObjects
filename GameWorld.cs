namespace FountainOfObjects;

public class GameWorld
{
    private readonly RoomType[,] _rooms;
    public Status Fountain { get; set; }
    private readonly WorldSize _size;
    public int RowCount { get; }
    public int ColumnCount { get; }

    public GameWorld(WorldSize size)
    {
        _size = size;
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

        _rooms = new RoomType[RowCount, ColumnCount];
        
        //Initialization
        for(int row = 0; row < _rooms.GetLength(0); row++)
        {
            for (int col = 0; col < _rooms.GetLength(1); col++)
            {
                _rooms[row, col] = RoomType.Normal;
            }
        }
        
        SetSpecialRoomTypes();
        Fountain = Status.Disabled;
    }
    
    private void SetSpecialRoomTypes()
    {
        switch (_size)
        {
            case WorldSize.Small:
                _rooms[0, 0] = RoomType.Entrance;
                _rooms[0, 2] = RoomType.Fountain;
                _rooms[1, 2] = RoomType.Pit;
                break;
            case WorldSize.Medium:
                _rooms[5, 0] = RoomType.Entrance;
                _rooms[2, 4] = RoomType.Fountain;
                _rooms[1, 2] = RoomType.Pit;
                _rooms[3, 0] = RoomType.Pit;
                break;
            case WorldSize.Large:
                _rooms[3, 7] = RoomType.Entrance;
                _rooms[4, 2] = RoomType.Fountain;
                _rooms[1, 5] = RoomType.Pit;
                _rooms[3, 5] = RoomType.Pit;
                _rooms[2, 3] = RoomType.Pit;
                _rooms[1, 7] = RoomType.Pit;
                break;
        }
    }
    
    public void DisplaySpecialRoom(Player player)
    {
        if (_rooms[player.PositionRow, player.PositionCol] == RoomType.Entrance)
        {
            ConsoleWriteHelper.WriteLineColor("You see light coming from the cavern entrance",ConsoleColor.Yellow);
        }
        
        if (_rooms[player.PositionRow, player.PositionCol] == RoomType.Fountain)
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
        
        if(AdjacentTo(player,RoomType.Pit))
        {
            ConsoleWriteHelper.WriteLineColor("You feel a draft. There is a pit in a nearby room",ConsoleColor.DarkRed);
        }
    }

    public bool OnFountainSquare(Player player) => _rooms[player.PositionRow, player.PositionCol] == RoomType.Fountain;

    public bool OnEntranceSquare(Player player) => _rooms[player.PositionRow, player.PositionCol] == RoomType.Entrance;

    public bool OnPit(Player player) => _rooms[player.PositionRow, player.PositionCol] == RoomType.Pit;

    private RoomType GetRoomTypeAtLocation(int row, int col, RoomType roomType) => OnTheMap(row, col) ? _rooms[row, col] : RoomType.OffTheMap;
    private bool AdjacentTo(Player player, RoomType roomType)
    {
        if (GetRoomTypeAtLocation(player.PositionRow, player.PositionCol, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow+1, player.PositionCol, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow-1, player.PositionCol, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow, player.PositionCol+1, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow, player.PositionCol-1, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow+1, player.PositionCol+1, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow+1, player.PositionCol-1, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow-1, player.PositionCol+1, roomType) == roomType) return true;
        if (GetRoomTypeAtLocation(player.PositionRow-1, player.PositionCol-1, roomType) == roomType) return true;

        return false;
    }

    private bool OnTheMap(int row, int col) => row >= 0 && row < _rooms.GetLength(0) && col >= 0 && col < _rooms.GetLength(1);
}

public enum RoomType {Normal, Entrance, Fountain, Pit, OffTheMap}
public enum Status {Enabled, Disabled}