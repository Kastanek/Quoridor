namespace Quoridor
{
    public class Game
    {
        private Board board;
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
                case 2:StartTwoPlayers(); break;
                case 4:StartTwoPlayers(); break;
            }
        }
        public void Move(Player player, int x, int y)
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