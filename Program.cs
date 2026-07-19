using FountainOfObjects;

Player player = new Player();

player.DisplayPosition();
player.Move("south");
player.DisplayPosition();
player.Move("north");
player.DisplayPosition();
player.Move("north");
player.DisplayPosition();

Console.WriteLine();
player.Move("east");
player.DisplayPosition();
player.Move("east");
player.DisplayPosition();
player.Move("east");
player.DisplayPosition();
player.Move("east");
player.DisplayPosition();
player.Move("east");
player.DisplayPosition();