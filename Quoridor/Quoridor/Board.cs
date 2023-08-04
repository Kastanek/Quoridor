using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quoridor
{

    /// <summary>
    /// Represents the board of the game.
    /// </summary>
    public class Board
    {
        private readonly int n;
        public GameEntity[,] board { get; set; }

        public Board(int n)
        {
            this.n = n;
            Reset();

        }
        public Board()
        {

        }

        public GameEntity this[int x, int y]
        {
            get
            {
              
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
                    Console.Write(entity);
                    if (j < board.GetLength(1) - 1)
                    {
                        Console.Write(" "); 
                    }
                }
                Console.WriteLine();
            }

        }
        public void Reset()
        {
           
            this.board = new GameEntity[n * 2 - 1, n * 2 - 1];
            for (int i = 0; i < n * 2 - 1; i++)
            {
                for (int j = 0; j < n * 2 - 1; j++)
                {
                    if (i % 2 == 0 && j % 2 == 0) board[i, j] = EmptySquare.Instance;
                    else if (i % 2 == 1 && j % 2 == 1) board[i, j] = EmptyWall.Instance;
                    else board[i, j] = EmptyWall.Instance;
                }
            }
        }

        public IEnumerable<GameEntity> GetLineByLine()
        {
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    yield return board[i, j];
                }
            }
        }

    }

}
