using System;

namespace MineSweeper;

public class GameBoard
{
   public MineFieldElement[,] fieldElement = new MineFieldElement[9, 9];

   public int mineAmount = 8;

    public GameBoard() {
        int i = 0;
        int j = 0;

        for (i = 0; i <= 8; i++) //goes through our rows
        {
            for (j = 0; j <= 8; j++) // goes through our columns
            {
                 fieldElement[i,j] = new MineFieldElement(); //adds the element to the position
            }
        }

        Random rand = new Random();

        int placedMines = 0;
        while (placedMines < mineAmount)
        {
            int randRow = rand.Next(0, 9);
            int randCol = rand.Next(0, 9);

            if (!fieldElement[randRow, randCol].mineField)
            {
                fieldElement[randRow, randCol].mineField = true;
                
                placedMines++;
            }
            
 
        }
    }
}