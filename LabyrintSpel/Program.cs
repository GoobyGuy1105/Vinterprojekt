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

static void Main()
    {
        bool GameOn = true;
        while (GameOn == true)
        {
            
        }

    static void RitaMaze(char[,] map)
    {
        for (int i = 0; i < map.GetLength(0); i++)
        {
            
        }
    }
}
}



