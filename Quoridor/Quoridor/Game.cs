using System.Drawing;
using System.Numerics;

namespace Quoridor
{
    public class Game
    {
        public Board board { get; set; }
        private List<Player> players;
        // private Dictionary<Player, Point> previousPlayerPosition = new();
        private Dictionary<Player, int> destination = new();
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
                var prev = player.CurrentPosition;

                //check if the move is valid
                if (!checkMoveDistance(prev, x, y)) return false;
                if (!checkForWall(prev, x, y)) return false;

                //make the move
                board[prev.X, prev.Y] = new EmptySquare();
                board[x, y] = player;
                player.CurrentPosition = new Point(x, y);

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


        public bool PlaceWall(int x, int y, WallOrientation orientation)
        {
            //if (!CanPlaceWall(x, y, orientation)) return false;
            //Wall wall = new Wall();
            //wall.Middle = new Point(x, y);
            //if (orientation == WallOrientation.HORIZONTAL)
            //{
            //    wall.Orientation = WallOrientation.HORIZONTAL;
            //    board[y * 2 + 1, x * 2] = wall;
            //    board[y * 2 + 1, x * 2 + 1] = wall;
            //    board[y * 2 + 1, x * 2 + 2] = wall;
            //}
            //else
            //{
            //    wall.Orientation = WallOrientation.VERTICAL;
            //    board[y * 2 + 2, x * 2 + 1] = wall;
            //    board[y * 2 + 1, x * 2 + 1] = wall;
            //    board[y * 2, x * 2 + 1] = wall;
            //}
            //return true;

            //if (!CanPlaceWall(x, y, orientation)) return false;
            Wall wall = new Wall();
            wall.Middle = new Point(x, y);
            if (orientation == WallOrientation.HORIZONTAL)
            {
                wall.Orientation = WallOrientation.HORIZONTAL;
                board[x, y -1] = wall;
                board[x, y] = wall;
                board[x, y + 1] = wall;
            }
            else
            {
                wall.Orientation = WallOrientation.VERTICAL;
                board[x -1, y] = wall;
                board[x, y] = wall;
                board[x + 1, y] = wall;
            }
            return true;
        }
        private bool CanPlaceWall(int x, int y, WallOrientation orientation)
        {
            foreach (Player player in players)
            {
                if (!CanReachEnd(player, destination[player])) return false;
            }
            return true;

        }
        private bool CanReachEnd(Player player, int goalRow)
        {
            bool[,] visited = new bool[board.size(), board.size()];


            return DFS(player.CurrentPosition.X, player.CurrentPosition.Y, goalRow, visited);
        }

        private bool DFS(int x, int y, int destinationRow, bool[,] visited)
        {

            if (x < 0 || x >= board.size() || y < 0 || y >= board.size() || visited[x, y])
            {
                Console.WriteLine("Cannot place wall");
                return false;

            }


            visited[x, y] = true;


            if (x == destinationRow)
                return true;

            int[] dx = { 0, 2, 0, -2 };
            int[] dy = { 2, 0, -2, 0 };

            for (int direction = 0; direction < 4; direction++)
            {
                int newX = x + dx[direction];
                int newY = y + dy[direction];

                //if (newX > board.size() - 1 || newY > board.size() - 1)
                //    continue;

                if (checkMoveDistance(new Point(x, y), newX, newY) &&
                    checkForWall(new Point(x, y), newX, newY) &&
                    !(board[newX, newY] is Wall) &&
                    DFS(newX, newY, destinationRow, visited))
                {
                    return true;
                }
            }


            return false;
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
            players[0].CurrentPosition = new Point(0, 8);
            players[1].CurrentPosition = new Point(16, 8);
            destination.Add(players[0], 16);
            destination.Add(players[1], 0);
            //playerOnTurn = players[0];


        }
        private void StartFourPlayers()
        {

        }
    }
}