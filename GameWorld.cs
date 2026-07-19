namespace FountainOfObjects;

public class GameWorld
{
    public RoomType[,] Rooms { get; }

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
    }
}

public enum RoomType {Normal, Entrance, Fountain}