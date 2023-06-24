using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{


    public class Board
    {
        public GameEntity[,] board { get; }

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
        public Board()
        {

        }

        public GameEntity this[int x, int y]
        {
            get
            {
                // You can add additional checks here to ensure the index is within the bounds of the array
                if (x >= 0 && x < board.GetLength(0) && y >= 0 && y < board.GetLength(1))
                {
                    return board[x, y];
                }
                else
                {
                    throw new IndexOutOfRangeException("Index out of range.");
                }
            }
            set
            {
                // You can add additional checks here to ensure the index is within the bounds of the array
                if (x >= 0 && x < board.GetLength(0) && y >= 0 && y < board.GetLength(1))
                {
                    board[x, y] = value;
                }
                else
                {
                    throw new IndexOutOfRangeException("Index out of range.");
                }
            }
        }

        //public Board() {
        //    int size = 9;
        //    this.board = new GameEntity[size * 2 - 1][];
        //    for (int i = 0; i < size * 2 - 1; i++)
        //    {
        //        this.board[i] = new GameEntity[size * 2 - 1];
        //        for (int j = 0; j < size * 2 - 1; j++)
        //        {
        //            if (i % 2 == 0 && j % 2 == 0) board[i][j] = new EmptySquare();
        //            else if (i % 2 == 1 && j % 2 == 1) board[i][j] = new EmptyWall();
        //            else board[i][j] = new EmptyWall();
        //        }
        //    }
        //}

        // ... rest of your code ...

        public int size()
        {
            return board.GetLength(0);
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
    }

}
