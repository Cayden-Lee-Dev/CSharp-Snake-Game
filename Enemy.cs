using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Snake
{
    internal class Enemy
    {
        List<Position> enemiesList;
        Board mainBoard;
        public Enemy(int size, Board mainBoard)
        {
            this.mainBoard = mainBoard;
            enemiesList = new List<Position>();
            for (int i = 0; i < size; i++)
            {
                int rowNo, colNo;

                //Generate an apple at random position but not duplicated
                do
                {
                    //Generate a random number between 1 and MaxRowNo
                    rowNo = (new Random()).Next(1, mainBoard.getMaxRowNo() + 1);

                    //Generate a random number between 1 and MaxColNo
                    colNo = (new Random()).Next(1, mainBoard.getMaxColNo() + 1);

                } while (isDuplicate(rowNo, colNo) == true);

                enemiesList.Add(new Position(rowNo, colNo));
            }

        }

        private Boolean isDuplicate(int row, int col)
        {
            Boolean result = false;

            for (int i = 0; i < enemiesList.Count; i++)
            {
                if (enemiesList[i].getRowNo() == row && enemiesList[i].getColNo() == col)
                    result = true;
            }

            return result;
        }

        public void draw()
        {
            for (int i = 0; i < enemiesList.Count; i++)
            {
                mainBoard.draw(enemiesList[i], Properties.Resources.Muckmaw);
            }
        }

        public bool CheckHitsEnemy(Position snakeHead)
        {
            for (int i = 0; i < enemiesList.Count; i++)
            {
                if (snakeHead.getRowNo() == enemiesList[i].getRowNo() &&
                    snakeHead.getColNo() == enemiesList[i].getColNo())
                {
                    return true;
                }
            }
            return false;
        }


    }
}
