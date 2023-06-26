using System.Drawing;
using System.Numerics;

namespace Quoridor
{
    public class Game
    {
        public Board board { get; set; }
        private List<Player> players;
        private Dictionary<Player, Point> previousPlayerPosition = new();
        //private Dictionary <>
        private Player playerOnTurn;

        public Game(int size)
        {
            board = new Board(9);
            players = new();
        }
        public void Start()
        {
            switch (players.Count)
            {
                case 2: StartTwoPlayers(); break;
                case 4: StartTwoPlayers(); break;
            }
        }


        public bool MovePlayer(Player player, int x, int y)
        {
            try
            {
                //retrieve curernt position of the player
                var prev = previousPlayerPosition[player];

                //check if the move is valid
                if (!checkMoveDistance(previousPlayerPosition[player], x, y)) return false;
                if (!checkForWall(previousPlayerPosition[player], x, y)) return false;

                //make the move
                board[prev.X, prev.Y] = new EmptySquare();
                board[x, y] = player;
                previousPlayerPosition[player] = new Point(x, y);

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error ocurred:\n{e.Message}");
                return false;
            }
        }
        private bool checkMoveDistance(Point prev, int x, int y)
        {
            //if (Math.Abs(prev.X - x) > 2) return false;
            //if (Math.Abs(prev.X - x) == 2)
            //{
            //    if (Math.Abs(prev.Y - y) >= 2) return false;
            //    return true;
            //}
            //if (Math.Abs(prev.Y - y) == 2) return true;
            //return false;

            int deltaX = Math.Abs(prev.X - x);
            int deltaY = Math.Abs(prev.Y - y);

            if (deltaX > 2) return false;

            if (deltaX == 2) return deltaY < 2;

            return deltaY == 2;
        }
        private bool checkForWall(Point prev, int x, int y)
        {
            int potentialWallX;
            int potentialWallY;

            if (prev.X == x)
                potentialWallX = x;
            else if (prev.X > x)
                potentialWallX = prev.X - 1;
            else
                potentialWallX = prev.X + 1;

            if (prev.Y == y)
                potentialWallY = y;
            else if (prev.Y > y)
                potentialWallY = prev.Y - 1;
            else
                potentialWallY = prev.Y + 1;



            if (board[potentialWallX, potentialWallY] is Wall) return false;

            return true;
        }


        public void PlaceWall(int x, int y, WallOrientation orientation)
        {
            Wall wall = new Wall();
            wall.Start = new Point(x, y);
            if (orientation == WallOrientation.HORIZONTAL)
            {
                wall.Orientation = WallOrientation.HORIZONTAL;
                board[y * 2 + 1, x * 2] = wall;
                board[y * 2 + 1, x * 2 + 1] = wall;
                board[y * 2 + 1, x * 2 + 2] = wall;
            }
            else
            {
                wall.Orientation = WallOrientation.VERTICAL;
                board[y * 2 + 2, x * 2 + 1] = wall;
                board[y * 2 + 1, x * 2 + 1] = wall;
                board[y * 2, x * 2 + 1] = wall;
            }
        }
        public void AddPlayer(Player player)
        {
            players.Add(player);
        }
        public void Print()
        {
            board.PrintBoard();
        }
        private void StartTwoPlayers()
        {
            board[0, 8] = players[0];
            board[16, 8] = players[1];
            previousPlayerPosition.Add(players[0], new Point(0, 8));
            previousPlayerPosition.Add(players[1], new Point(16, 8));
            playerOnTurn = players[0];


        }
        private void StartFourPlayers()
        {

        }
    }
}