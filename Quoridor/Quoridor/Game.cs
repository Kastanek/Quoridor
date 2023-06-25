namespace Quoridor
{
    public class Game
    {
        public Board board { get; set; }
        private List<Player> players;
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
                    board[0, 4] = players[0];
                    board[16, 4] = players[1];

                    break;
                case 4:StartTwoPlayers(); break;
            }
        }
        public void Move(Move move)
        {
            
        }
        public void PlaceWall(Player player, int x, int y)
        {
            throw new NotImplementedException();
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
            playerOnTurn = players[0];

           
        }
        private void StartFourPlayers()
        {

        }
    }
}