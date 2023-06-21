using Quoridor;
using QuoridorGUI;
using System.Windows.Forms;

namespace ServerApp
{
    internal class Program
    {
        private static Form form;
        [STAThread]
        static void Main(string[] args)
        {
            var startSertverThread = new Thread(StartServer);
            startSertverThread.Start();
            Console.WriteLine("Hello, World!");
            //Game game = new Game(9);
            //game.Print();
            form = new MenuForm();
            Application.EnableVisualStyles();
            Application.Run(form); //
            Console.ReadKey();
        }
        public static void StartServer()
        {
            while (true)
            {
                while (MenuForm.started)
                {
                    var port=MenuForm.port;
                    var players = MenuForm.players;
                    Server server = new Server(players);
                       Console.WriteLine("acceptiong");
                    while (server.accepting)
                    {
                        Thread.Sleep(5000);
                    }
                }
                // Console.WriteLine("dddddddddddddddddddddddd");
            }
        }
    }
}