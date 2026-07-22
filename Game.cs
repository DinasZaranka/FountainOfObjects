using System.Security.Cryptography;

namespace FountainOfObjects;

public class Game
{
    public Player Player { get; }
    public GameWorld GameWorld { get; }
    private DateTime _startTime;
    private DateTime _endTime;
    private TimeSpan _gameTime;
    

    public Game(WorldSize size)
    {
        Player = new Player();
        GameWorld = new GameWorld(size);
        _startTime = DateTime.Now;
    }

    public void Run()
    {
        while (!Won && Player.IsAlive)
        {
            TakeTurn();
        }

        if (Won)
        {
            _endTime = DateTime.Now;
            CalculateGameTime();
            ConsoleWriteHelper.WriteLineColor($"The Fountain of Objects has been reactivated, and you have escaped with your life!",ConsoleColor.Magenta);
            ConsoleWriteHelper.WriteLineColor($"Time elapsed: {GetGameTime()}.",ConsoleColor.Magenta);
            ConsoleWriteHelper.WriteLineColor("You win!",ConsoleColor.Green);
        }
        else
        {
            ConsoleWriteHelper.WriteLineColor("The Fountain of Objects was failed to be reactivated",ConsoleColor.Magenta);
            ConsoleWriteHelper.WriteLineColor($"{Player.DeathReason}, You lose!",ConsoleColor.Red);
        }
        
        
    }

    private void TakeTurn()
    {
        Console.WriteLine("--------------------------------------");
        Player.DisplayPosition();
        GameWorld.DisplaySpecialRoom(Player);
        Console.Write("What do you want to do? ");
        string? userChoice = Console.ReadLine();
        
        if(string.IsNullOrEmpty(userChoice)) return;
        
        RunCommand(userChoice);

        if (GameWorld.OnPit(Player))
        {
            Player.IsAlive = false;
            Player.DeathReason = "You fell into the pits";
        }
    }

    private bool Won
    {
        get
        {
            if (GameWorld.OnEntranceSquare(Player) && GameWorld.Fountain == Status.Enabled)
            {
                return true;
            }

            return false;
        }
    }

    
    
    private void RunCommand(string command)
    {
        command = command.ToLower();
        
        switch (command)
        {
            case "move north" :
                Player.Move("north", GameWorld.RowCount, GameWorld.ColumnCount);
                break;
            case "move east" :
                Player.Move("east", GameWorld.RowCount, GameWorld.ColumnCount);
                break;
            case "move south" :
                Player.Move("south", GameWorld.RowCount, GameWorld.ColumnCount);
                break;
            case "move west" :
                Player.Move("west", GameWorld.RowCount, GameWorld.ColumnCount);
                break;
            case "enable fountain" :
                EnableFountain();
                break;
            case "disable fountain" :
                DisableFountain();
                break;
            default:
                ConsoleWriteHelper.WriteLineColor("I don't recognize that command, try again.", ConsoleColor.Red);
                break;
        }
    }
    private void EnableFountain()
    {
        if (GameWorld.OnFountainSquare(Player))
        {
            GameWorld.Fountain = Status.Enabled;
        }
        else
        {
            ConsoleWriteHelper.WriteLineColor("You are not in the fountain room!",ConsoleColor.Red);
        }
    }

    private void DisableFountain()
    {
        if (GameWorld.OnFountainSquare(Player))
        {
            GameWorld.Fountain = Status.Disabled;
        }
        else
        {
            ConsoleWriteHelper.WriteLineColor("You are not in the fountain room!",ConsoleColor.Red);
        }
    }

    private void CalculateGameTime()
    {
        _gameTime = _endTime - _startTime;
    }

    private string GetGameTime()
    {
        if (_gameTime.Hours > 0)
            return $"{_gameTime.Hours} hour/s {_gameTime.Minutes} minute/s and {_gameTime.Seconds} second/s";
        if (_gameTime.Minutes > 0)
            return $"{_gameTime.Minutes} minute/s and {_gameTime.Seconds} second/s";
        
        return $"{_gameTime.Seconds} seconds";
    }
    
}