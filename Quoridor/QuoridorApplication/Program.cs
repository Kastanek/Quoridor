using Quoridor;
using QuoridorClient;
using System.Windows.Forms;
using QuoridorServer;

namespace QuoridorApplication
{
    internal class Program
    {
        private static Form form;
        [STAThread]
        static void Main(string[] args)
        {
            var startSertverThread = new Thread(StartServer);
            startSertverThread.Start();
            form = new MenuForm();
            Application.EnableVisualStyles();
            Application.Run(form);
            Console.WriteLine(MenuForm.Shutdown);
          
        }
        public static void StartServer()
        {
            while (!MenuForm.Shutdown)
            {
                while (MenuForm.started)
                {
                    var port = MenuForm.port;

                    var ip = "127.0.0.1";
                    if (MenuForm.Shutdown)
                    {
                        return;
                    }
                    try
                    {
                        Server server = new Server(ip, port);
                        Console.WriteLine("acceptiong");
                        //while (server.accepting)
                        //{
                        //    Thread.Sleep(5000);
                        //}
                    }
                    catch (Exception ex)
                    {
                        return;
                    }
                }

            }
        }
    }
}