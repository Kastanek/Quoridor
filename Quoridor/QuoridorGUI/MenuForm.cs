using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Diagnostics;
using System.IO;

namespace QuoridorGUI
{
    public partial class MenuForm : Form
    {

        private TcpClient client;
        private NetworkStream stream;
        private string clientId;
        public static bool started { get; set; }
        public MenuForm()
        {
            started = false;
            InitializeComponent();
            SwitchPanel(MenuPanel);
            clientId = Guid.NewGuid().ToString();

        }

        private void StartButton_Click(object sender, EventArgs e)

        {
            started = true;
            new GameForm().Show();

        }

        private void JoinButton_Click(object sender, EventArgs e)
        {
            ConnectToServer();

        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure to exit the game?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {

                Application.Exit();
            }
        }
        private void SwitchPanel(Panel panelToShow)
        {
            // Hide all panels
            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                    panel.Visible = false;
            }

            // Show the desired panel
            panelToShow.Visible = true;
        }

        private void startServer_Click(object sender, EventArgs e)
        {
            //Server server = new Server();
            //server.Start();
            GameForm game = new GameForm();
            game.Show();

        }


        private void UpdateTextBox(string text)
        {
            if (textBox1.InvokeRequired)
            {
                textBox1.Invoke(new Action<string>(UpdateTextBox), text);  // Replace textBox1 with the name of your TextBox control
            }
            else
            {
                textBox1.AppendText(text);  // Replace textBox1 with the name of your TextBox control
            }
        }
        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient("localhost", 1234);
                stream = client.GetStream();
                SendClientIdToServer();
                Console.WriteLine("Connected to server.");

                Thread serverListenThread = new Thread(new ThreadStart(ListenForServerUpdates));
                serverListenThread.Start();
            }
            catch (Exception e)
            {
                MessageBox.Show("Could not connect to server: " + e.Message);
            }
        }

        private void SendMoveToServer(string move)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(move);
            stream.Write(bytes, 0, bytes.Length);
            Console.WriteLine("Sent move to server: " + move);
        }

        private void sender_Click(object sender, EventArgs e)
        {
            SendMoveToServer(input.Text);
        }
        private void SendClientIdToServer()
        {
            byte[] bytes = Encoding.ASCII.GetBytes(clientId);
            stream.Write(bytes, 0, bytes.Length);
            Console.WriteLine("Sent client ID to server: " + clientId);
        }

        private void ListenForServerUpdates()
        {
            byte[] message = new byte[4096];
            int bytesRead;

            while (true)
            {
                bytesRead = stream.Read(message, 0, 4096);
                string serverMessage = Encoding.ASCII.GetString(message, 0, bytesRead);

                if (!string.IsNullOrEmpty(serverMessage))
                {
                    Console.WriteLine("Received update from server: " + serverMessage);
                    
                     this.Invoke((MethodInvoker)delegate
                     {
                         input.Text = serverMessage;
                     });
                }


            }
        }
    }
}
