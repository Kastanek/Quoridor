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
        #region Fields
        /// <summary>
        /// Number of squares in a row/column
        /// </summary>
        private readonly int n;
        /// <summary>
        /// Board represented as an 2D Array of GameEntities
        /// </summary>
        public GameEntity[,] board { get; set; }

        #endregion

        #region Conctructors
        public Board(int n)
        {
            this.n = n;
            Reset();

        }
        public Board()
        {

        }
        #endregion

        #region Methods
        /// <summary>
        /// Indexer for board
        /// </summary>
        /// <param name="x">X-coordinate</param>
        /// <param name="y">Y-Coordinate</param>
        /// <returns>GameEnttiy object on X and Y coordinates</returns>
        /// <exception cref="IndexOutOfRangeException">Coordinates out of range</exception>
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

        /// <summary>
        /// Size of the Board
        /// Board is always Perfect square
        /// </summary>
        /// <returns>integer that is Board size</returns>
        public int size()
        {
            return board.GetLength(0);
        }

        /// <summary>
        /// Prints board to the console
        /// For Debug purposes
        /// </summary>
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
        /// <summary>
        /// Resets the Board to its initial stata
        /// </summary>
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
        #endregion
    }
}
