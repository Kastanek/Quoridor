using System;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;

namespace Common
{
    /// <summary>
    /// Game class represents the game itself.
    /// Has API methods to interact with the game state, see public methods
    /// </summary>
    public class Game
    {
        #region Fields
        /// <summary>
        /// Represents the type of move that is determined by the game rules
        /// VALID - move is ´valid and will be done on the board
        /// INVALID - move is invalid and will not be done on the board
        /// SHOW - Player clicked on his current position, show his possible moves and destination on the board
        /// </summary>
        public enum MoveType
        {
            VALID,
            INVALID,
            SHOW
        }
        /// <summary>
        /// GameBoard holding the board state
        /// </summary>
        public Board board { get; }

        /// <summary>
        /// Game winner
        /// Is set when any player wins
        /// </summary>
        public Player? winner { get; private set; }

        /// <summary>
        /// Players that are currently playing the game
        /// Indexes from 0-3 are North, East, South and West
        /// </summary>
        public Player[] players { get; }

        /// <summary>
        /// Player who is on turn
        /// </summary>
        public Player playerOnTurn { get; private set; }

        /// <summary>
        /// Every player has his own color that is displayed on the board
        /// Therefore game does not require the players to have different names as they are determined by color too
        /// </summary>
        private List<Color> colors = new List<Color>() { Color.DarkCyan, Color.Aqua, Color.Maroon, Color.DarkOrchid };

        /// <summary>
        /// Destination row / column for player on correspodning index
        /// </summary>
        private NullablePoint[] destinations;

        /// <summary>
        /// Starting points for players on corresponmding index
        /// </summary>
        private Point[] starters;

        /// <summary>
        /// Index of a current player on turn
        /// </summary>
        private int index;

        /// <summary>
        /// Whether there is a game in progress for two players
        /// </summary>
        private bool inProgressTwoPlayers;

        /// <summary>
        /// Whether there is a game in progress for four players
        /// </summary>
        private bool inProgressFourPlayers;

        /// <summary>
        /// Whether there is a gme in progress for three players
        /// </summary>
        private bool inProgressThreePlayers;

        #endregion

        #region Constructor
        public Game(int size)
        {
            board = new Board(9);
            players = new Player[4];
            winner = null;
            destinations = new NullablePoint[]
        {
                 new NullablePoint(16, null),
                 new NullablePoint(null, 0),
                 new NullablePoint(0, null),
                 new NullablePoint(null,16)
        };
            starters = new Point[]
            {
                 new Point(0,8),
                 new Point(8,16),
                 new Point(16, 8),
                 new Point(8, 0)
            };
        }
        #endregion

        #region public API methods
        /// <summary>
        /// Starts the game based on the number of players
        /// </summary>
        public bool Start()
        {
            int nonNullCount = players.Where(item => item != null).Count();
            switch (nonNullCount)
            {
                case 2: StartTwoPlayers(); return true;
                case 3: StartThreePlayers(); return true;
                case 4: StartFourPlayers(); return true;
                default: return false;
            }
        }

        /// <summary>
        /// Performs a move of a player on a board
        /// </summary>
        /// <param name="player">Player to move</param>
        /// <param name="x"> X-Coordinate to move the player to</param>
        /// <param name="y">Y-Coordinate to move the player to</param>
        /// <returns>
        /// true when the move was valid and performed on the board
        /// false when the move is not performed
        /// </returns>
        public MoveType MovePlayer(Player player, int x, int y)
        {
            //check if player is on turn
            if (!IsPlayerOnTurn(player))
            {
                Console.WriteLine($"It's not players \"{player.Name}\" move");
                return MoveType.INVALID;
            }

            //check if player wants to show help
            if (player.CurrentPosition.X == x && player.CurrentPosition.Y == y)
            {
                return MoveType.SHOW;
            }

            try
            {
                //retrieve curernt position of the player
                var prev = player.CurrentPosition;

                //check if the move is valid
                if (!IsMoveValid(prev, x, y))
                {
                    Console.WriteLine("This move is not legal");
                    return MoveType.INVALID;
                }


                //make the move
                board[prev.X, prev.Y] = EmptySquare.Instance;
                board[x, y] = player;
                player.CurrentPosition = new Point(x, y);
                checkForWin(player);
                NextPlayer();

                return MoveType.VALID;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected error ocurred:\n{e.Message}");
                return MoveType.INVALID;
            }
        }
        /// <summary>
        /// Checks whether there is a game in progress running for specified number of players
        /// </summary>
        /// <param name="playersCount">number of players</param>
        /// <returns>true if there is a game in progress</returns>
        public bool InProgressForThisPlayers(int playersCount)
        {
            switch (playersCount)
            {
                case 2:
                    return inProgressTwoPlayers;
                case 3:
                    return inProgressThreePlayers;
                case 4:
                    return inProgressFourPlayers;

                default: return false;

            }
        }

        /// <summary>
        /// Checks whether there is a game in progress running for the current number of players
        /// </summary>
        /// <returns>true if game is in progress</returns>
        public bool InProgressForThisPlayers()
        {
            int playerCounts = players.Where(item => item != null).Count();
            switch (playerCounts)
            {
                case 2:
                    return inProgressTwoPlayers;
                case 3:
                    return inProgressThreePlayers;
                case 4:
                    return inProgressFourPlayers;

                default: return false;

            }
        }

        /// <summary>
        /// Checks whether there is any game in progress
        /// </summary>
        /// <returns>true ig game for any number of players is in progress</returns>
        public bool InProgress()
        {
            return inProgressTwoPlayers || inProgressThreePlayers || inProgressFourPlayers;
        }
        /// <summary>
        /// Determines possible moves for player and his final destination
        /// 1st item is always final detination, other items are possible moves
        /// </summary>
        /// <param name="player">Player to get help moves</param>
        /// <returns>List of points where the first item is playrš final destination and the otehrs are his next possible positions</returns>
        public List<NullablePoint> GetHelp(Player player)
        {
            var moves = new List<NullablePoint>();

            //destination is always the first item

            moves.Add(player.destination);

            int x = player.CurrentPosition.X;
            int y = player.CurrentPosition.Y;

            //forall possible moves check what are valid and save new possition coordinates

            int[] dx = { 0, 2, 0, -2, 2, -2, 2, -2, 4, 0, -4, 0 };
            int[] dy = { 2, 0, -2, 0, 2, -2, -2, 2, 0, 4, 0, -4 };

            for (int direction = 0; direction < 12; direction++)
            {
                int newX = x + dx[direction];
                int newY = y + dy[direction];

                if (IsMoveValid(new Point(x, y), newX, newY))
                {
                    moves.Add(new NullablePoint(newX, newY));
                }
            }
            return moves;

        }
        /// <summary>
        /// Places the wall on the board by the player
        /// </summary>
        /// <param name="player">Player to place the wall by</param>
        /// <param name="x">X-Coordinate of the center of the wall</param>
        /// <param name="y">Y-Coordinate of teh center of the wall</param>
        /// <param name="orientation">Wal orientation - VERTICAL / HORIZONTAL</param>
        /// <returns>true if the wall can be placed</returns>
        public bool PlaceWall(Player player, int x, int y, WallOrientation orientation)
        {
            //check if player is on turn
            if (!IsPlayerOnTurn(player))
            {
                Console.WriteLine($"It's not player \"{player.Name}\" move");
                return false;
            }

            //check if player has walls to be placed
            if (player.WallsLeft == 0)
            {
                Console.WriteLine($"Player \"{player.Name}\" is out of walls");
                return false;
            }

            //Create the wall
            Wall wall = new Wall(new Point(x, y), orientation);

            //Chgeck if the wall can be placed on that position
            if (!CanPlaceWall(wall)) return false;

            player.WallsLeft--;
            Console.WriteLine($"Player \"{player.Name}\" has {player.WallsLeft} walls left");
            NextPlayer();
            return true;
        }
        /// <summary>
        /// Sits the player on North position
        /// If the position is already occupied by the player, the player is removed from the position
        /// If the position is occupied by another player, the player is not moved
        /// If player is already sitting on different position, the player is not moved, he needs to leave his current position first
        /// </summary>
        /// <param name="player">Player to be sat</param>
        /// <returns>true if the player was succesfully sat on the position</returns>
        public bool SitNorth(Player player)
        {
            return SitPosition(player, 0);
        }
        /// <summary>
        /// Sits the player on South position
        /// If the position is already occupied by the player, the player is removed from the position
        /// If the position is occupied by another player, the player is not moved
        /// If player is already sitting on different position, the player is not moved, he needs to leave his current position first
        /// </summary>
        /// <param name="player">Player to be sat</param>
        /// <returns>true if the player was succesfully sat on the position</returns>
        public bool SitSouth(Player player)
        {
            return SitPosition(player, 2);
        }
        /// <summary>
        /// Sits the player on East position
        /// If the position is already occupied by the player, the player is removed from the position
        /// If the position is occupied by another player, the player is not moved
        /// If player is already sitting on different position, the player is not moved, he needs to leave his current position first
        /// </summary>
        /// <param name="player">Player to be sat</param>
        /// <returns>true if the player was succesfully sat on the position</returns>
        public bool SitEast(Player player)
        {
            return SitPosition(player, 1);
        }
        /// <summary>
        /// Sits the player on West position
        /// If the position is already occupied by the player, the player is removed from the position
        /// If the position is occupied by another player, the player is not moved
        /// If player is already sitting on different position, the player is not moved, he needs to leave his current position first
        /// </summary>
        /// <param name="player">Player to be sat</param>
        /// <returns>true if the player was succesfully sat on the position</returns>
        public bool SitWest(Player player)
        {
            return SitPosition(player, 3);
        }
        /// <summary>
        /// Restores the game state if the players changes during the game
        /// </summary>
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
                                    p.destination = player.destination;
                                    p.WallsLeft = player.WallsLeft;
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
        /// <summary>
        /// Resets the game to start state
        /// </summary>
        public void Reset()
        {
            board.Reset();
            winner = null;
            index = 0;
        }
        #endregion

        #region Helper Methods
        /// <summary>
        /// Checks if player is on turn
        /// </summary>
        /// <param name="player">Player that is checked for turn</param>
        /// <returns>true if player is on turn</returns>
        private bool IsPlayerOnTurn(Player player)
        {
            return player.Equals(playerOnTurn);
        }

        /// <summary>
        /// Sets next Player on turn
        /// </summary>
        private void NextPlayer()
        {
            index++;
            while (players[index % 4] == null)
                index++;
            playerOnTurn = players[index % 4];
            Console.WriteLine($"It's player \"{playerOnTurn.Name}\" move");
        }

        /// <summary>
        /// Checks if player is on his winning destination
        /// </summary>
        /// <param name="player">Player that is check for win</param>
        private void checkForWin(Player player)
        {
            if ((player.CurrentPosition.X == player.destination.X)
                || (player.CurrentPosition.Y == player.destination.Y))
            {

                inProgressTwoPlayers = false;
                inProgressFourPlayers = false;
                inProgressThreePlayers = false;
                winner = player;
                Console.WriteLine($"Player \"{player.Name}\" won");
            }
        }


        /// <summary>
        /// Chevks whether the move is valid
        /// </summary>
        /// <param name="prev">Previous position of a player</param>
        /// <param name="x">new X-Coordinate</param>
        /// <param name="y">new Y-Coordinate</param>
        /// <returns>true if the move is valid</returns>
        private bool IsMoveValid(Point prev, int x, int y)
        {
            //checks all possible scenarios for a move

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
        /// <summary>
        /// Checks whether there is a wall between the two points
        /// </summary>
        /// <param name="prev">Previous point position</param>
        /// <param name="x">New X-Coordinate</param>
        /// <param name="y">New Y-Coordinate</param>
        /// <returns>true if there is no wall between the two points</returns>
        private bool checkForWall(Point prev, int x, int y)
        {
            //make sure we are not checking for impossible moves out of the board
            if (x < 0 || x >= board.size() || y < 0 || y >= board.size())
            {
                return false;
            }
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
        /// <summary>
        /// Removes the wall from the board
        /// </summary>
        /// <param name="wall">Wall to remove from the board</param>
        private void RemoveWall(Wall wall)
        {
            int x = wall.Middle.X;
            int y = wall.Middle.Y;
            var orientation = wall.Orientation;
            if (orientation == WallOrientation.HORIZONTAL)
            {

                board[x, y - 1] = EmptyWall.Instance;
                board[x, y] = EmptyWall.Instance;
                board[x, y + 1] = EmptyWall.Instance;
            }
            else
            {

                board[x - 1, y] = EmptyWall.Instance;
                board[x, y] = EmptyWall.Instance;
                board[x + 1, y] = EmptyWall.Instance;
            }

        }
        private bool CanPlaceWall(Wall wall)
        {
            //Place the wall first
            int x = wall.Middle.X;
            int y = wall.Middle.Y;
            var orientation = wall.Orientation;
            if (orientation == WallOrientation.HORIZONTAL)
            {

                board[x, y - 1] = wall;
                board[x, y] = wall;
                board[x, y + 1] = wall;
            }
            else
            {

                board[x - 1, y] = wall;
                board[x, y] = wall;
                board[x + 1, y] = wall;
            }

            //Check if every player can reach his winning destination
            foreach (Player player in players)
            {
                if (player == null)
                    continue;
                if (!CanReachDestination(player, player.destination))
                {
                    //If not, remove the wall
                    RemoveWall(wall);
                    return false;
                }
            }
            return true;

        }
        /// <summary>
        /// Checks if player can reach a destination
        /// Used for checking for the winning destination
        /// </summary>
        /// <param name="player">Player to check for</param>
        /// <param name="destination">Destination to reach</param>
        /// <returns>true if the destination can be reached by the palyer</returns>
        private bool CanReachDestination(Player player, NullablePoint destination)
        {
            bool[,] visited = new bool[board.size(), board.size()];


            return DFS(player.CurrentPosition.X, player.CurrentPosition.Y, destination, visited);
        }

        /// <summary>
        /// Depth Firest Search used recursively to check if the player can reach destination
        /// </summary>
        /// <param name="x">X-Coordinate</param>
        /// <param name="y">Y-Coordinate</param>
        /// <param name="destination">Destination to reach</param>
        /// <param name="visited">Array of visited search for the DFS</param>
        /// <returns>true if player can reach the destination</returns>
        private bool DFS(int x, int y, NullablePoint destination, bool[,] visited)
        {



            if (x < 0 || x >= board.size() || y < 0 || y >= board.size() || visited[x, y])
            {

                return false;

            }


            visited[x, y] = true;


            if ((x == destination.X) || (y == destination.Y))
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

                    return true;
                }
            }


            return false;
        }
        /// <summary>
        /// Helper method for sitting parametrized by the index of the position
        /// 0 is North
        /// 1 is East
        /// 2 is South
        /// 4 is West
        /// </summary>
        /// <param name="player">Player to be sat</param>
        /// <param name="position">index of a position</param>
        /// <returns></returns>
        private bool SitPosition(Player player, int position)
        {
            //cannot sit on any position when game is running
            if (position > 3)
                return false;

            if (players[position] == player)
            {
                Console.WriteLine($"Player {player.Name} is leaving his position");
                players[position].color = 0;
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
        /// <summary>
        /// Removes player from the game rergardless his position
        /// </summary>
        /// <param name="player"></param>
        public void RemovePlayer(Player player)
        {

            int index = Array.FindIndex(players, i => i == player);
            if (index != -1)
                players[index] = null;
        }
        /// <summary>
        /// Prints text representation of the board
        /// For debug purposes
        /// </summary>
        public void Print()
        {
            board.PrintBoard();
        }
        /// <summary>
        /// Starts the game with two players
        /// </summary>
        private void StartTwoPlayers()
        {
            InitPlayersForGame();
            inProgressTwoPlayers = true;
            inProgressFourPlayers = false;
            inProgressThreePlayers = false;
        }
        /// <summary>
        /// Starts the game with four players
        /// </summary>
        private void StartFourPlayers()
        {
            InitPlayersForGame();
            inProgressFourPlayers = true;
            inProgressThreePlayers = false;
            inProgressTwoPlayers = false;
        }
        /// <summary>
        /// Starts the game with three players
        /// </summary>
        private void StartThreePlayers()
        {
            InitPlayersForGame();
            inProgressThreePlayers = true;
            inProgressFourPlayers = false;
            inProgressTwoPlayers = false;
        }
        /// <summary>
        /// Inits the players' propertries at game start
        /// </summary>
        private void InitPlayersForGame()
        {
            bool onTurnSelected = false;
            for (int i = 0; i < players.Length; i++)
            {
                Player? player = players[i];
                if (player != null)
                {
                    player.CurrentPosition = starters[i];
                    board[player.CurrentPosition.X, player.CurrentPosition.Y] = player;
                    player.destination = destinations[i];
                    player.WallsLeft = 10;
                    if (!onTurnSelected)
                    {
                        playerOnTurn = player;
                        index = i;
                        onTurnSelected = true;
                    }
                }
            }
        }
        #endregion
    }
}