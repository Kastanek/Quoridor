using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{
   public class Board
    {
        private GameEntity[,] board;

        public Board(int size)
        {
            this.board = new GameEntity[size * 2 - 1, size * 2 - 1];
            for (int i = 0; i < size * 2 - 1; i++)
            {
                for (int j = 0; j < size * 2 - 1; j++)
                {
                    if (i % 2 == 0 && j % 2 == 0) board[i, j] = new EmptySquare();
                    else if (i % 2 == 1 && j % 2 == 1) board[i, j] = new EmptyWall();
                    else board[i, j] = new EmptyWall();
                }
            }
        }
        public void PrintBoard()
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    GameEntity entity = board[i, j];
                    Console.Write(entity); // This assumes that the GameEntity class has a suitable ToString method
                    if (j < board.GetLength(1) - 1)
                    {
                        Console.Write(" "); // separator for readability
                    }
                }
                Console.WriteLine();
            }

        }
        public int size()
        {
            return board.GetLength(0);
        }
    }
}
