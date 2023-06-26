using System.Drawing;
using System.Numerics;

namespace Quoridor
{
    public class Game
    {
        public Board board { get; set; }
        private List<Player> players;
        private Dictionary<Player, Point> previousPlayerPosition = new();
        private Player playerOnTurn;

        public Game(int size)
        {
            board = new Board(9);
            players = new();
        }
        public void Start()
        {
            switch(players.Count)
            {
                case 2:StartTwoPlayers();
                    break;
                case 4:StartTwoPlayers(); break;
            }
        }
        public void Move(Player player,Move move)
        {
            if (move.isWall)
            {
                PlaceWall(move.X, move.Y, move.horizontal ? WallOrientation.HORIZONTAL : WallOrientation.VERTICAL);
            }
            else
            {
                MovePlayer(player,move.X, move.Y);
            }
            
        }

        private void MovePlayer(Player player,int x,int y)
        {
            var prev = previousPlayerPosition[player];

            board[prev.X, prev.Y] = new EmptySquare();
            board[x * 2, y * 2] = player;
            previousPlayerPosition[player] = new Point(x * 2, y * 2);
        }

        private void PlaceWall(int x, int y,WallOrientation orientation)
        {
            Wall wall = new Wall();
            wall.Start = new Point(x, y);
            if (orientation==WallOrientation.HORIZONTAL)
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
            previousPlayerPosition.Add(players[0],new Point(0,8));
            previousPlayerPosition.Add(players[1],new Point(16,8));
            playerOnTurn = players[0];

           
        }
        private void StartFourPlayers()
        {

        }
    }
}