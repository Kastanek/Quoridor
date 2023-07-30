using System;
using System.Drawing;
using System.Numerics;

namespace Quoridor
{
    public struct Destination
    {
        public int? row { get; init; }
        public int? col { get; init; }

        public Destination(int? row, int? col)
        {
            this.row = row;
            this.col = col;
        }
    }
    public class Game
    {

        public Board board { get; }
        public Player? winner { get; private set; }
        public Player[] players { get; }
        private Player playerOnTurn;
        private List<Color> colors = new List<Color>() { Color.Black, Color.LightBlue, Color.SandyBrown, Color.Gray };
        private Destination[] destinations = new Destination[]
        {
                 new Destination(16, null),
                 new Destination(null, 0),
                 new Destination(0, null),
                 new Destination(null,16)
        };
        private Point[] starters = new Point[]
       {
                 new Point(0,8),
                 new Point(8,16),
                 new Point(16, 8),
                 new Point(8, 0)
       };
        private int index;
        private int count;
        private bool inProgressTwoPlayers;
        private bool inProgressFourPlayers;

        public Game(int size)
        {
            board = new Board(9);
            players = new Player[4];
            winner = null;
        }
        public void Start()
        {
            int nonNullCount = players.Where(item => item != null).Count();
            switch (nonNullCount)
            {
                case 2: StartTwoPlayers(); break;
                case 4: StartFourPlayers(); break;
            }
        }


        public bool MovePlayer(Player player, int x, int y)
        {
            if (!IsPlayerOnTurn(player))
            {
                Console.WriteLine($"It's not players \"{player.Name}\" move");
                return false;
            }
            try
            {
                //retrieve curernt position of the player
                var prev = player.CurrentPosition;

                //check if the move is valid
                if (!IsMoveValid(prev, x, y))
                {
                    Console.WriteLine("This move is not legal");
                    return false;
                }


                //make the move
                board[prev.X, prev.Y] = new EmptySquare();
                board[x, y] = player;
                player.CurrentPosition = new Point(x, y);
                checkForWin(player);
                NextPlayer();

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error ocurred:\n{e.Message}");
                return false;
            }
        }
        public bool InProgress()
        {
            int playerCounts = players.Where(item => item != null).Count();
            switch (playerCounts)
            {
                case 2:
                    return inProgressTwoPlayers;

                case 4:
                    return inProgressFourPlayers;

                default: return false;

            }
        }
        private bool IsPlayerOnTurn(Player player)
        {
            return player.Equals(playerOnTurn);
        }
        private void NextPlayer()
        {
            index++;
            while (players[index % 4] == null)
                index++;
            playerOnTurn = players[index % 4];
            Console.WriteLine($"It's player \"{playerOnTurn.Name}\" move");
        }
        private void checkForWin(Player player)
        {
            if ((player.CurrentPosition.X == player.destination.row)
                || (player.CurrentPosition.Y == player.destination.col))
            {

                inProgressTwoPlayers = false;
                winner = player;
                Console.WriteLine($"Player \"{player.Name}\" won");
            }
        }
        private bool IsMoveValid(Point prev, int x, int y)

        {
            if (x >= board.size() || x < 0) return false;
            if (y >= board.size() || y < 0) return false;
            int deltaX = Math.Abs(prev.X - x);
            int deltaY = Math.Abs(prev.Y - y);
            if (deltaY == 0 && deltaX == 0) return false;
            if (board[x, y] is Player) return false;


            if (deltaX > 4) return false;

            if (deltaX == 4)
            {
                if (deltaY > 2) return false;
                if (deltaY != 0) return false;

                if (prev.X < x)
                {
                    if (!(board[x - 2, y] is Player)) return false;
                    if (!checkForWall(prev, x - 2, y)) return false;
                    return (checkForWall(new Point(x - 2, y), x, y));
                }

                else if (prev.X > x)
                {
                    if (!(board[x + 2, y] is Player)) return false;
                    if (!checkForWall(prev, x + 2, y)) return false;
                    return (checkForWall(new Point(x + 2, y), x, y));
                }


            }


            if (deltaX == 2)
            {
                if (deltaY > 2) return false;
                if (deltaY == 2)
                {
                    int xt = prev.X > x ? 2 : -2;
                    int yt = prev.Y > y ? 2 : -2;

                    int dx = -xt;
                    int dy = -yt;

                    if ((board[x, y + yt] is Player))
                    {
                        if (!checkForWall(prev, x, y + yt)) return false;
                        if (checkForWall(new Point(x, y + yt), x + dx, y + yt)) return false;
                        return checkForWall(new Point(x, y + yt), x, y);
                    }
                    else if ((board[x + xt, y] is Player))
                    {
                        if (!checkForWall(prev, x + xt, y)) return false;
                        if (checkForWall(new Point(x + xt, y), x + xt, y + dy)) return false;
                        return checkForWall(new Point(x + xt, y), x, y);
                    }
                    return false;



                }
                return (deltaY < 2) && (checkForWall(prev, x, y));
            }



            if (deltaY == 4)
            {


                int t = prev.Y > y ? 2 : -2;

                if (!(board[x, y + t] is Player)) return false;
                if (!checkForWall(prev, x, y + t)) return false;
                return (checkForWall(new Point(x, y + t), x, y));

            }
            return (deltaY == 2) && checkForWall(prev, x, y);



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


        public bool PlaceWall(Player player, int x, int y, WallOrientation orientation)
        {
            if (!IsPlayerOnTurn(player))
            {
                Console.WriteLine($"It's not player \"{player.Name}\" move");
                return false;
            }
            if (player.WallsLeft == 0)
            {
                Console.WriteLine($"Player \"{player.Name}\" is out of walls");
                return false;
            }
            Wall wall = new Wall();
            wall.Middle = new Point(x, y);
            if (orientation == WallOrientation.HORIZONTAL)
            {
                wall.Orientation = WallOrientation.HORIZONTAL;
                board[x, y - 1] = wall;
                board[x, y] = wall;
                board[x, y + 1] = wall;
            }
            else
            {
                wall.Orientation = WallOrientation.VERTICAL;
                board[x - 1, y] = wall;
                board[x, y] = wall;
                board[x + 1, y] = wall;
            }
            if (!CanPlaceWall(x, y, orientation))
            {
                RemoveWall(x, y, orientation);
                return false;
            }
            player.WallsLeft--;
            Console.WriteLine($"Player \"{player.Name}\" has {player.WallsLeft} walls left");
            NextPlayer();
            return true;
        }
        private void RemoveWall(int x, int y, WallOrientation orientation)
        {
            if (orientation == WallOrientation.HORIZONTAL)
            {

                board[x, y - 1] = new EmptyWall();
                board[x, y] = new EmptyWall();
                board[x, y + 1] = new EmptyWall();
            }
            else
            {

                board[x - 1, y] = new EmptyWall();
                board[x, y] = new EmptyWall();
                board[x + 1, y] = new EmptyWall();
            }

        }
        private bool CanPlaceWall(int x, int y, WallOrientation orientation)
        {

            foreach (Player player in players)
            {
                if (player == null)
                    continue;
                if (!CanReachEnd(player, player.destination)) return false;
            }
            return true;

        }
        private bool CanReachEnd(Player player, Destination destination)
        {
            bool[,] visited = new bool[board.size(), board.size()];


            return DFS(player.CurrentPosition.X, player.CurrentPosition.Y, destination, visited);
        }

        private bool DFS(int x, int y, Destination destination, bool[,] visited)

        {
            //Console.WriteLine( );
            //for (int i = 0; i < visited.GetLength(0); i++)
            //{
            //    for (int j = 0; j < visited.GetLength(1); j++)
            //    {

            //        Console.Write(visited[i,j]?"T":"F"); // This assumes that the GameEntity class has a suitable ToString method
            //        if (j < visited.GetLength(1) - 1)
            //        {
            //            Console.Write(" "); // separator for readability
            //        }
            //    }
            //    Console.WriteLine();
            //}

            if (x < 0 || x >= board.size() || y < 0 || y >= board.size() || visited[x, y])
            {
                Console.WriteLine("Cannot place wall");
                return false;

            }


            visited[x, y] = true;


            if ((x == destination.row) || (y == destination.col))
                return true;

            int[] dx = { 0, 2, 0, -2, 2, -2, 2, -2, 4, 0, -4, 0 };
            int[] dy = { 2, 0, -2, 0, 2, -2, -2, 2, 0, 4, 0, -4 };

            for (int direction = 0; direction < 12; direction++)
            {
                int newX = x + dx[direction];
                int newY = y + dy[direction];



                if (IsMoveValid(new Point(x, y), newX, newY) &&
                    DFS(newX, newY, destination, visited))
                {
                    Console.WriteLine("Wall can be placed");
                    return true;
                }
            }


            return false;
        }
        public bool SitNorth(Player player)
        {

            return SitPosition(player, 0);
        }
        public bool SitSouth(Player player)
        {
            return SitPosition(player, 2);
        }
        public bool SitEast(Player player)
        {
            return SitPosition(player, 1);
        }
        public bool SitWest(Player player)
        {
            return SitPosition(player, 3);
        }
        private bool SitPosition(Player player, int position)
        {
            if (players[position] == player)
            {
                Console.WriteLine($"Player {player.Name} is leaving his position");
                players[position] = null;
                return true;
            }
            if (players[position] != null)
            {
                Console.WriteLine("This position is already occupied by another player");
                return false;
            }
            if (players.Contains(player))
            {
                Console.WriteLine("Cannot sit on two or more positions");
                return false;
            }
            players[position] = player;
            players[position].color = colors[position].ToArgb();
            return true;
        }

        public void RemovePlayer(Player player)
        {
            if (players.Contains(player))
            {

                players[Array.IndexOf(players, player)] = null;
            }
        }
        public void Print()
        {
            board.PrintBoard();
        }
        private void StartTwoPlayers()
        {
            for (int i= 0; i < players.Length; i++)
            {
                Player? player = players[i];
                if (player != null)
                {
                    player.CurrentPosition = starters[i];
                    board[player.CurrentPosition.X, player.CurrentPosition.Y] = player;
                    player.destination = destinations[i];
                    player.WallsLeft = 10;
                    if (playerOnTurn == null)
                    {
                        playerOnTurn = player;
                        index = i;
                    }
                }
            }

           
           
            count = 2;
            inProgressTwoPlayers = true;


        }
        private void StartFourPlayers()
        {

            for (int i = 0; i < players.Length; i++)
            {
                Player? player = players[i];
                if (player != null)
                {
                    player.CurrentPosition = starters[i];
                    board[player.CurrentPosition.X, player.CurrentPosition.Y] = player;
                    player.destination = destinations[i];
                    player.WallsLeft = 10;
                    if (playerOnTurn == null)
                    {
                        playerOnTurn = player;
                        index = i;
                    }
                }
            }


            index = 0;
           
            count = 4;
            inProgressFourPlayers = true;
        }
        public void Restore()
        {
            for (int i = 0; i < board.size(); i++)
            {
                for (int j = 0; j < board.size(); j++)
                {
                    var entity = board[i, j];
                    if (entity is Player)
                    {
                        var player = (Player)entity;

                        if (!players.Contains(player))
                        {
                            foreach (var p in players)
                            {
                                if (p == null) continue;
                                if (p.color == player.color)
                                {


                                    board[i, j] = p;
                                    p.CurrentPosition = new Point(i, j);
                                    if (player == playerOnTurn)
                                    {
                                        playerOnTurn = p;
                                    }


                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
        public void Reset()
        {
            board.Reset();
            winner = null;

            index = 0;
        }
    }
}