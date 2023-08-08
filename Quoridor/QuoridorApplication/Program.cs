using Common;
using QuoridorClient;
using System.Windows.Forms;
using QuoridorServer;

namespace QuoridorApplication
{
    internal class Program
    {
        private static Form? form;
        [STAThread]
        /// <summary>
        /// Main Entry point to the Application
        /// Runs winform inside Console app to be able to use Console
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            var startSertverThread = new Thread(StartServer);
            startSertverThread.Start();
            form = new MenuForm();
            Application.EnableVisualStyles();
            Application.Run(form);
            Console.WriteLine(MenuForm.Shutdown);
          
        }
        /// <summary>
        /// Checks whether player wants to start the server and starts it
        /// </summary>
        public static void StartServer()
        {
            while (!MenuForm.Shutdown)
            {
                while (MenuForm.Started)
                {
                    var port = MenuForm.Port;
                    var ip= MenuForm.Address;
                   
                    if (MenuForm.Shutdown)
                    {
                        return;
                    }
                    try
                    {
                        Server server = new Server(ip, port);
                        Console.WriteLine("acceptiong");
                        while (server.Accepting)
                        {
                            Thread.Sleep(5000);
                        }
                    }
                    catch (Exception)
                    {
                        return;
                    }
                }

            }
        }
    }
}