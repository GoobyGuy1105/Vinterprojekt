/*
skapa kartan
rita spelaren med positionen
spelStart blir sant

Medans spelStart är sant (While)
{
    cleara skärmen
    rita kartan (med spelaren i sin position)
    sätt fiende position
    read key press (flytta spelaren med WASD genom att updattera playerX och Y med newX och newY)
     IF square at (newX, newY) inte är en vägg
         flytta spelaren dit
    ANNARS
         flytta ej spelaren dit

    IF spelare står vid utgången
        visa "You escaped!"
        gameRunning = false
END WHILE
}
*/

using System.Data;

public class Spelare
{
      static void RitaMaze(char[,] map, int playerX, int playerY)
    {
        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int col = 0; col < map.GetLength(1); col++)
            {
                if (row == playerY && col == playerX)
                {
                    Console.Write("@");
                }
                else
                {
                    Console.Write(map[row, col]);
                }
            }
            Console.WriteLine();
        }
    }
static void Main()
    {
        int playerX = 1;
        int playerY = 1;
        bool GameOn = false;
        char[,] map = 
        {
            {'#', '#', '#', '#', '#', '#', '#'},
            {'X', ' ', ' ',' ', ' ', ' ', ' ',},
            {'#', '#', '#', '#', '#', '#', '#'},
        };
        RitaMaze(map, playerX, playerY);
        while (GameOn == true)
        {
            
        }
        Console.ReadLine();
    }
}



